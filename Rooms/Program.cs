using System.Net;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using Game.Core;
using Game.Persistence;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

var root = Path.GetFullPath("Build");
if (!File.Exists(Path.Combine(root, "index.html")))
    root = Path.GetFullPath("../Build", AppContext.BaseDirectory);
if (!File.Exists(Path.Combine(root, "index.html")))
    throw new FileNotFoundException("Start Rooms from the game directory with a WebGL build.");
var lan = args.Contains("--lan");
static bool Private(IPAddress ip) => ip != null && ip.GetAddressBytes() is
    [10,..] or [192,168,..] or [172,>=16 and <=31,..] or [100,>=64 and <=127,..];
var addresses = NetworkInterface.GetAllNetworkInterfaces()
    .Where(n => lan && n.OperationalStatus == OperationalStatus.Up)
    .SelectMany(n => n.GetIPProperties().UnicastAddresses).Select(a => a.Address)
    .Where(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && Private(ip))
    .Distinct().ToArray();
var links = addresses.Select(ip => $"http://{ip}:8766/").ToArray();
var builder = WebApplication.CreateBuilder();
builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.WebHost.ConfigureKestrel(k => {
    k.Listen(IPAddress.Loopback, 8766);
    foreach (var ip in addresses) k.Listen(ip, 8766);
    k.Limits.MaxRequestBodySize = 2048;
});
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.IncludeFields = true);
var app = builder.Build();
Console.WriteLine("Lac Hong   http://127.0.0.1:8766/   Ctrl+C to stop");
foreach (var url in links) Console.WriteLine("LAN / VPN   " + url);

app.Use(async (ctx, next) => {
    var req = ctx.Request;
    var remote = ctx.Connection.RemoteIpAddress;
    if (remote == null || !(IPAddress.IsLoopback(remote) || Private(remote)) ||
        !(req.Host.Host == "localhost" || IPAddress.TryParse(req.Host.Host, out _)) ||
        (req.Headers.Origin.Count > 0 && req.Headers.Origin.ToString() != "http://" + req.Host)) {
        ctx.Response.StatusCode = 403;
        return;
    }
    ctx.Response.Headers.CacheControl = "no-store";
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["Referrer-Policy"] = "no-referrer";
    if (req.Path == "/") req.Path = "/index.html";
    await next();
});
var types = new FileExtensionContentTypeProvider();
types.Mappings[".bundle"] = "application/octet-stream";
types.Mappings[".gz"] = "application/gzip";
app.UseStaticFiles(new StaticFileOptions {
    FileProvider = new PhysicalFileProvider(root),
    ContentTypeProvider = types,
    OnPrepareResponse = ctx => {
        if (!ctx.File.Name.EndsWith(".gz")) return;
        ctx.Context.Response.Headers.ContentEncoding = "gzip";
        ctx.Context.Response.ContentType = Path.GetExtension(ctx.File.Name[..^3]) switch {
            ".wasm" => "application/wasm", ".js" => "application/javascript", _ => "application/octet-stream"
        };
    }
});
var rooms = new Dictionary<string, Room>();
app.MapPost("/api/room", IResult (Request q, HttpContext ctx) => {
    lock (rooms) {
        var now = DateTime.UtcNow;
        foreach (var old in rooms.Where(p => now - p.Value.Seen.Max() > TimeSpan.FromMinutes(30)).ToArray())
            rooms.Remove(old.Key);
        var code = q.Code ?? "";
        int side = 0;
        Room room;
        if (q.Action == "create") {
            if (rooms.Count >= 32 || q.Red is <0 or >10 || q.Blue is <0 or >10)
                return Results.BadRequest();
            do { code = Convert.ToHexString(RandomNumberGenerator.GetBytes(4)); } while (rooms.ContainsKey(code));
            room = rooms[code] = new Room(q);
            room.Keys[0] = Room.Key();
        } else {
            if (!rooms.TryGetValue(code, out room)) return Results.NotFound();
            if (q.Action == "join") {
                if (room.Keys[1] != null) return Results.Conflict();
                side = 1;
                room.Keys[1] = Room.Key();
            } else {
                side = Array.IndexOf(room.Keys, q.Key);
                if (string.IsNullOrEmpty(q.Key) || side < 0) return Results.Unauthorized();
                if (q.Action == "cancel" && room.Keys[1] == null) {
                    rooms.Remove(code);
                    return Results.Ok();
                }
                if (q.Action == "order") {
                    var match = room.Game;
                    if (room.Keys[1] == null || match.S.result != Result.Playing ||
                        side != match.S.side || q.Frame != match.data.moves.Count)
                        return Results.Conflict();
                    if (q.Resign) {
                        match.data.resign = side;
                        match.S.result = side == 0 ? Result.Blue : Result.Red;
                    } else {
                        if (q.Move == null || q.Frame >= 4000) return Results.BadRequest();
                        try { match.Play(q.Move.Value); }
                        catch (ArgumentException) { return Results.BadRequest(); }
                    }
                } else if (q.Action != "sync") return Results.BadRequest();
            }
        }
        room.Seen[side] = now;
        var data = room.Game.data;
        bool snapshot = q.Frame < 0 || q.Frame > data.moves.Count || q.Action is "join" or "create";
        Move? move = !snapshot && q.Frame < data.moves.Count ? data.moves[q.Frame] : null;
        return Results.Json(new {
            code, side, key = room.Keys[side], paired = room.Keys[1] != null,
            online = now - room.Seen[1-side] < TimeSpan.FromSeconds(20),
            links = snapshot && IPAddress.IsLoopback(ctx.Connection.RemoteIpAddress) ? links : null,
            record = snapshot ? new Record { local=true, tactics=data.tactics, red=data.red, blue=data.blue,
                moves=new(data.moves), resign=data.resign } : null,
            count=data.moves.Count, move, data.resign
        });
    }
});
app.Run();

record Request(string Action, string Code, string Key, int Frame, int Red, int Blue,
               bool Tactics, Move? Move, bool Resign);
sealed class Room(Request config) {
    public readonly string[] Keys = new string[2];
    public readonly DateTime[] Seen = new DateTime[2];
    public readonly Match Game = new(new Record {local=true, tactics=config.Tactics, red=config.Red, blue=config.Blue});
    public static string Key() => Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
}
