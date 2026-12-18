using Game.Core;
using Game.Rules;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Game.AI
{
    public partial class Search
    {
        // Cycle detection deliberately ignores weather, illumination, and the order count.
        public readonly HashSet<ulong> Routes=new HashSet<ulong>();
        static int Objective(State s,int team) {
            int id=s.Commander(1-team);
            if(id!=0) return s.units[id].pos;
            for(int i=0;i<132;i++) if(s.ghosts[i]==1) return i;
            int home=team==0?127:6;
            if(!s.sight[home]) return home;
            int best=home,distance=999;
            for(int p=0;p<132;p++) if(!s.sight[p] && !Stats.Sea(p)) {
                int d=Dist(home,p);
                if(d<distance) { best=p;distance=d; }
            }
            return best;
        }
        static int ValueOf(Unit v) => v.k==Kind.Commander ? 1300 : v.k==Kind.Base ? 105 : 40+values[(int)v.k]/6;
        // Look one activation beyond this turn, on the same projected board as Legal.
        // A ridge is useful only if a legal dry exit actually improves the approach.
        static int RidgePlan(State after,int origin,int hill,int goal) {
            if(after.Tile(hill)!=Ground.Hill) return 0;
            int best=0;
            for(int i=0;i<4;i++) {
                if(!after.Descent(hill,i==0?10:i==1?-10:i==2?12:-12,out int dest)) continue;
                int gain=Dist(origin,goal)-Dist(dest,goal);
                if(gain>0) best=Math.Max(best,64+gain*5);
            }
            return best;
        }
        // A fort is passable. Only invest a charge when it protects the enemy line.
        static bool SiegeTarget(State s,int team,int p,int goal) {
            if(!s.sight[p] || s.Tile(p)!=Ground.Fort || s.builders[p]!=(1-team)+1 ||
               s.durability[p]<=5 || (s.board[p]!=0 && s.units[s.board[p]].side==team)) return false;
            if(State.Distance(p,goal)<=3) return true;
            foreach(var e in s.units)
                if(e.Alive && e.side!=team && e.carrier==0 && State.Distance(e.pos,p)<=1) return true;
            return false;
        }
        static int PrepareOrder(State s,Move m,State after,int goal,int nation) {
            var u=s.units[m.id];
            if(nation==9 && u.k==Kind.Militia && m.op==Order.Move && after.units[m.id].Alive) {
                if(m.skill==1) return Dist(m.to,goal)<Dist(u.pos,goal)?64:-36;
                if(s.Wait(u.side)>1 || after.reactionDamage!=0) return 0;
                int direct=RidgePlan(after,u.pos,m.to,goal);
                if(direct>0) return direct;
                // Approach an empty hill via one intermediate cell. Reject a
                // detour if this unit can already climb the same hill directly.
                for(int y=Math.Max(0,m.to/11-1);y<=Math.Min(11,m.to/11+1);y++)
                for(int x=Math.Max(0,m.to%11-1);x<=Math.Min(10,m.to%11+1);x++) {
                    int p=y*11+x;
                    if(after.board[p]==0 && State.Distance(u.pos,p)==2 &&
                       RidgePlan(after,u.pos,p,goal)>0) return 48;
                }
            }
            if(nation==10 && u.k==Kind.Artillery) {
                if(m.op==Order.Demolish && m.skill==2 && SiegeTarget(s,u.side,m.to,goal)) return 138;
                if(m.op!=Order.Move || s.Wait(u.side)>1 || after.reactionDamage!=0 || !after.units[m.id].Alive) return 0;
                int best=0;
                for(int y=Math.Max(0,m.to/11-3);y<=Math.Min(11,m.to/11+3);y++)
                for(int x=Math.Max(0,m.to%11-3);x<=Math.Min(10,m.to%11+3);x++) {
                    int p=11*y+x;
                    if(!SiegeTarget(s,u.side,p,goal)) continue;
                    int gap=State.Distance(m.to,p);
                    if(gap==0 || gap>=State.Distance(u.pos,p)) continue;
                    if(gap==1) return 76;
                    best=38;
                }
                return best;
            }
            return 0;
        }
        int Advantage(State s, Move m, State after, int goal)
        {
            if(m.op==Order.End) return -38;
            var u=s.units[m.id]; int t=s.board[m.to]; var b=s.units[t];
            if(after.result!=0) return after.result==Result.Draw?0:(int)after.result==u.side+1?50000:-50000;
            int value=0;
            if(m.op==Order.Watch) {
                value=-48;
                foreach(var other in s.units) if(other.Alive && other.side!=u.side && other.carrier==0 &&
                    State.Distance(u.pos,other.pos)<=s.Reach(u)+1) {value=s.steps==2?15:2; break;}
            } else if(m.op>=Order.Sandbags) {
                int near=Dist(s.units[s.Commander(u.side)].pos,m.to);
                if(m.op==Order.Demolish) {
                    var tile=s.Tile(m.to);
                    value=(tile==Ground.Peak || tile==Ground.Reef) && Dist(m.to,goal)<Dist(u.pos,goal) ? 19 :
                        b.Alive && b.side!=u.side && s.Shield(m.to)>0 ? 14 : -60;
                } else if(m.op==Order.Rebuild) value=26;
                else if(m.op==Order.Repair) value=near<4?16:-8;
                else value=(near<=2?13:0)+(m.op==Order.Fortify?4:0)+(s.tiles[m.to]==Ground.Foundation?14:0)-s.Built(u.side)*3;
            } else {
                if(!after.units[m.id].Alive) value-=190;
                if(m.op==Order.Capture || m.op==Order.Stay) {
                    int damage=b.hp-Math.Max(0,after.units[t].hp);
                    value+=damage*ValueOf(b);
                    if(!after.units[t].Alive) value+=135;
                }
                if(m.op==Order.Join) value+=u.k==Kind.Commander && b.k==Kind.Base ? 3 : -14;
                if(after.units[m.id].pos!=u.pos) {
                    int p=m.to;
                    if(s.monsoon) {
                        value-=after.reactionDamage*21;
                        if(State.FieldUnit(u) && (s.Tile(p)==Ground.Hill || s.Tile(p)==Ground.Pit)) value+=6;
                        if(s.Cost(u,p,true)==4) value-=4;
                    }
                    if(u.k==Kind.Commander) value-=35;
                    else value+=14*(Dist(u.pos,goal)-Dist(p,goal));
                    value+=5*(s.Shield(p)-s.Shield(u.pos));
                    if(s.Tile(p)==Ground.Grove && (int)u.k>=2 && (int)u.k<=4) value+=6;
                    if(u.k==Kind.Plane && !s.sight[p]) value-=17;
                    if(!s.sight[p]) value+=s.night?14:8;
                    if(s.ghosts[p]>0) value+=11;
                    foreach(var enemy in s.units) if(enemy.Alive && enemy.side!=u.side && enemy.carrier==0) {
                        if(State.Distance(p,enemy.pos)==1) value+=u.k==Kind.Commander?-90:3;
                    }
                }
            }
            if(s.doctrine) {
                int nation=s.Nation(s.side);
                if(m.skill!=0) {
                    // Save the shared charge unless this actually gains tempo or protects a line.
                    if(m.op==Order.Watch) {
                        int danger=0;
                        foreach(var e in s.units) if(e.Alive && e.side!=u.side && State.Distance(e.pos,u.pos)<=3) danger++;
                        value+=danger>0 ? (nation==1?18:24) : -13;
                    } else if(m.op==Order.Demolish) {
                        bool own=b.Alive && b.side==u.side || s.builders[m.to]==u.side+1;
                        value+=own?-60:after.durability[m.to]==0?24:9;
                        if(!own && value<0 && Dist(m.to,goal)<Dist(u.pos,goal) &&
                           (s.Tile(m.to)==Ground.Wall || s.Tile(m.to)==Ground.Grove)) value=16;
                    } else if(m.op==Order.Repair) value+=s.Tile(m.to)==Ground.Bridge?34:15;
                    else if(m.op==Order.Sandbags) value+=Dist(m.to,goal)<Dist(u.pos,goal)?12:-8;
                    else value+=Dist(m.to,goal)<Dist(u.pos,goal)?6:-12;
                }
                if(nation==9 || nation==10) value+=PrepareOrder(s,m,after,goal,nation);
                if(nation==7 && s.Wait(s.side)<=1) {
                    if(m.op==Order.Join && (u.k==Kind.Infantry && b.k==Kind.Tank || u.k==Kind.Militia && b.k==Kind.Navy))
                        value+=after.LandingPossible(b.pos,b.k==Kind.Navy)?130:34;
                    if(m.op==Order.Move && u.carrier==0 && (u.k==Kind.Tank || u.k==Kind.Navy || u.k==Kind.Infantry || u.k==Kind.Militia)) {
                        bool meeting=false; int approach=0;
                        bool loaded=!s.EmptyHost(u.id);
                        if(loaded && after.LandingPossible(m.to,u.k==Kind.Navy)) {
                            foreach(var rider in s.units) if(rider.Alive && rider.carrier==u.id &&
                                (u.k==Kind.Navy && rider.k==Kind.Militia || u.k==Kind.Tank && rider.k==Kind.Infantry)) value+=59;
                        }
                        foreach(var v in s.units) {
                            if(!v.Alive || v.side!=u.side || v.carrier!=0) continue;
                            bool land=u.k==Kind.Tank && v.k==Kind.Infantry || u.k==Kind.Infantry && v.k==Kind.Tank;
                            bool coast=u.k==Kind.Navy && v.k==Kind.Militia || u.k==Kind.Militia && v.k==Kind.Navy;
                            if(!land && !coast) continue;
                            int host=u.k==Kind.Tank || u.k==Kind.Navy ? u.id : v.id;
                            if(!s.EmptyHost(host)) continue;
                            int pad=host==u.id?m.to:v.pos;
                            bool ready=after.LandingPossible(pad,coast);
                            int d=Math.Abs(m.to%11-v.pos%11)+Math.Abs(m.to/11-v.pos/11);
                            int last=State.Distance(u.pos,v.pos),next=State.Distance(m.to,v.pos);
                            int gain=land ? Math.Abs(u.pos%11-v.pos%11)+Math.Abs(u.pos/11-v.pos/11)-d : last-next;
                            if(gain>0 && next<=3 && (!land || s.Dry(m.to))) approach=Math.Max(approach,(ready?44:8)+gain*10-next*4);
                            if(ready && (land && d==1 || coast && State.Distance(m.to,v.pos)==1)) meeting=true;
                        }
                        if(!loaded && s.turn<14) value+=meeting?74:approach;
                    }
                    if(m.skill>0) value+=Dist(m.to,goal)<=Dist(u.pos,goal)?94:20;
                    // Preserve a loaded passenger for a coordinated landing rather than
                    // dismounting into an ordinary move when the carrier can advance.
                    if(u.carrier!=0 && m.skill==0 && m.op==Order.Move &&
                       (u.k==Kind.Infantry && s.units[u.carrier].k==Kind.Tank ||
                        u.k==Kind.Militia && s.units[u.carrier].k==Kind.Navy)) value-=24;
                }
            }
            if(Routes.Contains(after.PositionKey())) value-=190;
            return value;
        }
        List<(Move move,int score)> Ranked(State s,List<Move> moves,int noise)
        {
            int goal=Objective(s,s.side);
            var rank=new List<(Move move,int score)>(moves.Count);
            foreach(var m in moves) {
                var next=rules.Preview(s,m);
                int v=Advantage(s,m,next,goal);
                // Late searches should break out of patrol loops even with no enemy in sight.
                int explore=s.turn>70 && s.Commander(1-s.side)==0 ? Math.Min(100,s.turn-45) : 0;
                rank.Add((m,v+rng.Next(Math.Max(1,noise+explore))));
            }
            rank.Sort((a,b)=>b.score.CompareTo(a.score));
            return rank;
        }
        // Search only within this side's turn. The simulated board contains no unseen pieces.
        IEnumerable<int> Plan(State view,int level,int milliseconds)
        {
            var watch=Stopwatch.StartNew();
            Routes.Add(view.PositionKey());
            var first=Ranked(view,rules.Legal(view),level==0?36:8);
            if(first.Count==0) yield break;
            Best=first[0].move;
            if(level==0) yield break;
            int width=level==1?4:8, high=int.MinValue;
            for(int i=0;i<Math.Min(width,first.Count);i++){
                var a=first[i];
                var n=rules.Preview(view,a.move);
                int v=a.score;
                if(n.side==view.side && n.result==0) {
                    int extra=int.MinValue;
                    var second=Ranked(n,rules.Legal(n),3);
                    for(int j=0;j<Math.Min(width,second.Count);j++) {
                        yield return 1;
                        if(watch.ElapsedMilliseconds>milliseconds) yield break;
                        var b=second[j];
                        var q=rules.Preview(n,b.move);
                        int tail=0;
                        if(q.side==view.side && q.result==0) {
                            var third=Ranked(q,rules.Legal(q),2);
                            if(third.Count>0) tail=third[0].score;
                        }
                        extra=Math.Max(extra,b.score+tail*8/10);
                    }
                    if(extra!=int.MinValue) v+=extra*8/10;
                }
                if(v>high){ high=v;Best=a.move; }
            }
        }
    }
}
