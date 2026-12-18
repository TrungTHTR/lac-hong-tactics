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
    static readonly int[] nations=Enumerable.Range(0,11).ToArray();
    static Record New(int red,int blue,int seed,int v=7)=>new Record{captureRevision=Record.CurrentCaptures,version=v,tactics=true,advanced=true,red=red,blue=blue,seed=seed};
    public static void Series(int seeds)
    {
        int level=int.TryParse(Environment.GetEnvironmentVariable("VN15_LEVEL"),out var lv)?lv:0;
        string examples=Environment.GetEnvironmentVariable("VN15_EXAMPLES");
        var pairs=new List<(int red,int blue,int seed,int version,int rng)>();
        int start=int.TryParse(Environment.GetEnvironmentVariable("VN15_FIRST_SEED"),out var first)?first:1;
        string[] selected=Environment.GetEnvironmentVariable("VN15_PAIRS")?.Split(',');
        for(int map=start;map<start+seeds;map++) {
            foreach(int red in nations)foreach(int blue in nations) {
                if(selected!=null && !selected.Contains($"{Math.Min(red,blue)}-{Math.Max(red,blue)}")) continue;
                if(Environment.GetEnvironmentVariable("VN15_INDIA")=="1" && red!=9 && blue!=9) continue;
                int rng=83+map*131+50021*(Math.Min(red,blue)*11+Math.Max(red,blue));
                pairs.Add((red,blue,map,7,rng));
                if(red==blue) pairs.Add((red,blue,map,7,rng+15827));
                else pairs.Add((red,blue,map,5,rng));
            }
        }
        if(Environment.GetEnvironmentVariable("VN15_ACTIVE")=="1") pairs.RemoveAll(x=>x.version!=7);
        string recheck=Environment.GetEnvironmentVariable("VN15_RECHECK");
        if(recheck!=null) pairs.RemoveAll(x=>$"{x.version},{x.seed},{x.red},{x.blue},{x.rng}"!=recheck);
        Console.WriteLine("version,seed,red,blue,result,orders,redMain,redBackup,blueMain,blueBackup,redOpportunity,blueOpportunity,rng");
        Parallel.ForEach(pairs,new ParallelOptions{MaxDegreeOfParallelism=7},pair=>{
            var g=new Match(New(pair.red,pair.blue,pair.seed,pair.version));
            var counts=new int[6];
            var routes=new[]{new HashSet<ulong>(),new HashSet<ulong>()};
            while(g.S.result==0 && g.data.moves.Count<4000) {
                var s=g.S;int side=s.side;
                var ai=new Search(g.rules,pair.rng+g.data.moves.Count*17);
                for(int t=0;t<2;t++)routes[t].Add(s.View(t).PositionKey());
                ai.Routes.UnionWith(routes[side]);
                if(s.doctrine && counts[4+side]==0 && g.rules.Legal(s).Any(m=>m.skill>0))counts[4+side]=1;
                foreach(var _ in ai.Think(s,level,100000)){}
                var m=ai.Best;
                if(m.skill>0)counts[side*2+m.skill-1]++;
                if(m.skill!=0 && examples=="1"){
                    var name=Environment.GetEnvironmentVariable("VN15_INDIA")=="1"?"india":"captures2";
                    var file=$"QA/tmp/{name}-{s.Nation(side)}-{m.skill}.json";
                    lock(nations) {
                        var json=System.Text.Json.JsonSerializer.Serialize(new {g.data,order=m,side},new System.Text.Json.JsonSerializerOptions{IncludeFields=true});
                        if(!System.IO.File.Exists(file)||System.IO.File.ReadAllText(file).Length>json.Length) System.IO.File.WriteAllText(file,json);
                    }
                }
                g.Play(m);
            }
            if(recheck!=null) {
                Require(new Match(g.data).S.Key()==g.S.Key(),"recheck replay");
                System.IO.File.WriteAllText("QA/tmp/long-match.json",System.Text.Json.JsonSerializer.Serialize(g.data,new System.Text.Json.JsonSerializerOptions{IncludeFields=true}));
            }
            Console.WriteLine($"{pair.version},{pair.seed},{pair.red},{pair.blue},{(int)g.S.result},{g.data.moves.Count},"+string.Join(",",counts)+","+pair.rng);
        });
    }
    static void Require(bool ok,string label){if(!ok)throw new Exception("VN15 "+label);}
    static State Board(int n){
        var s=new State{advanced=true,modern=true,monsoon=true,tactical=true,seed=17,tiles=new Ground[132]};
        s.Add(Commander,0,Cell("k1"));s.Add(Commander,1,Cell("k12"));
        s.InitFrontier();s.EnableDoctrine(n,n,true);
        s.surface=new int[132];return s;
    }
    // A deliberate siege from the standard opening. The defending engineer builds
    // an enemy fort across the river during the two-turn artillery approach.
    public static void SiegeExample(){
        for(int seed=1;seed<200;seed++) {
            var g=new Match(New(10,4,seed));
            void At(string from,string to,Order op) {
                g.Play(new Move(g.S.board[Cell(from)],Cell(to),op));
            }
            try {
                At("e4","e5",Order.Move);At("d3","f5",Order.Move);g.Play(Move.Pass);
                At("d8","e8",Order.Fortify);g.Play(Move.Pass);
                At("f5","f8",Order.Move);g.Play(Move.Pass);
                At("d8","e8",Order.Fortify);g.Play(Move.Pass);
            } catch(ArgumentException){continue;}
            var order=new Move(g.S.board[Cell("f8")],Cell("e8"),Order.Demolish){skill=2};
            if(!g.rules.Legal(g.S).Any(m=>m.Same(order))) continue;
            var json=System.Text.Json.JsonSerializer.Serialize(new {g.data,order,side=0},new System.Text.Json.JsonSerializerOptions{IncludeFields=true});
            Require(g.rules.Apply(g.S,order).durability[Cell("e8")]==2,"enemy fort example");
            System.IO.File.WriteAllText("QA/tmp/siege.json",json);
            return;
        }
        throw new Exception("Siege example not found");
    }
    public static void RidgeExample(){
        for(int seed=1;seed<=500;seed++) {
            var start=new Match(New(9,4,seed));
            foreach(var move in start.rules.Legal(start.S).Where(m=>m.op==Order.Move &&
                    start.S.units[m.id].k==Militia && start.S.Tile(m.to)==Ground.Hill)) {
                var g=new Match(New(9,4,seed));
                g.Play(move);g.Play(Move.Pass);
                g.Play(g.rules.Legal(g.S).First(m=>m.op==Order.Watch && m.skill==0));
                g.Play(Move.Pass);
                var order=g.rules.Legal(g.S).FirstOrDefault(m=>m.skill==1);
                if(order.id==0) continue;
                var json=System.Text.Json.JsonSerializer.Serialize(new {g.data,order,side=0},new System.Text.Json.JsonSerializerOptions{IncludeFields=true});
                Require(g.rules.Apply(g.S,order).board[order.to]==order.id,"ridge example");
                System.IO.File.WriteAllText("QA/tmp/ridge.json",json);
                return;
            }
        }
        throw new Exception("Ridge example not found");
    }
    // One reproducible board per nation. Both orders compete for a charge.
    // A change in terrain, cover or the opposing line then denies the main order.
    static void Choices(int nation) {
        var s=Board(nation);
        var rules=new BoardRules(true);
        int Add(Kind k,string cell,int side=0)=>s.Add(k,side,Cell(cell));
        void GroundAt(string cell,Ground g) {
            int p=Cell(cell);s.tiles[p]=g;s.durability[p]=State.Strength(g);
        }
        Action deny;
        switch(nation) {
            case 0:
                Add(Engineer,"f5");Add(Infantry,"e3");deny=()=>s.reinforced[Cell("f6")]=true;break;
            case 1:
                Add(Plane,"e3");Add(Infantry,"h3");s.weather=2;deny=()=>s.weather=0;break;
            case 2:
                Add(Tank,"e3");GroundAt("f3",Ground.Hill);Add(Artillery,"d4");s.surface[Cell("e4")]=1;
                deny=()=>Add(Infantry,"f3",1);break;
            case 3:
                Add(Navy,"a2");Add(Guard,"g4");deny=()=>GroundAt("a5",Ground.Reef);break;
            case 4:
                Add(Engineer,"f3");Add(Guard,"g5");
                deny=()=>{foreach(var c in new[]{"e2","f2","g2","e3","g3","e4","f4","g4"}) GroundAt(c,Ground.Hill);};break;
            case 5:
                Add(Artillery,"e3");GroundAt("f3",Ground.Wall);Add(Engineer,"h3");GroundAt("h4",Ground.Grove);
                deny=()=>s.durability[Cell("f3")]=5;break;
            case 6:
                Add(Infantry,"d4");s.surface[Cell("d4")]=1;Add(Engineer,"i3");
                deny=()=>s.surface[Cell("d4")]=0;break;
            case 7:
                int ship=Add(Navy,"c4"),passenger=Add(Militia,"c4");
                s.units[passenger].carrier=ship;s.board[Cell("c4")]=ship;
                int tank=Add(Tank,"g4"),foot=Add(Infantry,"g4");
                s.units[foot].carrier=tank;s.board[Cell("g4")]=tank;
                deny=()=>{foreach(var c in new[]{"d3","d4","d5"}) GroundAt(c,Ground.Hill);};break;
            case 8:
                Add(Missile,"e3");Add(Artillery,"e4",1);GroundAt("e4",Ground.Pit);Add(Artillery,"i3");
                deny=()=>GroundAt("e4",Ground.Plain);break;
            case 9:
                Add(Militia,"g5");GroundAt("g5",Ground.Hill);Add(Tank,"h3");GroundAt("h3",Ground.Pit);
                deny=()=>GroundAt("g5",Ground.Plain);break;
            default:
                Add(Missile,"e3");Add(Base,"e4",1);Add(Artillery,"i3");GroundAt("i4",Ground.Fort);
                deny=()=>{s.board[Cell("e4")]=0;s.units[4].hp=0;};break;
        }
        s.Observe();
        foreach(int k in new[]{1,2}) {
            var orders=rules.Legal(s);
            Require(orders.Any(m=>m.skill==k),"missing choice "+nation+"/"+k);
            var m=orders.First(m=>m.skill==k);
            var a=rules.Apply(s,m);
            Require(a.Key()==rules.Preview(s,m).Key() && a.steps==1 && a.redWait==5 &&
                !rules.Legal(a).Any(o=>o.skill>0),"shared cooldown "+nation+"/"+k);
        }
        deny();s.Observe();
        Require(!rules.Legal(s).Any(m=>m.skill==1) && rules.Legal(s).Any(m=>m.skill==2),"counter "+nation);
    }
    public static void ReplayExamples(){
        // Match the actual practice library, including examples where Blue moves.
        var json=System.IO.File.ReadAllText("Web/pilot-examples.js");
        var opt=new System.Text.Json.JsonSerializerOptions{IncludeFields=true};
        using var doc=System.Text.Json.JsonDocument.Parse(json.Substring(json.IndexOf('{'),json.LastIndexOf('}')-json.IndexOf('{')+1));
        foreach(int nation in nations) foreach(int k in new[]{1,2}) {
            var fixture=doc.RootElement.GetProperty($"{nation}-{k}");
            var data=System.Text.Json.JsonSerializer.Deserialize<Record>(fixture.GetProperty("data").GetRawText(),opt);
            var m=System.Text.Json.JsonSerializer.Deserialize<Move>(fixture.GetProperty("order").GetRawText(),opt);
            var g=new Match(data);
            int side=g.S.side;
            Require(data.version==7 && data.captureRevision==Record.CurrentCaptures && !g.S.oldCaptures && m.skill==k && g.S.Nation(side)==nation,"example identity");
            var forecast=g.rules.Preview(g.S,m);
            g.Play(m);
            Require(g.S.Wait(side)>0 && forecast.Key()==g.S.Key(),"example activation");
            Require(new Match(data).S.Key()==g.S.Key(),"practice restore");
        }
        Console.WriteLine("All 22 practice actions and replays passed");
    }
    static void Preparation() {
        var rules=new BoardRules(true);
        Move Pick(State s) {
            s.Observe();
            var ai=new Search(rules,51);
            foreach(var _ in ai.Think(s,0,100000)){}
            return ai.Best;
        }
        var hill=Board(9);
        int scout=hill.Add(Militia,0,Cell("f3"));
        hill.tiles[Cell("g4")]=Ground.Hill;
        var climb=Pick(hill);
        Require(climb.id==scout && climb.to==Cell("g4") && climb.op==Order.Move,"secure useful hill");
        var siege=Board(10);
        int gun=siege.Add(Artillery,0,Cell("g9"));
        int p=Cell("i10");
        siege.tiles[p]=Ground.Fort;siege.durability[p]=8;siege.builders[p]=2;
        var approach=Pick(siege);
        Require(approach.id==gun && approach.op==Order.Move && State.Distance(approach.to,p)==1,"stage artillery");
        var fire=Board(10);
        fire.Add(Artillery,0,Cell("h9"));
        fire.tiles[p]=Ground.Fort;fire.durability[p]=8;fire.builders[p]=2;
        var breach=Pick(fire);
        Require(breach.skill==2 && breach.to==p && breach.op==Order.Demolish,"breach enemy fort");
        fire.builders[p]=1;
        Require(Pick(fire).skill==0,"protect own fort");
        fire.builders[p]=2;fire.redWait=2;
        Require(Pick(fire).skill==0,"respect cooldown");
        Console.WriteLine("AI ridge, artillery approach, siege, ownership and cooldown passed");
    }
    public static void Positions(){
        Preparation();
        foreach(var n in nations) Choices(n);
        Console.WriteLine("33 doctrine branch and counter scenarios passed");
        if(Environment.GetEnvironmentVariable("VN15_EXAMPLES")=="1") { SiegeExample(); RidgeExample(); }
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
        s=Board(0);int gun=Add(Missile,"f4");int onBridge=Add(Infantry,"f6",1);
        s=Play(gun,"f6",0,Order.Stay);
        Require(s.units[onBridge].hp==2 && s.spent==2,"bridge passive");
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
        s=Board(3);int ship=Add(Navy,"a2");
        s.turn=5;s.Observe();
        Require(s.Visible(0,Cell("a6")) && !s.Visible(0,Cell("b6")),"sea column");
        Require(Play(ship,"a7",1).units[ship].pos==Cell("a7"),"long cruise");
        Tile("a5",Ground.Reef,8);s.Observe();
        Require(!rules.Legal(s).Any(m=>m.skill==1),"reef");
        guard=Add(Guard,"h3");
        a=Play(guard,"h3",2,Order.Watch);Require(a.Radius(a.units[guard])==3,"coast");
        s=Board(5);gun=Add(Artillery,"e5");Tile("e5",Ground.Hill,8);s.Observe();
        Require(s.Visible(0,Cell("e9"))&&!s.Visible(0,Cell("d9")),"survey");
        Tile("f5",Ground.Wall,6);enemy=Add(Infantry,"f5",1);
        a=Play(gun,"f5",1,Order.Demolish);
        Require(a.Tile(Cell("f5"))==Ground.Rubble && a.units[enemy].hp==5,"breach");
        worker=Add(Engineer,"h3");Tile("h4",Ground.Grove,4);
        Require(Play(worker,"h4",2,Order.Demolish).Tile(Cell("h4"))==Ground.Plain,"clear");
        s=Board(6);foot=Add(Infantry,"d4");s.surface[Cell("d4")]=1;
        int w=Add(Infantry,"e6",1);s.units[w].watching=true;
        a=Play(foot,"d6",1);
        Require(a.units[foot].hp==3 && a.reactionDamage==2 && a.spent==1,"landing defense");
        worker=Add(Engineer,"i3");Require(Play(worker,"i5",2).units[worker].pos==Cell("i5"),"pioneer");
        s=Board(8);guard=Add(Guard,"e4");s.turn=5;
        a=Play(guard,"e4",0,Order.Watch);Require(a.Radius(a.units[guard])==3,"night guard");
        gun=Add(Artillery,"h3");a=Play(gun,"h3",2,Order.Watch);
        Require(a.Radius(a.units[gun])==2,"battery");
        int rocket=Add(Missile,"f4");enemy=Add(Artillery,"f5",1);Tile("f5",Ground.Pit,5);
        a=Play(rocket,"f5",1,Order.Stay);
        Require(a.units[enemy].hp==3 && a.units[rocket].pos==Cell("f4"),"counterbattery");
        s=Board(9);militia=Add(Militia,"g5");s.turn=5;Tile("g5",Ground.Hill,8);s.Observe();
        Require(s.Visible(0,Cell("d2"))&&!s.Visible(0,Cell("g2")),"diagonal sight");
        Require(Play(militia,"e3",1).units[militia].pos==Cell("e3"),"descent");
        Tile("f5",Ground.Peak,12);s.Observe();
        Require(!rules.Legal(s).Any(m=>m.skill==1 && m.to==Cell("e3")),"corner");
        tank=Add(Tank,"h3");Tile("h3",Ground.Pit,5);
        Require(Play(tank,"h5",2).units[tank].pos==Cell("h5"),"leave trench");
        Tile("h4",Ground.Hill,8);s.Observe();
        Require(!rules.Legal(s).Any(m=>m.skill==2 && m.to==Cell("h5")),"hill after trench");
        Tile("h4",Ground.Pit,5);s.Observe();
        Require(!rules.Legal(s).Any(m=>m.skill==2 && m.to==Cell("h5")),"second trench");
        s=Board(10);rocket=Add(Missile,"e4");
        a=Play(rocket,"e4",0,Order.Watch);
        Require(a.Visible(0,Cell("e7"))&&!a.Visible(0,Cell("d7")),"identify");
        enemy=Add(Base,"e5",1);s.units[enemy].hp=5;
        int leader=s.Commander(1);s.board[s.units[leader].pos]=0;
        s.units[leader].carrier=enemy;s.units[leader].pos=Cell("e5");
        a=Play(rocket,"e5",1,Order.Stay);
        Require(!a.units[enemy].Alive && a.units[leader].hp==8 && a.board[Cell("e5")]==leader,"garrison survives");
        gun=Add(Artillery,"h3");Tile("h4",Ground.Fort,8);
        Require(Play(gun,"h4",2,Order.Demolish).durability[Cell("h4")]==2,"fort");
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
        try{new Match(New(0,3,1,6));throw new Exception("unsupported");}catch(ArgumentException){}
        Console.WriteLine("VN-15B doctrine positions passed");
    }
}
