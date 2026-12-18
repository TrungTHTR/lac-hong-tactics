using System;
using System.Linq;
using Game.Core;
using Game.Persistence;
using Game.Rules;
using static Game.Core.Kind;
using static Game.Core.Stats;

static class MonsoonTests
{
    static readonly BoardRules rules=new BoardRules(true,false,false,true,42,true,true);
    static void Check(bool ok,string label){ if(!ok) throw new Exception("VN-12 "+label); }
    static State Pair(Kind kind,string pos,Ground ground=Ground.Plain)
    {
        var s=new State {advanced=true,modern=true,tactical=true,monsoon=true,seed=42,tiles=new Ground[132]};
        s.Add(Commander,0,Cell("g1")); s.Add(Commander,1,Cell("g12"));
        s.Add(kind,0,Cell(pos)); s.tiles[Cell(pos)]=ground;
        s.Climate(); s.weather=0; s.surface=new int[132]; s.InitFrontier(); return s;
    }
    static Move M(int id,string cell,Order op=Order.Move)=>new Move(id,Cell(cell),op);
    static bool Has(State s,Move m){s.Observe();return rules.Legal(s).Exists(q=>q.Same(m));}
    public static void Run()
    {
        var s=Pair(Plane,"d3");
        s.Add(Infantry,0,Cell("d4"));s.Add(Tank,1,Cell("d5"));
        Check(Has(s,M(3,"d7")) && rules.Apply(s,M(3,"d7")).board[Cell("d7")]==3,"overflight");
        s.tiles[Cell("d6")]=Ground.Peak;
        Check(!Has(s,M(3,"d7")) && !Has(s,M(3,"d6")),"peak");
        s=Pair(Plane,"d5");s.tiles[Cell("d6")]=Ground.Grove;
        int foe=s.Add(Tank,1,Cell("d6"));s.Observe();
        Check(!s.View(0).units[foe].Alive && Has(s,M(3,"d7")),"canopy");
        s.Add(Infantry,0,Cell("e6"));s.Observe();
        Check(s.View(0).units[foe].Alive && rules.Legal(s).All(m=>m.id!=3 || m.to!=Cell("d6")),"known grove still protected");
        foreach(bool occupied in new[]{true,false}) {
            s=Pair(Missile,"e4");int site=Cell("g4");
            s.tiles[site]=Ground.Grove;s.durability[site]=4;
            if(occupied) s.Add(Infantry,1,site);
            var clear=M(3,"g4",Order.Demolish);
            Check(Has(s,clear) && s.View(0).board[site]==0,"blind clearing");
            var n=rules.Apply(s,clear);
            Check(n.Tile(site)==Ground.Plain && (!occupied || n.units[4].hp==5 && n.View(0).board[site]==4),"only terrain");
        }
        foreach(var g in new[]{Ground.Hill,Ground.Pit}) {
            s=Pair(Tank,"e4",g);s.Add(Tank,1,Cell("h4"));
            Check(Has(s,M(3,"h4",Order.Stay)) && !Has(s,M(3,"h4",Order.Capture)),"bonus stay");
            Check(Has(s,M(3,"g4"))==(g==Ground.Hill) && s.Radius(s.units[3])==(g==Ground.Hill?4:3),"departure");
            Check(rules.Apply(s,M(3,"h4",Order.Stay)).units[3].pos==Cell("e4"),"stay");
            s=Pair(Tank,"e4");s.tiles[Cell("f4")]=g;
            Check(!Has(s,M(3,"g4")) && Has(s,M(3,"f4")),"entry cost");
            s=Pair(Artillery,"e4",g);s.Add(Infantry,0,Cell("h5"));s.Add(Tank,1,Cell("i4"));
            Check(Has(s,M(3,"i4",Order.Capture)),"spotter");
        }
        s=Pair(Infantry,"e4",Ground.Hill);s.Add(Tank,1,Cell("g4"));
        Check(Has(s,M(3,"g4",Order.Stay)) && !Has(s,M(3,"e2")),"foot range");
        foreach(int wet in new[]{1,2}) {
            s=Pair(Tank,"e4");s.surface[Cell("f4")]=wet;
            Check(Has(s,M(3,"f4")) && !Has(s,M(3,"g4")),"weather cost");
        }
        s=Pair(Tank,"e4");s.Add(Tank,1,Cell("h4"));s.Add(Infantry,1,Cell("e7"));
        s.Observe();var watch=M(3,"e4",Order.Watch);
        Check(Has(s,watch) && s.WatchArea(s.units[3]).Contains(Cell("g4")),"watch zone");
        var a=rules.Apply(s,watch);
        Check(a.Used(3) && a.steps==1 && a.units[3].watching && !s.units[3].watching,"watch charge");
        var b=rules.Apply(a,Move.Pass);
        var c=rules.Apply(b,M(4,"g4"));
        Check(c.reaction==3 && c.reacted==4 && c.units[4].hp==4 && !c.units[3].watching,"response");
        Check(rules.Apply(c,M(5,"e6")).units[5].hp==5,"once");
        var d=rules.Apply(b,M(4,"i4"));Check(rules.Apply(d,Move.Pass).units[3].watching==false,"expiry");
        s=Pair(Tank,"e4");s.Add(Infantry,1,Cell("h4"));s.Observe();
        b=rules.Apply(rules.Apply(s,watch),Move.Pass); c=rules.Apply(b,M(4,"g4"));
        Check(!c.units[4].Alive && c.board[Cell("g4")]==0,"removed");
        bool[] weather=new bool[5];bool mud=false,flood=false,dries=false;
        for(int seed=1;seed<=250;seed++){
            var record=new Record{advanced=true,tactics=true,version=5,seed=seed};
            var game=new Match(record);
            var first=game.S;
            weather[first.weather]=true;
            mud|=first.surface.Contains(1);flood|=first.surface.Contains(2);
            game.Play(M(16,"d5",Order.Watch));game.Play(Move.Pass);
            Check(game.S.surface.SequenceEqual(first.surface),"same round");
            game.Play(M(35,"d8",Order.Watch));game.Play(Move.Pass);
            Check(game.S.surface.SequenceEqual(first.outlook) && first.forecast==game.S.weather,"forecast");
            dries|=first.surface.Contains(2) && !game.S.surface.Contains(2);
            Check(new Match(record).S.Key()==game.S.Key(),"restore");
        }
        Check(weather.All(x=>x) && mud && flood && dries,"all weather");
        var old=new Match(new Record{version=4,advanced=true,tactics=true,seed=42});
        Check(!old.S.monsoon && old.rules.Legal(old.S).All(m=>m.op!=Order.Watch),"v4 unchanged");
        Console.WriteLine("VN-12 positions and 250 weather/replay seeds passed");
    }
}
