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
        public void EnableDoctrine(int red,int blue,bool expanded=false)
        {
            if(!monsoon || !frontier || red<0 || red>10 || blue<0 || blue>10 || (!expanded && (!Pilot(red) || !Pilot(blue)))) throw new ArgumentException("Unsupported doctrine");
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
            if(n==3 && u.k==Navy && night && Stats.Sea(u.pos) && EmptyHost(u.id)) return 4;
            if(n==3 && u.k==Guard && u.stance) return Math.Min(4,r+1);
            if(n==5 && u.k==Artillery && !night && Tile(u.pos)==Ground.Hill) return 4;
            if(n==8 && u.k==Guard && night && u.watching && Tile(u.pos)==Ground.Plain) return 3;
            if(n==8 && u.k==Artillery && u.stance) return Math.Min(3,r+1);
            if(n==9 && u.k==Militia && night && Tile(u.pos)==Ground.Hill) return 3;
            if(n==10 && u.k==Missile && !night && u.watching && Tile(u.pos)==Ground.Plain) return 3;
            return r;
        }
        public bool ObservedBy(Unit u,int p) {
            if(!doctrine || Distance(u.pos,p)<=OrdinaryRadius(u)) return true;
            int dx=Math.Abs(p%11-u.pos%11),dy=Math.Abs(p/11-u.pos/11);
            switch(Nation(u.side)) {
                case 3: return u.k!=Navy || dx==0 && Stats.Sea(p);
                case 5: case 7: case 10: return dx==0 || dy==0;
                case 9: return dx==dy;
                default:return true;
            }
        }
        public bool Descent(int from,int step,out int p) {
            int mid=from+step;p=mid+step;
            return p>=0 && p<132 && Math.Abs(from%11-p%11)==2 && (from/11<6)==(p/11<6) &&
                Dry(mid) && Dry(p) && board[mid]==0 && board[p]==0 &&
                ClearCorner(from,mid) && ClearCorner(mid,p);
        }
        bool ClearCorner(int a,int b) {
            return Tile(a/11*11+b%11)!=Ground.Peak && Tile(b/11*11+a%11)!=Ground.Peak;
        }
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
                var g=s.Tile(m.to);
                if(n==5 && m.op==Order.Demolish && u.k==Artillery && s.durability[m.to]>=6) m.skill=1;
                else if(n==5 && m.op==Order.Demolish && u.k==Engineer && s.durability[m.to]>3 &&
                        (g==Ground.Bags || g==Ground.Grove || g==Ground.Foundation)) m.skill=2;
                else if(n==10 && m.op==Order.Demolish && u.k==Artillery && g==Ground.Fort && s.durability[m.to]>5) m.skill=2;
                else if(m.op==Order.Stay && u.k==Missile && u.carrier==0) {
                    var enemy=s.units[s.board[m.to]];
                    if(!enemy.Alive || !s.Visible(s.side,m.to)) continue;
                    if(n==8 && (enemy.k==Artillery || enemy.k==Missile) && s.Shield(m.to)>0 ||
                       n==10 && enemy.k==Base) m.skill=1;
                    else continue;
                }
                else if(n==0 && m.op==Order.Repair && s.Limit(m.to)-s.durability[m.to]>=3 ||
                   n==4 && m.op==Order.Sandbags) m.skill=1;
                else if(m.op==Order.Watch && (n==0 && u.k==Infantry && s.Dry(u.pos) ||
                     n==4 && u.k==Guard && s.Dry(u.pos) ||
                     n==1 && u.k==Infantry && s.Radius(u)<4 ||
                     n==3 && u.k==Guard && s.Radius(u)<4 ||
                     n==8 && u.k==Artillery && s.Radius(u)<3)) m.skill=2;
                else continue;
                moves.Add(m);
            }
            if(n==0) {
                foreach(var u in s.units) if(u.Alive && u.side==s.side && u.k==Engineer && u.carrier==0 && !s.Used(u.id))
                    for(int p=0;p<132;p++) if(State.Distance(u.pos,p)==1 && s.Visible(u.side,p) && s.CanReinforce(p))
                        moves.Add(new Move(u.id,p,Order.Repair){skill=1});
            }
            if(n==0 || n==4 || n==5 || n==8 || n==10) return;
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
                if(u.carrier!=0) continue;
                if(n==3 && u.k==Navy && Stats.Sea(u.pos) && s.EmptyHost(u.id)) {
                    // There are only two sea files. A five-cell open-sea ray must be vertical.
                    for(int dir=-11;dir<=11;dir+=22)
                        for(int i=1;i<=5;i++){
                            int p=u.pos+dir*i;
                            if(p<0 || p>=132 || !Stats.Sea(p) || s.Tile(p)==Ground.Reef || s.board[p]!=0) break;
                            if(i==5)moves.Add(new Move(u.id,p,Order.Move){skill=1});
                        }
                    continue;
                }
                if(n==6 && u.k==Engineer && s.EmptyHost(u.id)) {
                    for(int i=0;i<4;i++) if(s.LandingLane(u.pos,false,i,out int p))
                        moves.Add(new Move(u.id,p,Order.Move){skill=2});
                    continue;
                }
                if(n==9 && u.k==Militia && s.Tile(u.pos)==Ground.Hill) {
                    for(int i=0;i<4;i++) if(s.Descent(u.pos,i==0?10:i==1?-10:i==2?12:-12,out int p))
                        moves.Add(new Move(u.id,p,Order.Move){skill=1});
                    continue;
                }
                if(!(n==6 && u.k==Infantry || n==9 && u.k==Tank && s.Tile(u.pos)==Ground.Pit ||
                    n==1 && u.k==Plane && s.weather==2 ||
                    n==2 && (u.k==Tank || u.k==Artillery)) || !s.EmptyHost(u.id)) continue;
                // Use the same terrain, air defence and route checks as a normal order.
                int skill=u.k==Artillery || n==9?2:1;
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
