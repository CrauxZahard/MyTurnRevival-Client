package com.eclip5e.myturn;

import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.net.InetAddress;
import java.net.InetSocketAddress;
import java.net.ServerSocket;
import java.net.Socket;
import java.net.URI;
import java.security.MessageDigest;
import java.security.SecureRandom;
import javax.net.ssl.HttpsURLConnection;
import javax.net.ssl.SSLParameters;
import javax.net.ssl.SSLSocket;
import javax.net.ssl.SSLSocketFactory;

/**
 * Revival game-socket relay (M5; client/build.py patch_net, docs/PROTOCOL.md).
 *
 * The 2.1 client talks raw TCP to the host/port that loginWeb returns. In production the server returns 127.0.0.1:LISTEN_PORT,
 * so the game connects to this relay inside the app, which carries the byte stream as binary WebSocket messages to WS_URL
 * (wss://myturn.eclip5e.com/ws through Cloudflare: TLS with Android's own certificate store and hostname check). The
 * server's ws.ts feeds the messages into the same frame handler as its TCP port, so no game code changes. When the server
 * returns another host (local dev: 10.0.2.2), the relay simply goes unused.
 *
 * Only java.* / javax.* APIs, so it compiles without android.jar and also runs on a desktop JVM for tests
 * (main: java RevivalNet [wsUrl] [port]). Started from ProjectCActivity.onCreate (smali patch).
 */
public final class RevivalNet {
    static String WS_URL = "__WS_URL__";
    static int LISTEN_PORT = __LISTEN_PORT__;
    private static final String GUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";
    private static final int PING_MS = 30000; // Cloudflare drops WebSockets idle for 100 s
    private static final int MAX_MSG = 4 * 1024 * 1024;
    private static final SecureRandom RNG = new SecureRandom();
    private static boolean started;

    private RevivalNet() {}

    private static void log(String s) {
        System.out.println("[RevivalNet] " + s); // logcat tag System.out
    }

    public static synchronized void start() {
        if (started) return;
        started = true;
        Thread t = new Thread(new Runnable() {
            public void run() { acceptLoop(); }
        }, "RevivalNet-accept");
        t.setDaemon(true);
        t.start();
    }

    private static void acceptLoop() {
        ServerSocket server;
        try {
            server = new ServerSocket();
            server.setReuseAddress(true);
            server.bind(new InetSocketAddress(InetAddress.getByName("127.0.0.1"), LISTEN_PORT), 16);
        } catch (IOException e) {
            log("cannot listen on 127.0.0.1:" + LISTEN_PORT + ": " + e);
            return;
        }
        log("relay 127.0.0.1:" + LISTEN_PORT + " -> " + WS_URL);
        while (true) {
            try {
                final Socket game = server.accept();
                Thread c = new Thread(new Runnable() {
                    public void run() { relay(game); }
                }, "RevivalNet-conn");
                c.setDaemon(true);
                c.start();
            } catch (IOException e) {
                log("accept: " + e);
            }
        }
    }

    // ---------------------------------------------------------------------------------------------- one connection
    private static void relay(final Socket game) {
        Socket up = null;
        try {
            game.setTcpNoDelay(true);
            up = openWebSocket(WS_URL);
            final Socket upF = up;
            final InputStream gin = game.getInputStream();
            final OutputStream gout = game.getOutputStream();
            final InputStream uin = up.getInputStream();
            final OutputStream uout = up.getOutputStream();
            final Object wlock = new Object();
            final boolean[] closed = {false};

            // server -> game
            Thread down = new Thread(new Runnable() {
                public void run() {
                    try {
                        byte[][] msg = new byte[1][];
                        while (true) {
                            int op = readFrame(uin, msg);
                            if (op == 0 || op == 2) { gout.write(msg[0]); gout.flush(); }
                            else if (op == 9) { synchronized (wlock) { writeFrame(uout, 10, msg[0], 0, msg[0].length); } }
                            else if (op == 8 || op < 0) break;
                        }
                    } catch (IOException e) {
                        if (!closed[0]) log("down: " + e);
                    }
                    closeQuietly(game);
                    closeQuietly(upF);
                }
            }, "RevivalNet-down");
            down.setDaemon(true);
            down.start();

            // keep-alive pings while the connection lives
            Thread ping = new Thread(new Runnable() {
                public void run() {
                    try {
                        while (!upF.isClosed()) {
                            Thread.sleep(PING_MS);
                            synchronized (wlock) { writeFrame(uout, 9, new byte[0], 0, 0); }
                        }
                    } catch (Exception ignored) {
                    }
                }
            }, "RevivalNet-ping");
            ping.setDaemon(true);
            ping.start();

            // game -> server
            byte[] buf = new byte[16384];
            int n;
            while ((n = gin.read(buf)) > 0) {
                synchronized (wlock) { writeFrame(uout, 2, buf, 0, n); }
            }
            closed[0] = true;
            synchronized (wlock) { writeFrame(uout, 8, new byte[] {0x03, (byte) 0xe8}, 0, 2); }
        } catch (IOException e) {
            log("relay: " + e);
        } finally {
            closeQuietly(game);
            closeQuietly(up);
        }
    }

    private static void closeQuietly(Socket s) {
        if (s == null) return;
        try { s.close(); } catch (IOException ignored) { }
    }

    // ---------------------------------------------------------------------------------------------- WebSocket client
    static Socket openWebSocket(String url) throws IOException {
        URI u = URI.create(url);
        boolean tls = "wss".equals(u.getScheme());
        String host = u.getHost();
        int port = u.getPort() > 0 ? u.getPort() : (tls ? 443 : 80);
        String path = u.getRawPath() == null || u.getRawPath().isEmpty() ? "/" : u.getRawPath();
        Socket s;
        if (tls) {
            SSLSocket ssl = (SSLSocket) SSLSocketFactory.getDefault().createSocket(host, port); // host name -> SNI
            // host name check in the handshake (JDK; newer Android) and, on Android, its HTTPS verifier as well (the desktop
            // JDK's default verifier is a stub that refuses everything, so it is only used on Android)
            SSLParameters sp = ssl.getSSLParameters();
            sp.setEndpointIdentificationAlgorithm("HTTPS");
            ssl.setSSLParameters(sp);
            ssl.startHandshake(); // certificate chain against the system store
            boolean android = String.valueOf(System.getProperty("java.vendor")).toLowerCase().contains("android");
            if (android && !HttpsURLConnection.getDefaultHostnameVerifier().verify(host, ssl.getSession())) {
                ssl.close();
                throw new IOException("certificate does not match " + host);
            }
            s = ssl;
        } else {
            s = new Socket(host, port);
        }
        s.setTcpNoDelay(true);
        s.setSoTimeout(0);
        byte[] nonce = new byte[16];
        RNG.nextBytes(nonce);
        String key = base64(nonce);
        String req = "GET " + path + " HTTP/1.1\r\nHost: " + host + (u.getPort() > 0 ? ":" + port : "")
            + "\r\nUpgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Key: " + key
            + "\r\nSec-WebSocket-Version: 13\r\nUser-Agent: MyTurnRevival\r\n\r\n";
        OutputStream out = s.getOutputStream();
        out.write(req.getBytes("US-ASCII"));
        out.flush();
        String head = readHead(s.getInputStream());
        String want;
        try {
            want = base64(MessageDigest.getInstance("SHA-1").digest((key + GUID).getBytes("US-ASCII")));
        } catch (Exception e) {
            throw new IOException(e.toString());
        }
        if (!head.startsWith("HTTP/1.1 101") || !head.toLowerCase().contains(("sec-websocket-accept: " + want).toLowerCase())) {
            s.close();
            throw new IOException("handshake refused: " + head.split("\r\n")[0]);
        }
        return s;
    }

    private static String readHead(InputStream in) throws IOException {
        ByteArrayOutputStream b = new ByteArrayOutputStream();
        int c, last = 0; // the last four bytes, to spot \r\n\r\n
        while ((c = in.read()) >= 0) {
            b.write(c);
            last = (last << 8) | c;
            if (last == 0x0d0a0d0a) return b.toString("US-ASCII");
            if (b.size() > 8192) break;
        }
        throw new IOException("handshake: connection closed");
    }

    /** Client frames are masked (RFC 6455 5.3). */
    static void writeFrame(OutputStream out, int op, byte[] data, int off, int len) throws IOException {
        int hl = len < 126 ? 2 : len < 65536 ? 4 : 10;
        byte[] f = new byte[hl + 4 + len];
        f[0] = (byte) (0x80 | op);
        if (len < 126) f[1] = (byte) (0x80 | len);
        else if (len < 65536) { f[1] = (byte) (0x80 | 126); f[2] = (byte) (len >>> 8); f[3] = (byte) len; }
        else { f[1] = (byte) (0x80 | 127); for (int i = 0; i < 8; i++) f[2 + i] = (byte) (i < 4 ? 0 : len >>> (8 * (7 - i))); }
        byte[] mask = new byte[4];
        RNG.nextBytes(mask);
        System.arraycopy(mask, 0, f, hl, 4);
        for (int i = 0; i < len; i++) f[hl + 4 + i] = (byte) (data[off + i] ^ mask[i & 3]);
        out.write(f);
        out.flush();
    }

    /** Reads one frame into msg[0]; returns its opcode, or -1 at end of stream. */
    static int readFrame(InputStream in, byte[][] msg) throws IOException {
        int b0 = in.read();
        if (b0 < 0) return -1;
        int b1 = readByte(in);
        long len = b1 & 0x7f;
        if (len == 126) len = (readByte(in) << 8) | readByte(in);
        else if (len == 127) { len = 0; for (int i = 0; i < 8; i++) len = (len << 8) | readByte(in); }
        if (len > MAX_MSG) throw new IOException("message too large: " + len);
        byte[] mask = null;
        if ((b1 & 0x80) != 0) { mask = new byte[4]; readFully(in, mask); }
        byte[] p = new byte[(int) len];
        readFully(in, p);
        if (mask != null) for (int i = 0; i < p.length; i++) p[i] ^= mask[i & 3];
        msg[0] = p;
        return b0 & 0x0f;
    }

    private static int readByte(InputStream in) throws IOException {
        int c = in.read();
        if (c < 0) throw new IOException("connection closed");
        return c;
    }

    private static void readFully(InputStream in, byte[] b) throws IOException {
        int o = 0;
        while (o < b.length) {
            int n = in.read(b, o, b.length - o);
            if (n < 0) throw new IOException("connection closed");
            o += n;
        }
    }

    private static final char[] B64 = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/".toCharArray();

    static String base64(byte[] d) {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < d.length; i += 3) {
            int n = (d[i] & 0xff) << 16 | (i + 1 < d.length ? (d[i + 1] & 0xff) << 8 : 0) | (i + 2 < d.length ? d[i + 2] & 0xff : 0);
            sb.append(B64[n >>> 18 & 63]).append(B64[n >>> 12 & 63]);
            sb.append(i + 1 < d.length ? B64[n >>> 6 & 63] : '=').append(i + 2 < d.length ? B64[n & 63] : '=');
        }
        return sb.toString();
    }

    /** Desktop test: java com.eclip5e.myturn.RevivalNet [wsUrl] [port] */
    public static void main(String[] args) throws Exception {
        if (args.length > 0) WS_URL = args[0];
        if (args.length > 1) LISTEN_PORT = Integer.parseInt(args[1]);
        start();
        Thread.sleep(Long.MAX_VALUE);
    }
}
