using System;
using System.Linq;
using Game.Core;
using Game.Rules;
using Game.Persistence;
using static Game.Core.Kind;
using static Game.Core.Stats;

static class Positions
{
    static void Assert(bool condition, string name)
    {
        if (!condition)
            throw new Exception(name);
    }
    static State Setup(string red = "k1", string blue = "g12", bool tactics = false)
    {
        var s = new State { tactical = tactics };
        s.Add(Commander, 0, Cell(red));
        s.Add(Commander, 1, Cell(blue));
        return s;
    }
    public static void Run()
    {
        var classic = new BoardRules();
        // Eleven adjacent roles and each role's reach in unobstructed positions.
        var cases = new (Kind kind, string from, string yes, string no)[]{
   (Infantry,"e5","e6","f6"),(Militia,"e5","f6","e7"),(Engineer,"e5","d5","f6"),
   (Tank,"e5","e7","e8"),(Artillery,"e3","h6","i7"),(Guard,"e5","e6","d6"),
   (Missile,"e5","e3","c3"),(Plane,"e5","i9","j10"),(Navy,"a3","a7","a8")};
        foreach (var v in cases)
        {
            var state = Setup();
            int id = state.Add(v.kind, 0, Cell(v.from));
            var ms = classic.Legal(state).Where(m => m.id == id).ToList();
            Assert(ms.Any(m => m.to == Cell(v.yes)) && !ms.Any(m => m.to == Cell(v.no)), v.kind.ToString());
        }
        var x = Setup("k1", "c12");
        x.Add(Infantry, 1, Cell("k2"));
        x.Add(Infantry, 1, Cell("j1"));
        x.Add(Militia, 1, Cell("j2"));
        Assert(classic.Outcome(x) == Result.Blue && x.check, "checkmate in corner");
        x = Setup("k1", "c12");
        x.Add(Militia, 1, Cell("j3"));
        x.Add(Militia, 1, Cell("i2"));
        x.Add(Infantry, 0, Cell("k2"));
        x.Add(Infantry, 0, Cell("j1"));
        Assert(!BoardRules.Threat(x, 0), "not in check");
        x = Setup();
        int heavy = x.Add(Guard, 0, Cell("g6"));
        Assert(!classic.Legal(x).Any(m => m.id == heavy && m.to == Cell("g7")), "ford");
        x = Setup();
        int air = x.Add(Plane, 0, Cell("d4"));
        x.Add(Guard, 1, Cell("f5"));
        Assert(!classic.Legal(x).Any(m => m.id == air && (m.to == Cell("h4") || m.to == Cell("b4"))), "blocked path or sea");
        x = Setup();
        var match = new Match(new Record(), x);
        for (int i = 0; i < 2; i++)
        {
            match.Play(new Move(1, Cell("k2"), Order.Move));
            match.Play(new Move(2, Cell("g11"), Order.Move));
            match.Play(new Move(1, Cell("k1"), Order.Move));
            match.Play(new Move(2, Cell("g12"), Order.Move));
        }
        Assert(match.S.result == Result.Draw, "threefold");
        var replay = new Match(match.data, Setup());
        Assert(replay.S.Key() == match.S.Key() && replay.S.result == Result.Draw, "replay");
        x = Setup(tactics: true);
        int pawn = x.Add(Infantry, 0, Cell("f4"));
        int tank = x.Add(Tank, 0, Cell("g4"));
        var tactics = new BoardRules(true);
        x = tactics.Apply(x, new Move(pawn, Cell("g4"), Order.Join));
        Assert(tactics.Legal(x).All(m => m.id != tank && m.id != pawn), "join cooldown");
        x = tactics.Apply(x, Move.Pass);
        Assert(x.side == 1 && x.used == 0 && x.steps == 0, "early end");
        Console.WriteLine("Position checks passed");
    }
}
