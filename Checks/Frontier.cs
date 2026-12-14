using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Game.Core;
using Game.AI;
using Game.Persistence;
using Game.Rules;
using static Game.Core.Kind;
using static Game.Core.Stats;

static class FrontierTests
{
    static void Assert(bool test,string message){if(!test)throw new Exception(message);}
    static readonly BoardRules rules=new BoardRules(true,false,false,true,133,true);
    static State Setup() {
        var s=new State { modern=true,advanced=true,tactical=true,seed=133,tiles=new Ground[132] };
        s.Add(Commander,0,Cell("g1"));s.Add(Commander,1,Cell("g12"));s.InitFrontier();
        return s;
    }
    public static void Positions(){
        var s=Setup();
        int e=s.Add(Engineer,0,Cell("g5")), p=Cell("g6"),foe=s.Add(Infantry,1,Cell("g8"));
        s.Observe();
        Assert(s.View(0).units[foe].id==0 && s.View(0).Commander(1)==0,"hidden");
        var before=s;
        void Act(Order op) {
            s.side=0;s.used=0;s.steps=0;s.Observe();
            s=rules.Apply(s,new Move(e,p,op));
        }
        Act(Order.Fortify);
        Assert(s.tiles[p]==Ground.Foundation && s.Built(0)==1 && s.Used(e) && before.tiles[p]==Ground.Plain,"stage");
        Act(Order.Fortify);
        Assert(s.Shield(p)==2 && s.durability[p]==8 && s.Built(0)==1,"built");
        Act(Order.Demolish);Act(Order.Repair);Assert(s.durability[p]==7,"repair");
        for(int n=0;n<3;n++) Act(Order.Demolish);
        Assert(s.Tile(p)==Ground.Rubble && s.Built(0)==0,"rubble");
        Act(Order.Sandbags);Assert(s.Shield(p)==1 && s.durability[p]==4,"bags");
        foreach(string name in new[]{"f4","g4","h4"}){p=Cell(name); Act(Order.Sandbags);}
        s.used=0;
        Assert(!rules.Legal(s).Any(m=>m.op==Order.Sandbags),"limit");
        p=Cell("f6");
        for(int n=0;n<4;n++) Act(Order.Demolish);
        Assert(s.Tile(p)==Ground.Gap && s.Tile(p+11)==Ground.Gap,"collapse");
        Act(Order.Rebuild);Assert(s.Tile(p)==Ground.Scaffold,"scaffold");
        Act(Order.Rebuild);Assert(s.Tile(p)==Ground.Bridge && s.durability[p+11]==10,"bridge");
        s=Setup();e=s.Add(Engineer,0,Cell("d3"));p=Cell("e3");s.Observe();Act(Order.Sandbags);
        Assert(s.View(1).Tile(p)==Ground.Plain && s.View(0).Tile(p)==Ground.Bags,"secret construction");
        s=Setup();e=s.Add(Engineer,0,Cell("d3"));p=Cell("e3");
        foreach(Ground g in new[]{Ground.Hill,Ground.Grove,Ground.Peak,Ground.Reef,Ground.Pit,Ground.Wall}) {
            s.tiles[p]=g;s.durability[p]=State.Strength(g);
            for(int k=0;k<State.Strength(g);k+=3)Act(Order.Demolish);
            Assert(s.tiles[p]!=(Ground)g,"terrain "+g);
        }
        s=Setup();e=s.Add(Infantry,0,Cell("e5"));foe=s.Add(Tank,1,Cell("h5"));s.Observe();
        Assert(s.View(0).units[foe].Alive,"day");
        s.turn=5;s.Observe();Assert(s.night && !s.View(0).units[foe].Alive && s.View(0).ghosts[Cell("h5")]>0,"night memory");
        s.turn=7;s.Observe();Assert(s.View(0).ghosts[Cell("h5")]==0,"expiry");
        s.turn=9;s.Observe();Assert(!s.night && s.View(0).units[foe].Alive,"daybreak");
        s=Setup();e=s.Add(Plane,0,Cell("e2"));foe=s.Add(Guard,1,Cell("e7"));s.Observe();
        var m=new Move(e,Cell("e6"),Order.Move);
        Assert(rules.Legal(s).Exists(x=>x.Same(m)) && rules.Preview(s.View(0),m).units[e].Alive,"hidden danger");
        Assert(!rules.Apply(s,m).units[e].Alive,"actual loss");
        Console.WriteLine("Frontier positions passed");
    }
    public static void Series(int count,int version=4){
        int[] results=new int[4];
        long total=0,revisits=0,quiet=0,slowest=0;
        object gate=new object();
        Parallel.For(0,count,new ParallelOptions{MaxDegreeOfParallelism=4},n=>{
            var record=new Record{advanced=true,version=version,tactics=true,seed=n+1};
            var game=new Match(record);
            Search[] ais={new Search(game.rules,23*n+1),new Search(game.rules,23*n+2)};
            var seen=new HashSet<ulong>();
            int repeat=0,idle=0,stale=0;
            long peak=0;
            for(int j=0;j<1200 && game.S.result==0;j++){
                var s=game.S;
                if(!seen.Add(s.PositionKey())) repeat++;
                var ai=ais[s.side];
                var moves=game.rules.Legal(s);
                var watch=Stopwatch.StartNew();
                Move action;
                if(Environment.GetEnvironmentVariable(version==5?"VN12_DEEP":"VN11_DEEP")=="1" || j<60 && j%4==n%4) {
                    foreach(var _ in ai.Think(s,Environment.GetEnvironmentVariable(version==5?"VN12_DEEP":"VN11_DEEP")=="1"?2:1,Environment.GetEnvironmentVariable(version==5?"VN12_DEEP":"VN11_DEEP")=="1"?2550:150)){}
                    action=ai.Best;
                } else action=ai.Quick(s,moves,j<45?24:1);
                peak=Math.Max(peak,watch.ElapsedMilliseconds);
                int hp=s.units.Sum(u=>u.hp);
                game.Play(action);
                if(game.S.units.Sum(u=>u.hp)<hp) idle=0;
                else if(++idle>=18) stale++;
                foreach(var u in game.S.units) if(u.Alive)
                    Assert(game.S.board[u.pos]==(u.carrier==0?u.id:u.carrier),"occupancy");
            }
            if(game.S.result==0) Console.WriteLine("Unfinished seed "+record.seed+" "+string.Join(" ",game.S.units.Where(u=>u.Alive).Select(u=>u.side+"-"+u.k+"@"+Label(u.pos))));
            var restored=new Match(record);
            Assert(restored.S.Key()==game.S.Key() && restored.S.result==game.S.result,"replay");
            lock(gate){
                results[(int)game.S.result]++;total+=record.moves.Count;revisits+=repeat;quiet+=stale;
                slowest=Math.Max(slowest,peak);
                if(results.Sum()%25==0) Console.WriteLine($"games {results.Sum()}, unfinished/red/blue/draw {string.Join(",",results)}, orders {total}, repeated layouts {revisits}, orders after 18 without HP loss {quiet}, max ms {slowest}");
            }
        });
        Assert(results[0]==0 && results[3]<=count*.15,"finish and draw target");
    }
}
