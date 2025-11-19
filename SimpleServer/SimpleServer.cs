using System.Net;

//FOR USE IN A CONSOLE APPLICATION
namespace SimpleServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string cdnLocation = "C:\\Users\\Public\\CDN";

            HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8000/");
            listener.Start();

            Console.WriteLine("Server running at http://localhost:8000/");
            Console.WriteLine("Serving: " + cdnLocation);

            while (true)
            {
                var ctx = listener.GetContext();
                string filePath = Path.Combine(cdnLocation, ctx.Request.RawUrl.TrimStart('/'));

                if (!File.Exists(filePath))
                {
                    ctx.Response.StatusCode = 404;
                }
                else
                {
                    byte[] data = File.ReadAllBytes(filePath);
                    ctx.Response.ContentType = "application/octet-stream";
                    ctx.Response.OutputStream.Write(data, 0, data.Length);

                    Console.WriteLine($"Served: {filePath}");
                }

                ctx.Response.OutputStream.Close();
            }
        }
    }
}
