using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Game.Core;
using Game.Rules;
using Game.AI;
using Game.Persistence;

// Restrict the search policy only in this experiment. All actions must still
// pass the same authoritative Match.Play validation as a normal player order.
sealed class DoctrineAudit : IRuleSet
{
    readonly BoardRules rules;
    readonly int cap;
    DoctrineAudit(BoardRules r,int layer) {rules=r;cap=Math.Max(0,layer-1);}
    public List<Move> Legal(State s) {
        var m=rules.Legal(s);
        if(cap<2) m.RemoveAll(v=>v.skill>cap);
        return m;
    }
    public State Preview(State s,Move m)=>rules.Preview(s,m);
    public State Apply(State s,Move m)=>rules.Apply(s,m);
    public Result Outcome(State s)=>rules.Outcome(s);
    public State Start()=>rules.Start();
    public static void Run(int maps) {
        Console.WriteLine("seed,layer,nation,opponent,side,result,orders,cycles,emptyCycles,firstOpportunity,firstBackup,main,backup,missedMain,rainRounds,hillOrders,seaOrders");
        Parallel.For(0,11*maps*8,new ParallelOptions{MaxDegreeOfParallelism=4},i=>{
            int side=i%2,layer=i/2%4,n=i/8%11,seed=i/88+1,other=(n+1+(seed-1)%10)%11;
            var g=new Match(new Record{captureRevision=Record.CurrentCaptures,version=layer==0?5:7,tactics=true,advanced=true,
                red=side==0?n:other,blue=side==0?other:n,seed=seed});
            var rules=new DoctrineAudit(g.rules,layer);
            var routes=new[]{new HashSet<ulong>(),new HashSet<ulong>()};
            var cycles=new HashSet<int>();var available=new HashSet<int>();var missed=new HashSet<int>();var rain=new HashSet<int>();
            int first=0,backup=0,mainUses=0,reserveUses=0,hills=0,sea=0;
            while(g.S.result==0 && g.data.moves.Count<1200) {
                var s=g.S;int round=(s.turn+1)/2,cycle=(round-1)/5;
                var ai=new Search(rules,83+seed*131+50021*(Math.Min(n,other)*11+Math.Max(n,other))+g.data.moves.Count*17);
                for(int t=0;t<2;t++)routes[t].Add(s.View(t).PositionKey());
                ai.Routes.UnionWith(routes[s.side]);
                if(s.side==side) {
                    cycles.Add(cycle);
                    if(s.weather==2) rain.Add(round);
                    if(s.doctrine && s.Wait(side)>0 && layer>=2) {
                        var copy=s.Copy();
                        if(side==0) copy.redWait=0; else copy.blueWait=0;
                        if(rules.Legal(copy).Any(m=>m.skill==1)) missed.Add(round);
                    }
                    if(rules.Legal(s).Any(m=>m.skill!=0)) {
                        available.Add(cycle);if(first==0)first=round;
                    }
                }
                foreach(var _ in ai.Think(s,0,100000)){}
                var order=ai.Best;
                if(s.side==side) {
                    if(order.skill==1)mainUses++;
                    if(order.skill==2){reserveUses++;if(backup==0)backup=round;}
                    if(order.id!=0 && s.Tile(s.units[order.id].pos)==Ground.Hill)hills++;
                    if(order.id!=0 && Stats.Sea(s.units[order.id].pos))sea++;
                }
                g.Play(order);
            }
            if(g.S.result==0)throw new Exception("unfinished");
            Console.WriteLine(string.Join(",",seed,layer,n,other,side,(int)g.S.result,g.data.moves.Count,cycles.Count,cycles.Count-available.Count,first,backup,mainUses,reserveUses,missed.Count,rain.Count,hills,sea));
        });
    }
}
