using System;
using System.Collections.Generic;
using System.Text;

namespace lesson_6_DZ.Utils
{
    public static class HttpHelper
    {
        public static string GetPath(string request)
        {
            if (string.IsNullOrWhiteSpace(request))
                return "/";

            var lines = request.Split("\r\n");

            if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0]))
                return "/";

            var parts = lines[0].Split(' ');

            if (parts.Length < 2)
                return "/";

            return parts[1];
        }

        public static Dictionary<string, string> ParseQuery(string path)
        {
            var dict = new Dictionary<string, string>();

            if (!path.Contains("?")) return dict;

            var query = path.Split('?')[1];
            var pairs = query.Split('&');

            foreach (var p in pairs)
            {
                var kv = p.Split('=');
                if (kv.Length == 2)
                    dict[kv[0]] = kv[1];
            }

            return dict;
        }

        public static string Ok(string html)
        {
            return "HTTP/1.1 200 OK\r\nContent-Type: text/html\r\n\r\n" + html;
        }
    }
}
