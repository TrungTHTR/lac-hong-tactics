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
