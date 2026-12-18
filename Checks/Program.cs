using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Game.Core;
using Game.Rules;
using Game.AI;
using Game.Persistence;
using static Game.Core.Stats;
using static Game.Core.Kind;
class Tests
{
    static void Check(bool ok, string msg)
    {
        if (!ok)
            throw new Exception(msg);
    }
    static State Pair(bool t = false)
    {
        var s = new State { tactical = t };
        s.Add(Commander, 0, Cell("f1"));
        s.Add(Commander, 1, Cell("g12"));
        return s;
    }
    static void CapturePositions()
    {
        foreach(bool tactical in new[]{false,true}) {
            var r=new BoardRules(tactical);
            void Duel(Kind unit,Kind victim,string start,string end,bool enter,bool stay,bool screen=false) {
                var s=Pair(tactical);
                int p=Cell(end), i=s.Add(unit,0,Cell(start));
                int j=s.Add(victim,1,p,1);
                if(screen) s.Add(Infantry,0,Cell("f4"));
                var actions=r.Legal(s).Where(m=>m.id==i && m.to==p).ToArray();
                Check(actions.Any(m=>m.op==Order.Stay)==stay && actions.Any(m=>m.op==Order.Capture)==enter,unit+" vs "+victim+" "+end);
                foreach(var m in actions){
                    var n=r.Apply(s,m);
                    Check(!n.units[j].Alive && n.units[i].pos==(m.op==Order.Stay?Cell(start):p) && n.Key()==r.Preview(s,m).Key(),"occupation "+end);
                }
                if(!stay) {
                    try {r.Apply(s,new Move(i,p,Order.Stay));throw new Exception("illegal stay");}
                    catch(ArgumentException){}
                }
            }
            Duel(Plane,Plane,"e4","e5",true,false);
            Duel(Plane,Tank,"e4","e5",true,true);
            Duel(Artillery,Tank,"d4","g4",true,false,true);
            Duel(Artillery,Navy,"d4","b4",false,true);
            Duel(Artillery,Tank,"e4","e6",true,true);
            Duel(Artillery,Tank,"e4","c4",true,false);
            Duel(Artillery,Tank,"f4","f6",true,true);
            Duel(Navy,Navy,"b3","b6",true,false);
            Duel(Navy,Infantry,"b3","b6",true,true);
            Duel(Navy,Infantry,"b3","c4",true,false);
            Duel(Navy,Tank,"b3","e3",false,true);
            var x=Pair(tactical);
            int h=x.Add(Base,1,Cell("g12"),1);
            x.units[2].carrier=h;
            int a=x.Add(Artillery,0,Cell("g10"));
            Check(!BoardRules.Threat(x,1),"sheltered");
            var next=r.Apply(x,new Move(a,Cell("g12"),Order.Capture));
            Check(next.board[Cell("g12")]==2 && next.units[2].hp==8 && next.units[2].carrier==0 &&
                next.units[a].pos==Cell("g10") && !next.units[h].Alive && next.check==!tactical,"HQ first");
        }
        Console.WriteLine("VN-15-1 capture and garrison tests passed");
    }
    static void FieldExercises()
    {
        for(int i=Study.FieldStart;i<Study.Count;i++) {
            var s=Study.Setup(i,out var g);
            var match=new Match(new Record{lesson=i,tactics=true,local=true,version=3},s);
            Check(s.frontier && s.monsoon && s.View(0).sight.Length==132,"field view");
            for(int step=0;step<3;step++) {
                Check(g.id!=0 && match.rules.Legal(match.S).Exists(m=>m.Same(g)), $"study {i} step {step}");
                match.Play(g);
                if(i<Study.CombinationStart) break;
                if(match.S.result==Result.Red) {
                    Check(step>0,"single order win "+i);
                    break;
                }
                g=Study.Guide(match.S,i,match.rules);
            }
            if(i>=Study.CombinationStart) Check(match.S.result==Result.Red,"combination "+i);
            if(i==23) Check(match.S.durability[Cell("f6")]==8,"repair");
            if(i==24) Check(match.S.units[g.id].watching,"overwatch");
            if(i==25) Check(match.S.Tile(g.to)==Ground.Plain,"grove");
            if(i==26) Check(match.S.units[g.id].Alive && match.S.board[Cell("g4")]==g.id,"safe return");
        }
        Console.WriteLine("VN-14 field exercises and combinations passed");
    }
    static void Main()
    {
        if(int.TryParse(Environment.GetEnvironmentVariable("VN15_SERIES"),out int seeds)){DoctrineTests.Series(seeds);return;}
        if(int.TryParse(Environment.GetEnvironmentVariable("VN15_AUDIT"),out int maps)){DoctrineAudit.Run(maps);return;}
        CapturePositions();
        DoctrineTests.Positions();
        if(Environment.GetEnvironmentVariable("VN15_PRACTICE")=="1") DoctrineTests.ReplayExamples();
        FieldExercises();
        SortieTests.Run();
        VN10.Run();
        FrontierTests.Positions();
        MonsoonTests.Run();
        if(int.TryParse(Environment.GetEnvironmentVariable("VN12_SERIES"),out int v12)){FrontierTests.Series(v12,5);return;}
        if(int.TryParse(Environment.GetEnvironmentVariable("VN11_SERIES"),out int count)){FrontierTests.Series(count);return;}
        Positions.Run();
        if (Environment.GetEnvironmentVariable("POSITIONS_ONLY")=="1") return;
        for (int i = 0; i < 20; i++)
        {
            var st = Study.Setup(i, out var g);
            var rules = new BoardRules(st.tactical);
            Check(rules.Legal(st).Exists(a => a.Same(g)), "study " + i);
            if (i >= 8)
                Check(rules.Apply(st, g).result == Result.Red, "problem " + i);
        }
        foreach (bool t in new[] { false, true })
        {
            var r = new BoardRules(t);
            var s = r.Start();
            Check(s.units.Count(u => u.Alive) == 38 && s.units.Where(u => u.Alive).Select(u => u.k).Distinct().Count() == 11, "roster");
            Check(!r.Legal(s).Any(m => s.units[m.id].k == Base), "base");
            s = Pair(t);
            int a = s.Add(Infantry, 0, Cell("c4")), b = s.Add(Tank, 0, Cell("d4"));
            var j = new Move(a, Cell("d4"), Order.Join);
            s = r.Apply(s, j);
            Check(s.units[a].carrier == b && (!t || s.Used(a) && s.Used(b)), "load");
            s.used = 0;
            s.side = 0;
            s = r.Apply(s, new Move(a, Cell("c4"), Order.Move));
            Check(s.board[Cell("c4")] == a && s.units[a].carrier == 0, "split");
            s = Pair(t);
            a = s.Add(Artillery, 0, Cell("e6"));
            Check(!r.Legal(s).Any(m => m.id == a && m.to == Cell("e7")), "river");
            b = s.Add(Infantry, 1, Cell("e5"));
            var mv = new Move(a, Cell("e5"), Order.Capture);
            var p = r.Preview(s, mv);
            s = r.Apply(s, mv);
            Check(s.Key() == p.Key() && s.units[b].hp == (t ? 2 : 0) && s.units[a].pos == Cell(t?"e6":"e5"), "damage");
            s = Pair(t);
            a = s.Add(Plane, 0, Cell("e3"));
            b = s.Add(Tank, 1, Cell("e5"));
            var defender = s.Add(Guard, 1, Cell("d5"));
            Check(BoardRules.Protector(s, Cell("e5"), 0) == defender, "counter animation source");
            Check(BoardRules.Protector(s, Cell("e5"), 1) == 0, "no friendly counter");
            s = r.Apply(s, new Move(a, Cell("e5"), Order.Stay));
            Check(!s.units[a].Alive && s.units[b].Alive == t && s.units[defender].Alive, "exchange and surviving target");
            s = Pair(t);
            a = s.Add(Infantry, 0, Cell("g11"));
            s.units[2].hp = 1;
            Check(r.Apply(s, new Move(a, Cell("g12"), Order.Capture)).result == Result.Red, "win");
            if (t)
            {
                s = r.Start();
                for (int i = 0; i < 3; i++)
                {
                    var m = r.Legal(s).First();
                    Check(!s.Used(m.id), "used");
                    s = r.Apply(s, m);
                }
                Check(s.side == 1, "turn");
            }
            else
            {
                Check(!r.Legal(Pair()).Any(m => m.to == Cell("g1")), "facing");
            }
            for (int level = 0; level < 3; level++)
            {
                var ai = new Search(r);
                s = r.Start();
                foreach (var _ in ai.Think(s, level, 750))
                {
                }
                Check(r.Legal(s).Exists(m => m.Same(ai.Best)), "AI");
            }
            }
        foreach (var (t,minimal,advanced) in new[]{(true,false,true),(true,false,false),(false,false,false),(false,true,false)})
        {
            int[] results = new int[4];
            Record shortestWin = null;
            Parallel.For(0, 100, new ParallelOptions { MaxDegreeOfParallelism = 3 }, index =>
            {
                var game = new Match(new Record { captureRevision=1, version=3, advanced=advanced, seed=advanced?index+1:0, tactics = t, minimal = minimal });
                var ai = new Search(game.rules, index * 19 + 4);
                for (int i = 0; i < 1200 && game.S.result == 0; i++)
                {
                    var moves = game.rules.Legal(game.S);
                    var m = ai.Quick(game.S, moves, i < 45 ? 24 : 1);
                    if (i < 60 && i % 4 == index % 4)
                    {
                        foreach (var _ in ai.Think(game.S, 1, 150))
                        {
                        }
                        m = ai.Best;
                    }
                    if (i >= 90)
                        ai.Seen.Clear();
                    game.Play(m);
                    foreach (var u in game.S.units)
                    if (u.Alive)
                        Check(game.S.board[u.pos] == (u.carrier > 0 ? u.carrier : u.id), "map mismatch");
                }
                Check(new Match(game.data).S.Key()==game.S.Key(),"restore");
                lock (results)
                {
                    results[(int)game.S.result]++;
                    if ((game.S.result == Result.Red || game.S.result == Result.Blue) &&
                        (shortestWin == null || shortestWin.moves.Count > game.data.moves.Count))
                        shortestWin = game.data;
                }
            });
            Console.WriteLine($"advanced={advanced}, tactics={t}, minimal={minimal}, unfinished/red/blue/draw {string.Join(",", results)}");
            Check(results[0] == 0, "limit");
            if (shortestWin != null && Environment.GetEnvironmentVariable("WRITE_REPLAYS")=="1")
            {
                System.IO.Directory.CreateDirectory("QA/samples");
                string name=advanced?"advanced":t?"tactical":minimal?"minimal":"classic";
                var restored=new Match(shortestWin);
                Check(restored.S.result!=Result.Playing,"nonterminal sample");
                System.IO.File.WriteAllText($"QA/samples/{name}.json",System.Text.Json.JsonSerializer.Serialize(
                    shortestWin,new System.Text.Json.JsonSerializerOptions{IncludeFields=true}));
                Console.WriteLine($"{name} replay: {shortestWin.moves.Count} orders, {restored.S.result}");
            }
        }
    }
}
