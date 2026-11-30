// Revival settings that the original client had as string literals (login host, ...), so ported code asks here instead.
// Server: command line "-gameServer http://host:port" > <hot dir>/server.txt (BuildContent -gameServer ...) > the local test server.
using System;
using System.IO;

namespace Revival.Game
{
    public static class RevivalConfig
    {
        public const string DefaultServer = "http://127.0.0.1:10819";

        static string _server;

        /// <summary>Usercenter base URL without trailing slash, e.g. "http://127.0.0.1:10819" or "https://myturn.eclip5e.com".
        /// Stands for Constant.LOGIN_URL_PREFIX ("http://" + AppInfo.loginUrl + ":10819") of the original client.</summary>
        public static string Server
        {
            get
            {
                if (_server != null) return _server;
                string s = Arg("-gameServer");
                if (s == null && Entry.HotDir != null)
                {
                    string f = Path.Combine(Entry.HotDir, "server.txt");
                    if (File.Exists(f)) s = File.ReadAllText(f).Trim();
                }
                _server = (string.IsNullOrEmpty(s) ? DefaultServer : s).TrimEnd('/');
                return _server;
            }
        }

        /// <summary>Host part of <see cref="Server"/>.</summary>
        public static string ServerHost => new Uri(Server).Host;

        /// <summary>The game server address the usercenter hands out is the one the Android emulator sees (10.0.2.2) or a
        /// loopback meant for the old APK's WebSocket relay; both mean "the machine the usercenter runs on".</summary>
        public static string MapGameHost(string ip)
        {
            if (string.IsNullOrEmpty(ip) || ip == "10.0.2.2" || ip == "127.0.0.1" || ip == "localhost") return ServerHost;
            return ip;
        }

        static string Arg(string name)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, name);
            return i >= 0 && i + 1 < a.Length && !a[i + 1].StartsWith("-") ? a[i + 1] : null;
        }
    }
}
