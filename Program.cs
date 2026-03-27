using System.Net;
using System.Net.Sockets;
using System.Text;
using lesson_6_DZ.Services;
using lesson_6_DZ.Utils;

namespace lesson_6_DZ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserService service = new UserService();

            TcpListener server = new TcpListener(IPAddress.Any, 8080);
            server.Start();

            Console.WriteLine("Server running on http://localhost:8080");

            while (true)
            {
                var client = server.AcceptTcpClient();
                var stream = client.GetStream();

                byte[] buffer = new byte[4096];
                int bytes = stream.Read(buffer, 0, buffer.Length);

                if (bytes == 0)
                {
                    client.Close();
                    continue;
                }

                string request = Encoding.UTF8.GetString(buffer, 0, bytes);

                string path = HttpHelper.GetPath(request);
                string response = "";


                // READ
                if (path.StartsWith("/users"))
                {
                    var users = service.GetAll();

                    string html = "<h1>Users</h1><a href='/create'>Create</a>";

                    foreach (var u in users)
                    {
                        html += $"<p>{u.Id} {u.Username} " +
                                $"<a href='/edit?id={u.Id}'>Edit</a> " +
                                $"<a href='/delete?id={u.Id}'>Delete</a></p>";
                    }

                    response = HttpHelper.Ok(html);
                }

                // CREATE
                else if (path.StartsWith("/create"))
                {
                    var query = HttpHelper.ParseQuery(path);

                    if (query.ContainsKey("username"))
                    {
                        service.Create(query["username"], query["password"]);
                        response = HttpHelper.Ok("<p>User created</p><a href='/users'>Back</a>");
                    }
                    else
                    {
                        response = HttpHelper.Ok(
                            "<form>" +
                            "Username: <input name='username'/><br>" +
                            "Password: <input name='password'/><br>" +
                            "<button type='submit'>Create</button>" +
                            "</form>"
                        );
                    }
                }

                // EDIT
                else if (path.StartsWith("/edit"))
                {
                    var query = HttpHelper.ParseQuery(path);

                    if (query.ContainsKey("username"))
                    {
                        int id = int.Parse(query["id"]);
                        service.Update(id, query["username"], query["password"]);
                        response = HttpHelper.Ok("<p>Updated</p><a href='/users'>Back</a>");
                    }
                    else
                    {
                        int id = int.Parse(query["id"]);
                        var user = service.Get(id);

                        response = HttpHelper.Ok(
                            $"<form>" +
                            $"<input type='hidden' name='id' value='{id}'/>" +
                            $"Username: <input name='username' value='{user.Username}'/><br>" +
                            $"Password: <input name='password' value='{user.Password}'/><br>" +
                            "<button type='submit'>Save</button>" +
                            "</form>"
                        );
                    }
                }

                // DELETE
                else if (path.StartsWith("/delete"))
                {
                    var query = HttpHelper.ParseQuery(path);

                    int id = int.Parse(query["id"]);
                    service.Delete(id);

                    response = HttpHelper.Ok("<p>Deleted</p><a href='/users'>Back</a>");
                }

                else if (path == "/")
                {
                    response = HttpHelper.Ok("<h1>Welcome</h1><a href='/users'>Go to Users</a>");
                }

                else
                {
                    response = HttpHelper.Ok("<h1>404</h1>");
                }

                byte[] data = Encoding.UTF8.GetBytes(response);
                stream.Write(data, 0, data.Length);

                client.Close();
            }
        }
    }
}
