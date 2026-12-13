using System.Text.Json;
using Game.Persistence;
using Microsoft.Data.Sqlite;

// One Rooms process per database. The HTTP handler serializes changes under its room lock.
sealed class RoomStore : IDisposable
{
    readonly SqliteConnection db;
    static readonly JsonSerializerOptions Json = new() { IncludeFields = true };
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);

    public RoomStore(string directory)
    {
        Directory.CreateDirectory(directory);
        db = new SqliteConnection(new SqliteConnectionStringBuilder {
            DataSource = Path.Combine(directory, "rooms.sqlite3"), Pooling = false,
            DefaultTimeout = 3
        }.ToString());
        db.Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            PRAGMA journal_mode=WAL;
            PRAGMA synchronous=FULL;
            CREATE TABLE IF NOT EXISTS rooms(
                code TEXT PRIMARY KEY, red_hash TEXT NOT NULL, blue_hash TEXT,
                last_seen INTEGER NOT NULL, record TEXT NOT NULL);
            """;
        cmd.ExecuteNonQuery();
    }

    public Dictionary<string,Room> Load()
    {
        var rooms = new Dictionary<string,Room>();
        using var cmd = db.CreateCommand();
        cmd.CommandText = "DELETE FROM rooms WHERE last_seen < $cutoff";
        cmd.Parameters.AddWithValue("$cutoff", (DateTime.UtcNow - Lifetime).Ticks);
        cmd.ExecuteNonQuery();
        cmd.CommandText = "SELECT code,red_hash,blue_hash,last_seen,record FROM rooms";
        cmd.Parameters.Clear();
        using var rows = cmd.ExecuteReader();
        while (rows.Read()) {
            var game = JsonSerializer.Deserialize<Record>(rows.GetString(4), Json);
            var room = new Room(game) { Saved = new DateTime(rows.GetInt64(3), DateTimeKind.Utc) };
            room.Keys[0] = rows.GetString(1);
            if (!rows.IsDBNull(2)) room.Keys[1] = rows.GetString(2);
            rooms.Add(rows.GetString(0), room);
        }
        return rooms;
    }

    public void Save(string code, Room room, DateTime now, bool changed)
    {
        // Sync polls run every 550 ms. Coalesce presence writes, never orders.
        if (!changed && now - room.Saved < TimeSpan.FromSeconds(15)) return;
        using var cmd = db.CreateCommand();
        cmd.Parameters.AddWithValue("$code", code);
        cmd.Parameters.AddWithValue("$time", now.Ticks);
        if (changed) {
            cmd.CommandText = """
                INSERT OR REPLACE INTO rooms(code,red_hash,blue_hash,last_seen,record)
                VALUES($code,$red,$blue,$time,$game)
                """;
            cmd.Parameters.AddWithValue("$red", room.Keys[0]);
            cmd.Parameters.AddWithValue("$blue", (object)room.Keys[1] ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$game", JsonSerializer.Serialize(room.Game.data, Json));
        } else {
            cmd.CommandText = "UPDATE rooms SET last_seen=$time WHERE code=$code";
        }
        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Room write failed");
        room.Saved = now;
    }

    public void Delete(string code)
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = "DELETE FROM rooms WHERE code=$code";
        cmd.Parameters.AddWithValue("$code", code);
        cmd.ExecuteNonQuery();
    }

    public bool Healthy()
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = "SELECT count(*) FROM rooms";
        return cmd.ExecuteScalar() != null;
    }

    public void Dispose() => db.Dispose();
}
