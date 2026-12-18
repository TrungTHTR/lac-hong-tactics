using System;
using System.Collections.Generic;
using Game.Core;
using static Game.Core.Kind;

namespace Game.Core
{
    public partial class State
    {
        public bool doctrine;
        public int redNation,blueNation,redWait,blueWait,spent;
        public bool[] reinforced;
        public int Nation(int team)=>team==0?redNation:blueNation;
        public int Wait(int team)=>team==0?redWait:blueWait;
        public static bool Pilot(int n)=>n==0 || n==1 || n==2 || n==4 || n==7;
        public void EnableDoctrine(int red,int blue)
        {
            if(!monsoon || !frontier || !Pilot(red) || !Pilot(blue)) throw new ArgumentException("Unsupported doctrine");
            doctrine=true; redNation=red; blueNation=blue;
            reinforced=new bool[132];
            Observe();
        }
        public bool Spend(int team)
        {
            if((spent & (1<<team))!=0) return false;
            spent|=1<<team; return true;
        }
        public int Limit(int p)=>Strength(Tile(p))+(doctrine && reinforced[p]?2:0);
        public bool CanReinforce(int p) {
            Ground g=Tile(p);
            return (g==Ground.Bags || g==Ground.Fort || g==Ground.Wall || g==Ground.Bridge)
                && !reinforced[p] && durability[p]==Strength(g);
        }
        // Both the planner and the order generator evaluate the observed landing corridor.
        public bool LandingLane(int from,bool naval,int dir,out int dest) {
            int step=dir==0?1:dir==1?-1:dir==2?11:dir==3?-11:dir==4?12:dir==5?-12:dir==6?10:-10;
            int mid=from+step;
            dest=mid+step;
            return (naval?Stats.Mixed(from):Dry(from) && dir<4) && dest>=0 && dest<132 &&
                Math.Abs(dest%11-from%11)<=2 && (dest/11<6)==(from/11<6) &&
                Dry(mid) && Dry(dest) && board[mid]==0 && board[dest]==0;
        }
        public bool LandingPossible(int p,bool naval) {
            for(int dir=0;dir<(naval?8:4);dir++) if(LandingLane(p,naval,dir,out _))return true;
            return false;
        }
        public bool Dry(int p)=>Tile(p)==Ground.Plain && !Stats.Water(p) && surface[p]==0;
        public bool EmptyHost(int id)
        {
            foreach(var u in units) if(u.Alive && u.carrier==id) return false;
            return true;
        }
        public bool Absorb(Unit target,Unit source,Order op)
        {
            int team=target.side,n=Nation(team),p=target.pos;
            if(Shield(p)>0 || target.carrier!=0) return false;
            if(target.stance && (n==0 || n==4)) {units[target.id].stance=false;return true;}
            if(n==0 && (target.k==Infantry || target.k==Militia) && Tile(p)==Ground.Bridge && op==Order.Stay)
                return Spend(team);
            return n==2 && target.k==Tank && target.hp==target.Max && Dry(p) && op==Order.Capture &&
                Distance(source.pos,p)==1 && Spend(team);
        }
        public int Radius(Unit u)
        {
            int r=OrdinaryRadius(u);
            if(!doctrine || u.carrier!=0 || !u.Alive) return r;
            int n=Nation(u.side);
            if(n==1 && u.k==Plane && night && weather==0 && Tile(u.pos)!=Ground.Grove && EmptyHost(u.id)) return 4;
            if(n==1 && u.k==Infantry && u.stance) return Math.Min(4,r+1);
            if(n==7 && u.k==Militia && !night && Dry(u.pos) && r<3) {
                for(int i=0;i<132;i++) if(Stats.Mixed(i) && Distance(i,u.pos)==1) return 3;
            }
            return r;
        }
        public bool ObservedBy(Unit u,int p)=>!doctrine || u.k!=Militia || Nation(u.side)!=7 ||
            p%11==u.pos%11 || p/11==u.pos/11 || Distance(u.pos,p)<=OrdinaryRadius(u);
    }
}
namespace Game.Rules
{
    public sealed partial class BoardRules
    {
        static void DoctrineOrders(State s,List<Move> moves)
        {
            int n=s.Nation(s.side);
            for(int i=moves.Count-1;i>=0;i--) {
                var m=moves[i];var u=s.units[m.id];
                if(n==0 && m.op==Order.Repair && s.Limit(m.to)-s.durability[m.to]>=3 ||
                   n==4 && m.op==Order.Sandbags) m.skill=1;
                else if(m.op==Order.Watch && (n==0 && u.k==Infantry && s.Dry(u.pos) ||
                     n==4 && u.k==Guard && s.Dry(u.pos) ||
                     n==1 && u.k==Infantry && s.Radius(u)<4)) m.skill=2;
                else continue;
                moves.Add(m);
            }
            if(n==0) {
                foreach(var u in s.units) if(u.Alive && u.side==s.side && u.k==Engineer && u.carrier==0 && !s.Used(u.id))
                    for(int p=0;p<132;p++) if(State.Distance(u.pos,p)==1 && s.Visible(u.side,p) && s.CanReinforce(p))
                        moves.Add(new Move(u.id,p,Order.Repair){skill=1});
            }
            if(n==0 || n==4) return;
            foreach(var u in s.units) {
                if(!u.Alive || u.side!=s.side || s.Used(u.id)) continue;
                if(n==7) {
                    if(u.carrier==0 || s.Used(u.carrier)) continue;
                    var host=s.units[u.carrier];
                    bool landing=u.k==Militia && host.k==Navy && Stats.Mixed(u.pos);
                    if(!landing && !(u.k==Infantry && host.k==Tank && s.Dry(u.pos))) continue;
                    for(int dir=0;dir<(landing?8:4);dir++){
                        if(!s.LandingLane(u.pos,landing,dir,out int p)) continue;
                        moves.Add(new Move(u.id,p,Order.Move){skill=landing?1:2});
                    }
                    continue;
                }
                if(u.carrier!=0 || !(n==1 && u.k==Plane && s.weather==2 ||
                    n==2 && (u.k==Tank || u.k==Artillery)) || !s.EmptyHost(u.id)) continue;
                // Use the same terrain, air defence and route checks as a normal order.
                int skill=u.k==Artillery?2:1;
                var extended=new List<Move>();
                Generate(s,u,extended,-1,skill);
                foreach(var m in extended) {
                    if(m.op!=Order.Move && !(m.op==Order.Intercept && s.board[m.to]==0 && State.Distance(u.pos,m.to)==4)) continue;
                    if(!moves.Exists(v=>v.Same(m))) moves.Add(new Move(m.id,m.to,m.op){skill=skill});
                }
            }
        }
    }
}
