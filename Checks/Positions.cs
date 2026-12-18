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
        Assert(classic.Legal(x).Any(m => m.id == air && m.to == Cell("h4")) && !classic.Legal(x).Any(m => m.id == air && m.to == Cell("b4")), "overflight and sea");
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
        var mini = new BoardRules(minimal:true).Start();
        Assert(mini.minimal && !mini.tactical && mini.units.Count(u => u.Alive) == 26, "minimal");
        foreach (var u in mini.units.Where(u=>u.Alive && u.side==0))
        {
            var mirror = mini.units[mini.board[11*(11-u.pos/11)+u.pos%11]];
            Assert(mirror.Alive && mirror.side==1 && mirror.k==u.k, "symmetry");
        }
        Assert(mini.units.Where(u=>u.Alive).Select(u=>u.k).Distinct().Count()==11, "all types");
        foreach (bool tactical in new[]{false,true})
        {
            var rules = new BoardRules(tactical);
            x = Setup(tactics:tactical);
            air = x.Add(Plane, 0, Cell("c8"));
            int foe = x.Add(Infantry, 1, Cell("e8"));
            Assert(rules.Legal(x).Any(m=>m.id==air && m.to==Cell("g8") && m.op==Order.Move),"four across frontier");
            int circle = x.Add(Missile,1,Cell("e10"));
            Assert(BoardRules.Circle(x,Cell("e8"),0)==circle && BoardRules.Circle(x,Cell("d8"),0)==0 &&
                BoardRules.Circle(x,Cell("e10"),0)==circle && BoardRules.Circle(x,Cell("e8"),1)==0,"radius");
            foreach(string cell in new[]{"e8","g8","e10"})
            {
                var flight = rules.Legal(x).Single(m=>m.id==air && m.to==Cell(cell));
                Assert(flight.op==Order.Intercept && BoardRules.FallCell(x,flight)==Cell(cell=="e10"?"d9":"e8"),"first contact");
                var crash=rules.Apply(x,flight);
                Assert(!crash.units[air].Alive && crash.units[foe].hp==5 && crash.units[circle].Alive &&
                    crash.board[Cell("c8")]==0 && crash.Key()==rules.Preview(x,flight).Key(),"flight cancelled");
            }
            x = Setup(tactics:tactical);
            int hero=x.Add(Artillery,0,Cell("e10"));
            var reward=rules.Apply(x, tactical ? new Move(hero,Cell("g12"),Order.Capture) : new Move(hero,Cell("g10"),Order.Move));
            Assert(reward.units[hero].hero && reward.check==!tactical && reward.units[hero].checking==!tactical,"merit");
            if(!tactical)
            {
                var escaped=rules.Apply(reward,new Move(2,Cell("h12"),Order.Move));
                Assert(!escaped.check && escaped.units[hero].hero && !escaped.units[hero].checking,"permanent");
            }
        }
        // Return trips, passengers and both sides use the same rules as a new game.
        foreach (int team in new[]{0,1})
        {
            x=Setup(blue:"c12");
            x.side=team;
            var file=team==0?"e":"i";
            int jet=x.Add(Plane,team,Cell(file+"8"));
            int rider=x.Add(Infantry,team,Cell(file+"8"));
            x.board[x.units[jet].pos]=jet;
            x.units[rider].carrier=jet;
            int zone=x.Add(Missile,1-team,Cell("g10"));
            int end=Cell(file+"11");
            var flight=classic.Legal(x).Single(m=>m.id==jet && m.to==end);
            var lost=classic.Apply(x,flight);
            Assert(flight.op==Order.Intercept && BoardRules.FallCell(x,flight)==Cell(file+"10"),"crossing");
            Assert(!lost.units[rider].Alive && !lost.units[jet].Alive && lost.units[zone].Alive,"group lost");
            x.units[zone].carrier=x.Add(Engineer,1-team,Cell("g10"));
            Assert(classic.Legal(x).Any(m=>m.id==jet && m.to==end && m.op==Order.Move),"stowed circle");
        }
        x=Setup();
        x.side=1;
        var blueArt=x.Add(Artillery,1,Cell("h4"));
        int blocker=x.Add(Infantry,1,Cell("j2"));
        var discovered=classic.Apply(x,new Move(blocker,Cell("i2"),Order.Move));
        Assert(discovered.check && discovered.units[blueArt].hero && !discovered.units[blocker].hero,"discovered blue check");
        x=Setup();
        air=x.Add(Plane,0,Cell("g8"));
        x.Add(Missile,1,Cell("i10"));
        Assert(!BoardRules.Threat(x,1),"cannot check through restricted airspace");
        x=Setup();
        int eng=x.Add(Engineer,0,Cell("d6"));
        int gun=x.Add(Artillery,0,Cell("d5"));
        x=classic.Apply(x,new Move(gun,Cell("d6"),Order.Join));
        x=classic.Apply(x,new Move(2,Cell("h12"),Order.Move));
        x=classic.Apply(x,new Move(eng,Cell("d7"),Order.Move));
        Assert(x.units[gun].pos==Cell("d7") && x.units[gun].carrier==eng,"pontoon crossing");
        var old = new Match(new Record{version=1});
        Assert(old.S.legacy && !new Match(new Record()).S.legacy,"legacy routing");
        foreach(string sample in new[]{"classic","tactical"})
        {
            var json=System.IO.File.ReadAllText(System.IO.Path.Combine(AppContext.BaseDirectory,"../../../../QA/samples/",sample+".json"));
            var restored=new Match(System.Text.Json.JsonSerializer.Deserialize<Record>(json,new System.Text.Json.JsonSerializerOptions{IncludeFields=true}));
            Assert(restored.S.result==Result.Blue && restored.S.legacy,"VN07 saved "+sample);
        }
        Console.WriteLine("Position checks passed");
    }
}
