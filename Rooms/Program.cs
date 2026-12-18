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
var vpn = args.Contains("--vpn");
var lan = !vpn && args.Contains("--lan");
var dns = Environment.GetEnvironmentVariable("LACHONG_MAGICDNS");
if (dns != null && (lan || vpn || !dns.EndsWith(".ts.net", StringComparison.Ordinal) ||
    Uri.CheckHostName(dns) != UriHostNameType.Dns || dns.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-' && c != '.')))
    throw new ArgumentException("Expected a MagicDNS FQDN and loopback-only mode");
var origin = dns == null ? null : "https://" + dns;
string login = null;
static bool Private(IPAddress ip) => ip != null && ip.GetAddressBytes() is
    [10,..] or [192,168,..] or [172,>=16 and <=31,..] or [100,>=64 and <=127,..];
var addresses = NetworkInterface.GetAllNetworkInterfaces()
    .Where(n => lan && n.OperationalStatus == OperationalStatus.Up)
    .SelectMany(n => n.GetIPProperties().UnicastAddresses).Select(a => a.Address)
    .Where(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && Private(ip))
    .Distinct().ToArray();
var links = addresses.Select(ip => $"http://{ip}:8766/").ToArray();
if (origin != null) links = new[] { origin + "/" };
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
    bool localHost = req.Host.Host == "localhost" || IPAddress.TryParse(req.Host.Host, out _);
    var expectedOrigin = origin ?? "http://" + req.Host;
    if (remote == null || !(IPAddress.IsLoopback(remote) || Private(remote)) ||
        (dns == null ? !localHost : !IPAddress.IsLoopback(remote) ||
            (req.Host.Value != dns && req.Host.Value != "127.0.0.1:8766")) ||
        (req.Headers.Origin.Count > 0 && req.Headers.Origin.ToString() != expectedOrigin)) {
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
if (vpn) {
    // The sign-in URL stays on loopback. The VPN helper always forwards the VPN Host.
    app.MapGet("/vpn", IResult (HttpContext ctx) => {
        if (ctx.Request.Host.Value != "127.0.0.1:8766" || !IPAddress.IsLoopback(ctx.Connection.RemoteIpAddress))
            return Results.NotFound();
        if (Volatile.Read(ref links).Length != 0) return Results.Redirect("/");
        var target = Volatile.Read(ref login);
        if (target != null) return Results.Redirect(target);
        return Results.Content("<meta charset=utf-8><meta http-equiv=refresh content=3>Đang kết nối VPN…", "text/html; charset=utf-8");
    });
    var helper = Path.Combine(AppContext.BaseDirectory, "PrivateVPN.exe");
    if (!File.Exists(helper)) throw new FileNotFoundException("Build PrivateVPN first.");
    var proc = new System.Diagnostics.Process {
        StartInfo = new(helper) { UseShellExecute=false, RedirectStandardOutput=true, RedirectStandardInput=true }
    };
    proc.StartInfo.Environment.Remove("TS_AUTHKEY");
    proc.StartInfo.Environment.Remove("TS_AUTH_KEY");
    proc.OutputDataReceived += (_, line) => {
        var msg = line.Data;
        if (msg == null) return;
        if (msg.StartsWith("LOGIN ") && Uri.TryCreate(msg[6..], UriKind.Absolute, out var uri)
            && uri.Scheme == "https" && uri.Host == "login.tailscale.com") {
            Volatile.Write(ref login, uri.AbsoluteUri);
            Console.WriteLine("VPN sign-in on this computer: http://127.0.0.1:8766/vpn");
        }
        if (msg.StartsWith("IP ") && IPAddress.TryParse(msg[3..], out var ip) && Private(ip)) {
            Volatile.Write(ref login, null);
            Volatile.Write(ref links, new[] { $"http://{ip}:8766/" });
            Console.WriteLine($"VPN   http://{ip}:8766/");
        }
    };
    proc.EnableRaisingEvents = true;
    proc.Exited += (_, _) => {
        Console.WriteLine("VPN disconnected. Stopping Rooms.");
        app.Lifetime.StopApplication();
    };
    app.Lifetime.ApplicationStarted.Register(() => { proc.Start(); proc.BeginOutputReadLine(); });
    app.Lifetime.ApplicationStopping.Register(() => { if (!proc.HasExited) proc.StandardInput.Close(); });
}
using var store = new RoomStore(Environment.GetEnvironmentVariable("LACHONG_DATA") ??
    Path.Combine(Directory.GetParent(root).FullName, "RoomsData"));
var rooms = store.Load();
bool failed = false;
app.MapGet("/healthz", IResult () => {
    lock (rooms) return !failed && store.Healthy() && File.Exists(Path.Combine(root,"index.html"))
        ? Results.Ok(new { status="ok" }) : Results.StatusCode(503);
});
app.MapPost("/api/room", IResult (Request q, HttpContext ctx) => {
    lock (rooms) {
        if (failed) return Results.StatusCode(503);
        var inviteUrls = Volatile.Read(ref links);
        if (vpn && inviteUrls.Length == 0) return Results.StatusCode(503);
        var now = DateTime.UtcNow;
        foreach (var old in rooms.Where(p => now - p.Value.LastActive > RoomStore.Lifetime).ToArray()) {
            store.Delete(old.Key);
            rooms.Remove(old.Key);
        }
        var code = q.Code ?? "";
        var key = q.Key;
        int side = 0;
        Room room;
        if (q.Action == "create") {
            if ((q.Advanced && !q.Tactics) || (q.Minimal && q.Tactics) || rooms.Count >= 32 || q.Red is <0 or >10 || q.Blue is <0 or >10)
                return Results.BadRequest();
            do { code = Convert.ToHexString(RandomNumberGenerator.GetBytes(4)); } while (rooms.ContainsKey(code));
            room = rooms[code] = new Room(new Record {captureRevision=Record.CurrentCaptures, version=q.Advanced?5:3, advanced=q.Advanced, seed=q.Advanced ? RandomNumberGenerator.GetInt32(1,int.MaxValue) : 0, local=true, tactics=q.Tactics, minimal=q.Minimal, red=q.Red, blue=q.Blue});
            key = Room.Key();
            room.Keys[0] = Room.Hash(key);
        } else {
            if (!rooms.TryGetValue(code, out room)) return Results.NotFound();
            if (q.Action == "join") {
                if (room.Keys[1] != null) return Results.Conflict();
                side = 1;
                key = Room.Key();
                room.Keys[1] = Room.Hash(key);
            } else {
                side = Array.IndexOf(room.Keys, Room.Hash(key ?? ""));
                if (string.IsNullOrEmpty(q.Key) || side < 0) return Results.Unauthorized();
                if (q.Action == "cancel" && room.Keys[1] == null) {
                    store.Delete(code);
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
        try {
            store.Save(code, room, now, q.Action != "sync");
        } catch (Exception e) {
            // Do not let other requests see a change that SQLite did not acknowledge.
            failed = true;
            app.Logger.LogError(e, "Room persistence failed. Restart required.");
            app.Lifetime.StopApplication();
            return Results.StatusCode(503);
        }
        var data = room.Game.data;
        bool snapshot = q.Frame < 0 || q.Frame > data.moves.Count || q.Action is "join" or "create";
        bool privateBoard=data.advanced && room.Game.S.result==Result.Playing;
        if(data.advanced && (q.Frame!=data.moves.Count || !privateBoard)) snapshot=true;
        Move? visible=null;
        if(privateBoard && q.Frame>=0 && q.Frame==data.moves.Count-1) {
            var last=data.moves[q.Frame];
            var prev=room.Game.frames[q.Frame];
            if(last.id>0 && (prev.side==side || (!prev.HiddenFrom(side,prev.units[last.id]) && prev.Visible(side,last.to) &&
                !room.Game.S.HiddenFrom(side,room.Game.S.units[last.id]))) &&
                !(last.op==Order.Move && prev.board[last.to]!=0)) visible=Game.Rules.BoardRules.Resolve(prev,last);
        }
        Move? move = !snapshot && q.Frame < data.moves.Count ? data.moves[q.Frame] : null;
        return Results.Json(new {
            code, side, key, paired = room.Keys[1] != null,
            online = now - room.Seen[1-side] < TimeSpan.FromSeconds(20),
            links = snapshot && IPAddress.IsLoopback(ctx.Connection.RemoteIpAddress) ? inviteUrls : null,
            visible, view=privateBoard && snapshot ? room.Game.S.View(side) : null,
            record = snapshot ? new Record { captureRevision=data.captureRevision, local=true, advanced=data.advanced, seed=data.seed, human=side, version=data.version, minimal=data.minimal, tactics=data.tactics, red=data.red, blue=data.blue,
                moves=privateBoard ? new() : new(data.moves), resign=data.resign } : null,
            count=data.moves.Count, move, data.resign
        });
    }
});
app.Run();

record Request(string Action, string Code, string Key, int Frame, int Red, int Blue,
               bool Tactics, Move? Move, bool Resign, bool Minimal=false, bool Advanced=false);
sealed class Room(Record record) {
    public readonly string[] Keys = new string[2];
    public readonly DateTime[] Seen = new DateTime[2];
    public readonly Match Game = new(record);
    public DateTime Saved;
    public DateTime LastActive => Seen.Max() > Saved ? Seen.Max() : Saved;
    public static string Hash(string key) => Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(key)));
    public static string Key() => Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
}
