using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Rules;
using Game.AI;
using Game.Persistence;
using static Game.Core.Kind;
using static Game.Core.Stats;

static class DoctrineTests
{
    static readonly int[] nations={0,1,2,4,7};
    static Record New(int red,int blue,int seed,int v=6)=>new Record{version=v,tactics=true,advanced=true,red=red,blue=blue,seed=seed};
    public static void Series(int seeds)
    {
        var pairs=new List<(int red,int blue,int seed,int version)>();
        for(int map=1;map<=seeds;map++) {
            if(Environment.GetEnvironmentVariable("VN15_EXAMPLES")=="1" && !new[]{1,21,22,40,61}.Contains(map)) continue;
            pairs.Add((0,0,map,5));
            foreach(int red in nations)foreach(int blue in nations) if(red!=blue)pairs.Add((red,blue,map,6));
        }
        Console.WriteLine("version,seed,red,blue,result,orders,redMain,redBackup,blueMain,blueBackup,redOpportunity,blueOpportunity");
        Parallel.ForEach(pairs,new ParallelOptions{MaxDegreeOfParallelism=5},pair=>{
            var g=new Match(New(pair.red,pair.blue,pair.seed,pair.version));
            var counts=new int[6];
            var routes=new[]{new HashSet<ulong>(),new HashSet<ulong>()};
            while(g.S.result==0 && g.data.moves.Count<1200) {
                var s=g.S;int side=s.side;
                var ai=new Search(g.rules,83+pair.seed*131+g.data.moves.Count*17);
                for(int t=0;t<2;t++)routes[t].Add(s.View(t).PositionKey());
                ai.Routes.UnionWith(routes[side]);
                if(g.rules.Legal(s).Any(m=>m.skill>0))counts[4+side]=1;
                foreach(var _ in ai.Think(s,int.TryParse(Environment.GetEnvironmentVariable("VN15_LEVEL"),out var level)?level:0,100000)){}
                var m=ai.Best;
                if(m.skill>0)counts[side*2+m.skill-1]++;
                if(m.skill!=0 && Environment.GetEnvironmentVariable("VN15_EXAMPLES")=="1"){
                    var file=$"QA/tmp/{s.Nation(side)}-{m.skill}.json";
                    lock(nations) {
                        var json=System.Text.Json.JsonSerializer.Serialize(new {g.data,order=m,side},new System.Text.Json.JsonSerializerOptions{IncludeFields=true});
                        if(!System.IO.File.Exists(file)||System.IO.File.ReadAllText(file).Length>json.Length) System.IO.File.WriteAllText(file,json);
                    }
                }
                g.Play(m);
            }
            Console.WriteLine($"{pair.version},{pair.seed},{pair.red},{pair.blue},{(int)g.S.result},{g.data.moves.Count},"+string.Join(",",counts));
        });
    }
    static void Require(bool ok,string label){if(!ok)throw new Exception("VN15 "+label);}
    static State Board(int n){
        var s=new State{advanced=true,modern=true,monsoon=true,tactical=true,seed=17,tiles=new Ground[132]};
        s.Add(Commander,0,Cell("k1"));s.Add(Commander,1,Cell("k12"));
        s.InitFrontier();s.EnableDoctrine(n,n);
        s.surface=new int[132];return s;
    }
    public static void Positions(){
        var rules=new BoardRules(true);
        State s=null;
        int Add(Kind k,string cell,int team=0)=>s.Add(k,team,Cell(cell));
        void Tile(string cell,Ground kind,int hp){
            int p=Cell(cell);s.tiles[p]=kind;s.durability[p]=hp;
        }
        State Play(int id,string dest,int skill,Order op=Order.Move){
            s.Observe();
            var m=new Move(id,Cell(dest),op){skill=skill};
            var next=rules.Apply(s,m);
            Require(next.Key()==rules.Preview(s,m).Key(),"preview");
            return next;
        }
        s=Board(0);
        int worker=Add(Engineer,"e5");Tile("f6",Ground.Bridge,2);
        var a=Play(worker,"f6",1,Order.Repair);
        Require(a.durability[Cell("f7")]==6 && a.redWait==5 && s.durability[Cell("f6")]==2,"bridge copy");
        Tile("f6",Ground.Bridge,10);
        a=Play(worker,"f6",1,Order.Repair);
        Require(a.Limit(Cell("f7"))==12 && a.durability[Cell("f7")]==12 && !a.CanReinforce(Cell("f6")),"one shared bridge upgrade");
        foreach(var kind in new[]{Ground.Bags,Ground.Fort,Ground.Wall}) {
            int cap=State.Strength(kind);
            Tile("e4",kind,cap);
            a=Play(worker,"e4",1,Order.Repair);
            Require(a.Limit(Cell("e4"))==cap+2 && !a.CanReinforce(Cell("e4")) && s.Limit(Cell("e4"))==cap,"reinforced site");
        }
        int foot=Add(Infantry,"g3");s=Play(foot,"g3",2,Order.Watch);
        Require(s.units[foot].stance && !rules.Legal(s).Any(m=>m.skill>0),"shared charge");
        var defend=Add(Tank,"g4",1);
        s=rules.Apply(s,Move.Pass);s=Play(defend,"g3",0,Order.Capture);
        Require(s.units[foot].hp==1 && !s.units[foot].stance,"dig in");
        s=Board(0);int gun=Add(Artillery,"f4");int onBridge=Add(Infantry,"f6",1);
        s=Play(gun,"f6",0,Order.Stay);
        Require(s.units[onBridge].hp==1 && s.spent==2,"bridge passive");
        s=Board(1);int jet=Add(Plane,"d3");s.weather=2;
        Require(Play(jet,"h3",1).units[jet].pos==Cell("h3"),"rain");
        s.weather=0;s.turn=5;s.Observe();Require(s.Radius(s.units[jet])==4,"clear night");
        foot=Add(Infantry,"f3");a=Play(foot,"f3",2,Order.Watch);
        Require(a.Radius(a.units[foot])==3,"scout");
        s=Board(2);int tank=Add(Tank,"e3");Tile("f3",Ground.Hill,8);
        Require(Play(tank,"g3",1).units[tank].pos==Cell("g3"),"hill");
        gun=Add(Artillery,"d4");s.surface[Cell("e4")]=1;
        Require(Play(gun,"g4",2).units[gun].pos==Cell("g4"),"tow");
        int enemy=Add(Tank,"e4",1);s.surface[Cell("e4")]=0;
        Require(Play(tank,"e4",0,Order.Capture).units[enemy].hp==5,"armor");
        s=Board(4);worker=Add(Engineer,"d3");
        a=Play(worker,"e3",1,Order.Sandbags);
        Require(a.Limit(Cell("e3"))==6 && a.durability[Cell("e3")]==6,"bags");
        a.durability[Cell("e3")]=5; a.used=0;s=a;
        Require(Play(worker,"e3",0,Order.Repair).durability[Cell("e3")]==6,"repair cap");
        s=Board(4);worker=Add(Engineer,"d3");
        Require(Play(worker,"e3",0,Order.Fortify).durability[Cell("e3")]==5,"foundation");
        int guard=Add(Guard,"h2");Require(Play(guard,"h2",2,Order.Watch).units[guard].stance,"hold");
        foreach(bool naval in new[]{true,false}){
            s=Board(7);int host=Add(naval?Navy:Tank,naval?"c4":"d4");
            int rider=Add(naval?Militia:Infantry,"d3");
            s.board[Cell("d3")]=0;s.units[rider].carrier=host;s.units[rider].pos=s.units[host].pos;
            if(naval) {
                Require(Play(rider,"e2",1).units[rider].pos==Cell("e2"),"diagonal landing");
                Add(Infantry,"d3");s.Observe();
                Require(!rules.Legal(s).Any(m=>m.skill==1 && m.to==Cell("e2")),"blocked diagonal");
            }
            a=Play(rider,naval?"e4":"f4",naval?1:2);
            Require(a.Used(host)&&a.Used(rider)&&a.units[rider].carrier==0 && a.steps==1,"disembark");
            Add(Infantry,naval?"d4":"e4");s.Observe();
            Require(!rules.Legal(s).Any(m=>m.skill>0 && m.to==Cell(naval?"e4":"f4")),"blocked disembark");
        }
        s=Board(7);int militia=Add(Militia,"d4");s.Observe();
        Require(s.Visible(0,Cell("g4"))&&!s.Visible(0,Cell("g3")),"coastal axis");
        var g=new Match(New(1,4,32));
        var order=g.rules.Legal(g.S).First(m=>m.skill==2);
        g.Play(order);
        for(int i=0;i<10;i++){
            if(g.S.steps==0)g.Play(g.rules.Legal(g.S).First(m=>m.op==Order.Watch && m.skill==0));
            g.Play(Move.Pass);
            Require(g.S.redWait==5-(i+1)/2,"round clock");
        }
        Require(new Match(g.data).S.Key()==g.S.Key(),"replay");
        var old=new Match(New(1,4,32,5));
        Require(!old.rules.Legal(old.S).Any(m=>m.skill>0),"legacy");
        try{old.Play(order);throw new Exception("forged order");}catch(ArgumentException){}
        try{new Match(New(0,3,1));throw new Exception("unsupported");}catch(ArgumentException){}
        Console.WriteLine("VN-15A doctrine positions passed");
    }
}
