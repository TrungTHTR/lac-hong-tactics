using System;
using System.Linq;
using Game.Core;
using Game.Persistence;
using Game.Rules;
using static Game.Core.Kind;
using static Game.Core.Stats;
static class VN10 {
    static void Assert(bool valid,string name) { if(!valid) throw new Exception("VN10 "+name); }
    public static void Run(){
        var rules=new BoardRules(true,false,false,true,42);
        State Empty(){
            var s=new State {modern=true,tactical=true,advanced=true,seed=42,tiles=new Ground[132]};
            s.Add(Commander,0,Cell("g1")); s.Add(Commander,1,Cell("g12")); return s;
        }
        for(int n=1;n<=1000;n++){
            var r=new BoardRules(true,false,false,true,n);
            var a=r.Start();
            Assert(Battlefield.Balanced(a.tiles) && a.tiles.SequenceEqual(r.Start().tiles),"connected");
            Assert(a.units.All(u=>!u.Alive || a.Tile(u.pos)==Ground.Plain),"spawn");
            Assert(a.tiles.Count(t=>t==Ground.Grove)==4 && a.tiles.Count(t=>t==Ground.Reef)==2,"counts");
            Assert(Enumerable.Range(0,66).Sum(a.Shield)==Enumerable.Range(66,66).Sum(a.Shield),"cover");
            Assert(a.units.Where(u=>u.k==Base).All(u=>u.hp==12),"base");
            int weather=a.weather,next=a.forecast;
            a.turn=2;a.Climate();Assert(a.weather==weather,"blue weather");
            a.turn=3;a.Climate();Assert(a.weather==next,"forecast");
        }
        var s=Empty();
        int h=s.Add(Base,1,Cell("g11"),1), i=s.Add(Tank,0,Cell("g10"));
        s.side=1;
        s=rules.Apply(s,new Move(2,Cell("g11"),Order.Join));
        s=rules.Apply(s,Move.Pass);
        s=rules.Apply(s,new Move(i,Cell("g11"),Order.Capture));
        Assert(s.board[Cell("g11")]==2 && !s.units[h].Alive && s.units[2].carrier==0 &&
            s.units[2].hp==8 && s.units[i].pos==Cell("g10") && s.result==0,"evacuate");
        s=Empty();
        i=s.Add(Infantry,0,Cell("c4"));
        bool Has(string to)=>rules.Legal(s).Any(m=>m.id==i && m.to==Cell(to));
        Assert(Has("a4") && Has("b4"),"swim");
        s.modern=false;Assert(!Has("a4") && !Has("b4"),"old swim");
        s=Empty();i=s.Add(Infantry,0,Cell("f5"));
        Assert(Has("f7") && !Has("h5"),"river swim");
        s=Empty();i=s.Add(Plane,0,Cell("e3"));s.Add(Guard,1,Cell("d5"));
        var fall=new Move(i,Cell("e7"),Order.Intercept);
        Assert(BoardRules.FallCell(s,fall)==Cell("e5") && !rules.Apply(s,fall).units[i].Alive,"guard");
        s.weather=2;Assert(Has("e6") && !Has("e7"),"rain");
        s.weather=3;Assert(Has("e5") && !Has("e6"),"storm");
        s=Empty();i=s.Add(Navy,0,Cell("b1"));s.tiles[Cell("b3")]=Ground.Reef;
        Assert(Has("b2") && !Has("b4") && !Has("b3"),"reef");
        s=Empty();i=s.Add(Tank,0,Cell("e2"));s.tiles[Cell("e3")]=Ground.Hill;
        Assert(Has("e3") && !Has("e4"),"hill");
        s.tiles[Cell("e3")]=Ground.Peak;Assert(!Has("e3") && !Has("e4"),"peak");
        s.tiles[Cell("e3")]=Ground.Pit;int j=s.Add(Infantry,1,Cell("e3"));
        var attack=new Move(i,Cell("e3"),Order.Capture);
        Assert(rules.Preview(s,attack).units[j].hp==2 && rules.Apply(s,attack).units[j].hp==2,"pit");
        s.tiles[Cell("e3")]=Ground.Grove;
        Assert(s.View(0).board[Cell("e3")]==j,"nearby");
        s=Empty();i=s.Add(Tank,0,Cell("e2"));j=s.Add(Infantry,1,Cell("e4"));
        s.tiles[Cell("e4")]=Ground.Grove;
        Assert(s.View(0).board[Cell("e4")]==0 && s.View(1).board[Cell("e4")]==j,"hidden");
        s=rules.Apply(s,new Move(i,Cell("e4"),Order.Move));
        Assert(s.units[i].pos==Cell("e2") && s.View(0).board[Cell("e4")]==j && s.Used(i),"contact");
        Console.WriteLine("VN10 positions and 1000 maps passed");
    }
}
