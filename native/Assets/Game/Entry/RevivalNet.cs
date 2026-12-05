// Game-socket relay over WebSocket: the C# counterpart of the live APK's client/java/com/eclip5e/myturn/RevivalNet.java.
//
// The 2.1 client talks raw TCP to the host/port loginWeb returns. In production the server returns 127.0.0.1:<port>: "the
// relay inside the app", which carries the byte stream as binary WebSocket messages to wss://<server>/ws (through Cloudflare;
// the server's ws.ts feeds them into the same frame handler as its TCP port, so message boundaries don't matter). The ported
// ClientSocket is unchanged: RevivalConfig.MapGameHost starts this relay on that port and the game connects to it.
// Local development hands out 10.0.2.2 instead and the relay stays unused.
//
// Plain sockets only (TcpListener / TcpClient / SslStream, byte-array Read/Write): the same calls the game already makes,
// so no new HybridCLR bridges are needed. TLS: the platform's certificate store and host-name check (SslStream default).
using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Revival.Game
{
    public static class RevivalNet
    {
        const string Guid = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";
        const int PingMs = 30000;              // Cloudflare drops WebSockets idle for 100 s
        const int MaxMessage = 4 * 1024 * 1024;

        static readonly object Gate = new object();
        static TcpListener _listener;
        static int _port;
        static string _url;
        static readonly System.Collections.Generic.List<Conn> Open = new System.Collections.Generic.List<Conn>();

        static void Log(string s) => Debug.Log("[RevivalNet] " + s);

        /// <summary>Starts the relay once (127.0.0.1, a free port the system picks: the port loginWeb names may be taken on
        /// this machine, e.g. by a local server's own TCP port) and returns its port; later calls only update the target url.</summary>
        public static int Ensure(string url)
        {
            lock (Gate)
            {
                _url = url;
                if (_listener != null) return _port;
                var l = new TcpListener(IPAddress.Loopback, 0);
                l.Start();
                _listener = l;
                // the relay's threads block in socket calls (accept, reads) that the player's shutdown cannot interrupt: closing
                // the sockets when the app quits ends them (otherwise the Windows player hung after quitting)
                Application.quitting += Shutdown;
                _port = ((IPEndPoint)l.LocalEndpoint).Port;
                var t = new Thread(AcceptLoop) { IsBackground = true, Name = "RevivalNet-accept" };
                t.Start(l);
                Log("relay 127.0.0.1:" + _port + " -> " + url);
                return _port;
            }
        }

        static void Shutdown()
        {
            Conn[] open;
            lock (Gate)
            {
                try { _listener?.Stop(); } catch (Exception) { }
                _listener = null;
                open = Open.ToArray();
                Open.Clear();
            }
            foreach (var c in open) c.Close();
        }

        static void AcceptLoop(object state)
        {
            var l = (TcpListener)state;
            while (true)
            {
                TcpClient game;
                try { game = l.AcceptTcpClient(); }
                catch (Exception e)
                {
                    if (_listener == l) Log("accept: " + e.Message);
                    return;
                }
                var t = new Thread(Relay) { IsBackground = true, Name = "RevivalNet-conn" };
                t.Start(game);
            }
        }

        // ------------------------------------------------------------------------------------------------- one connection
        sealed class Conn
        {
            public TcpClient Game, Up;
            public Stream UpStream;
            public readonly object WriteLock = new object();
            public volatile bool Closed;

            public void Close()
            {
                if (Closed) return;
                Closed = true;
                lock (Gate) Open.Remove(this);
                try { Game.Close(); } catch (Exception) { }
                try { Up?.Close(); } catch (Exception) { }
            }
        }

        static void Relay(object state)
        {
            var c = new Conn { Game = (TcpClient)state };
            lock (Gate)
            {
                if (_listener == null) { c.Close(); return; }   // quitting
                Open.Add(c);
            }
            try
            {
                c.Game.NoDelay = true;
                c.UpStream = OpenWebSocket(_url, out c.Up);
                var down = new Thread(Down) { IsBackground = true, Name = "RevivalNet-down" };
                down.Start(c);
                var ping = new Thread(Ping) { IsBackground = true, Name = "RevivalNet-ping" };
                ping.Start(c);

                // game -> server
                Stream gin = c.Game.GetStream();
                byte[] buf = new byte[16384];
                int n;
                while ((n = gin.Read(buf, 0, buf.Length)) > 0)
                {
                    lock (c.WriteLock) WriteFrame(c.UpStream, 2, buf, 0, n);
                }
                if (!c.Closed)
                {
                    lock (c.WriteLock) WriteFrame(c.UpStream, 8, new byte[] { 0x03, 0xe8 }, 0, 2);
                }
            }
            catch (Exception e)
            {
                if (!c.Closed) Log("relay: " + e.Message);
            }
            finally
            {
                c.Close();
            }
        }

        // server -> game
        static void Down(object state)
        {
            var c = (Conn)state;
            try
            {
                Stream gout = c.Game.GetStream();
                while (true)
                {
                    int op = ReadFrame(c.UpStream, out byte[] msg);
                    if (op == 0 || op == 2) { gout.Write(msg, 0, msg.Length); gout.Flush(); }
                    else if (op == 9) { lock (c.WriteLock) WriteFrame(c.UpStream, 10, msg, 0, msg.Length); }
                    else if (op == 8 || op < 0) break;
                }
            }
            catch (Exception e)
            {
                if (!c.Closed) Log("down: " + e.Message);
            }
            c.Close();
        }

        static void Ping(object state)
        {
            var c = (Conn)state;
            try
            {
                while (!c.Closed)
                {
                    Thread.Sleep(PingMs);
                    if (c.Closed) break;
                    lock (c.WriteLock) WriteFrame(c.UpStream, 9, new byte[0], 0, 0);
                }
            }
            catch (Exception)
            {
            }
        }

        // ------------------------------------------------------------------------------------------------ WebSocket client
        static Stream OpenWebSocket(string url, out TcpClient tcp)
        {
            var u = new Uri(url);
            bool tls = u.Scheme == "wss";
            int port = u.IsDefaultPort || u.Port <= 0 ? (tls ? 443 : 80) : u.Port;
            string path = string.IsNullOrEmpty(u.AbsolutePath) ? "/" : u.AbsolutePath;
            tcp = new TcpClient();
            tcp.NoDelay = true;
            tcp.Connect(u.Host, port);
            Stream s = tcp.GetStream();
            if (tls)
            {
                var ssl = new SslStream(s, false);
                ssl.AuthenticateAsClient(u.Host);   // SNI + certificate chain and host name against the platform's store
                s = ssl;
            }
            byte[] nonce = new byte[16];
            using (var rng = new RNGCryptoServiceProvider()) rng.GetBytes(nonce);
            string key = Convert.ToBase64String(nonce);
            string req = "GET " + path + " HTTP/1.1\r\nHost: " + u.Host + (u.IsDefaultPort ? "" : ":" + port)
                + "\r\nUpgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Key: " + key
                + "\r\nSec-WebSocket-Version: 13\r\nUser-Agent: MyTurnRevival\r\n\r\n";
            byte[] rb = Encoding.ASCII.GetBytes(req);
            s.Write(rb, 0, rb.Length);
            s.Flush();
            string head = ReadHead(s);
            string want;
            using (var sha = new SHA1CryptoServiceProvider())
                want = Convert.ToBase64String(sha.ComputeHash(Encoding.ASCII.GetBytes(key + Guid)));
            if (!head.StartsWith("HTTP/1.1 101") || head.ToLowerInvariant().IndexOf(("sec-websocket-accept: " + want).ToLowerInvariant(), StringComparison.Ordinal) < 0)
            {
                tcp.Close();
                throw new IOException("handshake refused: " + head.Split('\r')[0]);
            }
            return s;
        }

        static string ReadHead(Stream s)
        {
            var b = new MemoryStream();
            int last = 0;   // the last four bytes, to spot \r\n\r\n
            int c;
            while ((c = s.ReadByte()) >= 0)
            {
                b.WriteByte((byte)c);
                last = (last << 8) | c;
                if (last == 0x0d0a0d0a) return Encoding.ASCII.GetString(b.ToArray());
                if (b.Length > 8192) break;
            }
            throw new IOException("handshake: connection closed");
        }

        static readonly System.Random MaskRng = new System.Random();

        /// <summary>Client frames are masked (RFC 6455 5.3).</summary>
        static void WriteFrame(Stream s, int op, byte[] data, int off, int len)
        {
            int hl = len < 126 ? 2 : len < 65536 ? 4 : 10;
            byte[] f = new byte[hl + 4 + len];
            f[0] = (byte)(0x80 | op);
            if (len < 126) f[1] = (byte)(0x80 | len);
            else if (len < 65536) { f[1] = 0x80 | 126; f[2] = (byte)(len >> 8); f[3] = (byte)len; }
            else { f[1] = 0x80 | 127; for (int i = 0; i < 8; i++) f[2 + i] = (byte)(i < 4 ? 0 : len >> (8 * (7 - i))); }
            lock (MaskRng)
            {
                for (int i = 0; i < 4; i++) f[hl + i] = (byte)MaskRng.Next(256);
            }
            for (int i = 0; i < len; i++) f[hl + 4 + i] = (byte)(data[off + i] ^ f[hl + (i & 3)]);
            s.Write(f, 0, f.Length);
            s.Flush();
        }

        /// <summary>Reads one frame; returns its opcode, or -1 at the end of the stream.</summary>
        static int ReadFrame(Stream s, out byte[] msg)
        {
            msg = null;
            int b0 = s.ReadByte();
            if (b0 < 0) return -1;
            int b1 = ReadByte(s);
            long len = b1 & 0x7f;
            if (len == 126) len = (ReadByte(s) << 8) | ReadByte(s);
            else if (len == 127) { len = 0; for (int i = 0; i < 8; i++) len = (len << 8) | (long)ReadByte(s); }
            if (len > MaxMessage) throw new IOException("message too large: " + len);
            byte[] mask = null;
            if ((b1 & 0x80) != 0) { mask = new byte[4]; ReadFully(s, mask); }
            byte[] p = new byte[(int)len];
            ReadFully(s, p);
            if (mask != null) for (int i = 0; i < p.Length; i++) p[i] ^= mask[i & 3];
            msg = p;
            return b0 & 0x0f;
        }

        static int ReadByte(Stream s)
        {
            int c = s.ReadByte();
            if (c < 0) throw new IOException("connection closed");
            return c;
        }

        static void ReadFully(Stream s, byte[] b)
        {
            int o = 0;
            while (o < b.Length)
            {
                int n = s.Read(b, o, b.Length - o);
                if (n <= 0) throw new IOException("connection closed");
                o += n;
            }
        }
    }
}
