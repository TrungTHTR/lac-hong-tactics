using System;
using System.Linq;
using Game.Core;
using Game.Rules;
using static Game.Core.Kind;
using static Game.Core.Stats;

static class SortieTests
{
    static void Verify(bool ok,string label)
    {
        if(!ok) throw new Exception("VN-13 sortie: "+label);
    }
    static State Field(bool tactical)
    {
        var s=new State {modern=true, tactical=tactical};
        s.Add(Commander,0,Cell("g1"));
        s.Add(Commander,1,Cell("i12"));
        s.Add(Plane,0,Cell("e3"));
        s.Add(Tank,1,Cell("e7"));
        return s;
    }
    public static void Run()
    {
        var strike=new Move(3,Cell("e7"),Order.Stay);
        foreach(bool tactical in new[]{false,true})
        {
            var r=new BoardRules(tactical,false,false,true);
            var s=Field(tactical);
            s.Add(Infantry,0,Cell("e4"));
            var n=r.Apply(s,strike);
            Verify(n.units[3].Alive && n.units[3].pos==Cell("e3") && n.board[Cell("e3")]==3 &&
                n.board[strike.to]!=3 && n.units[5].Alive,"return and overflight");
            Verify(tactical ? n.units[4].hp==s.units[4].hp-s.units[3].Power && n.Used(3) && n.steps==1 :
                !n.units[4].Alive && n.side==1,"one impact and one action");
            Verify(r.Preview(s,strike).Key()==n.Key(),"preview");
            foreach(var defense in new[]{Guard,Missile})
            {
                s=Field(tactical);
                s.Add(defense,1,Cell(defense==Guard?"f5":"g5"));
                var intercept=r.Legal(s).Single(m=>m.id==3 && m.to==strike.to);
                Verify(intercept.op==Order.Intercept && BoardRules.FallCell(s,strike)==Cell("e5"),
                    "first dangerous cell");
                var crash=r.Apply(s,intercept);
                Verify(!crash.units[3].Alive && crash.units[4].hp==s.units[4].hp &&
                    crash.Key()==r.Preview(s,strike).Key(),"no bomb on interception");
            }
        }
        var fog=Field(true);
        fog.advanced=fog.monsoon=true;
        fog.tiles=new Ground[132];
        fog.seed=42;
        fog.Climate(); fog.weather=0;
        int hidden=fog.Add(Missile,1,Cell("e8"));
        fog.InitFrontier();
        var rules=new BoardRules(true,false,false,true,42,true,true);
        Verify(!fog.View(0).units[hidden].Alive && rules.Legal(fog).Exists(m=>m.Same(strike)) &&
            rules.Preview(fog.View(0),strike).units[3].Alive,"no hidden warning leak");
        var result=rules.Apply(fog,strike);
        Verify(!result.units[3].Alive && result.units[4].hp==fog.units[4].hp &&
            BoardRules.FallCell(fog,strike)==Cell("e6"),"authoritative hidden defense");
        Console.WriteLine("VN-13 sortie OK");
    }
}
