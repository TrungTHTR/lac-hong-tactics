using System;
using System.Collections.Generic;

namespace Game.Core
{
    // Each frame owns a new observation for each side. Only the projected arrays cross the wire.
    sealed class Observation
    {
        public bool[] sight=new bool[132], upgraded;
        public Ground[] ground;
        public int[] hp, owners;
        public int[] remembered=new int[39], expiry=new int[39];
        public Observation(State s, Observation old, int team)
        {
            if(s.doctrine) upgraded=(bool[])(old?.upgraded ?? new bool[132]).Clone();
            ground=(Ground[])(old?.ground ?? s.tiles).Clone();
            hp=(int[])(old?.hp ?? s.durability).Clone();
            owners=(int[])(old?.owners ?? s.builders).Clone();
            foreach(var u in s.units) if(u.Alive && u.side==team && u.carrier==0) {
                int r=s.Radius(u);
                for(int y=Math.Max(0,u.pos/11-r);y<=Math.Min(11,u.pos/11+r);y++)
                for(int x=Math.Max(0,u.pos%11-r);x<=Math.Min(10,u.pos%11+r);x++)
                    if((!s.monsoon || u.k!=Kind.Plane || s.Tile(11*y+x)!=Ground.Grove) && s.ObservedBy(u,11*y+x))
                        sight[11*y+x]=true;
            }
            if(s.contact>0 && s.side==team) sight[s.contact-1]=true;
            for(int p=60;p<=62;p+=2) if(sight[p] || sight[p+11]) {
                // The two ends are one visible structure, not two independent bridges.
                ground[p]=ground[p+11]=s.tiles[p]; hp[p]=hp[p+11]=s.durability[p];
            }
            for(int p=0;p<132;p++) if(sight[p]) {
                if(s.doctrine) upgraded[p]=s.reinforced[p];
                ground[p]=s.tiles[p]; hp[p]=s.durability[p]; owners[p]=s.builders[p];
            }
            foreach(var u in s.units) if(u.id>0 && u.side!=team && u.carrier==0) {
                if(u.Alive && sight[u.pos] && !s.Concealed(u)) {
                    remembered[u.id]=u.pos+1; expiry[u.id]=int.MaxValue;
                } else if(old!=null && old.expiry[u.id]>s.turn && old.remembered[u.id]!=0 &&
                    !sight[old.remembered[u.id]-1]) {
                    remembered[u.id]=old.remembered[u.id]; expiry[u.id]=old.expiry[u.id]==int.MaxValue?s.turn+2:old.expiry[u.id];
                }
            }
        }
    }

    public partial class State
    {
        public bool frontier, night;
        public int perspective, contact, phase;
        public int[] durability, builders, ghosts;
        public bool[] sight;
        [NonSerialized] Observation[] intel;
        static readonly int[] vision={3,3,3,2,2,3,2,3,2,4,4};
        int OrdinaryRadius(Unit u) => Math.Max(1,vision[(int)u.k]+(monsoon && FieldUnit(u) && Tile(u.pos)==Ground.Hill ? 1 : 0)-(night?1:0));
        public static int Strength(Ground g)
        {
            switch(g) {
                case Ground.Hill: case Ground.Reef: case Ground.Fort: return 8;
                case Ground.Peak:return 12;
                case Ground.Pit:return 5;
                case Ground.Wall:return 6;
                case Ground.Bridge:return 10;
                case Ground.Rubble: case Ground.Plain: case Ground.Gap:return 0;
                default:return 4;
            }
        }
        public static bool Span(int p) => (p%11==5 || p%11==7) && (p/11==5 || p/11==6);
        public void InitFrontier()
        {
            frontier=true;
            if(monsoon && surface==null) Forecast();
            durability=new int[132]; builders=new int[132];
            for(int p=0;p<132;p++){
                if(Span(p)) tiles[p]=Ground.Bridge;
                durability[p]=Strength(tiles[p]);
            }
            Observe();
        }
        public void Observe()
        {
            if(!frontier || perspective!=0) return;
            phase=((turn-1)/2)%4;
            night=phase>=2;
            intel=new[]{new Observation(this,intel?[0],0),new Observation(this,intel?[1],1)};
        }
        public bool Visible(int team,int p) => !frontier || (perspective!=0 ? sight[p] : intel[team].sight[p]);
        public bool HiddenFrom(int team,Unit u) => u.side!=team && (!Visible(team,u.pos) || Concealed(u));
        State Project(int team)
        {
            if(perspective!=0) return this;
            var s=Copy(); var obs=intel[team];
            s.intel=null; s.perspective=team+1;
            s.reinforced=obs.upgraded; s.tiles=obs.ground; s.builders=obs.owners; s.durability=obs.hp; s.sight=obs.sight;
            s.ghosts=new int[132];
            if(team!=side) {s.used=0; s.contact=0;}
            foreach(var u in units) if(u.id>0 && u.side!=team) {
                if(u.Alive && !HiddenFrom(team,u)) continue;
                if(s.board[u.pos]==u.id) s.board[u.pos]=0;
                s.units[u.id]=default;
                int p=obs.remembered[u.id]-1;
                if(p>=0) s.ghosts[p]=(int)u.k+1;
            }
            if(s.monsoon && s.reaction!=0) {
                if(!s.units[s.reaction].Alive) s.reaction=0;
                if(s.units[s.reacted].id==0) {s.reacted=s.reaction=s.reactionDamage=0;}
            }
            return s;
        }
        public static int Distance(int p,int q) => Math.Max(Math.Abs(p/11-q/11),Math.Abs(p%11-q%11));
        public int Built(int team)
        {
            int count=0;
            for(int p=0;p<132;p++) if(builders[p]==team+1 && !Span(p)) count++;
            return count;
        }
        public void Works(Unit u,List<Move> list)
        {
            if(u.carrier!=0 || u.k==Kind.Commander || u.k==Kind.Base) return;
            bool engineer=u.k==Kind.Engineer;
            if(monsoon && u.k==Kind.Missile) {
                for(int p=0;p<132;p++)
                    if(Tile(p)==Ground.Grove && Distance(u.pos,p)>1 && InArc(u,p))
                        list.Add(new Move(u.id,p,Order.Demolish));
            }
            int built=engineer?Built(u.side):0;
            for(int p=0;p<132;p++) {
                if(Distance(u.pos,p)!=1 || !Visible(u.side,p)) continue;
                var g=tiles[p];
                if(durability[p]>0 && g!=Ground.Plain && !(monsoon && u.k==Kind.Plane && g==Ground.Grove)) list.Add(new Move(u.id,p,Order.Demolish));
                if(!engineer) continue;
                if((g==Ground.Plain || g==Ground.Rubble) && !Stats.Water(p) && board[p]==0 && built<4) {
                    list.Add(new Move(u.id,p,Order.Sandbags));
                    list.Add(new Move(u.id,p,Order.Fortify));
                }
                if(g==Ground.Foundation && builders[p]==u.side+1 && board[p]==0)
                    list.Add(new Move(u.id,p,Order.Fortify));
                if(g==Ground.Gap || g==Ground.Scaffold)
                    list.Add(new Move(u.id,p,Order.Rebuild));
                if((g==Ground.Bags || g==Ground.Fort || g==Ground.Bridge || g==Ground.Wall) && durability[p]<Limit(p))
                    list.Add(new Move(u.id,p,Order.Repair));
            }
        }
        public void Change(Move m)
        {
            tiles=(Ground[])tiles.Clone();
            durability=(int[])durability.Clone(); builders=(int[])builders.Clone();
            int p=m.to;
            Ground g=tiles[p];
            var u=units[m.id];
            int hp=durability[p],owner=builders[p];
            if(doctrine) reinforced=(bool[])reinforced.Clone();
            if(m.op==Order.Demolish) {
                int breach=m.skill==1?2:m.skill==2?1:0;
                hp=Math.Max(0,hp-u.Power-breach);
                if(hp==0) {
                    if(doctrine) reinforced[p]=false;
                    owner=0;
                    g=Span(p)?Ground.Gap:g==Ground.Peak?Ground.Hill:
                        g==Ground.Fort || g==Ground.Wall?Ground.Rubble:Ground.Plain;
                    hp=Strength(g);
                }
             } else if(m.op==Order.Repair) {
                if(m.skill==1 && CanReinforce(p)) reinforced[p]=true;
                hp=Math.Min(Limit(p),hp+(m.skill==1?4:2));
            }
            else {
                owner=u.side+1;
                if(m.op==Order.Rebuild) {
                    g=g==Ground.Gap?Ground.Scaffold:Ground.Bridge;
                    owner=0;
                } else g=m.op==Order.Sandbags?Ground.Bags:g==Ground.Foundation?Ground.Fort:Ground.Foundation;
                hp=Strength(g);
                if(doctrine && g==Ground.Foundation && Nation(side)==4 && Spend(side)) hp++;
                if(m.skill==1 && g==Ground.Bags) {reinforced[p]=true;hp=6;}
            }
            tiles[p]=g; durability[p]=hp; builders[p]=owner;
            if(Span(p)) {
                int other=p/11==5?p+11:p-11;
                if(doctrine) reinforced[other]=reinforced[p];
                tiles[other]=g; durability[other]=hp; builders[other]=owner;
            }
        }
        public ulong PositionKey()
        {
            ulong hash=(uint)(side+1);
            unchecked {
                foreach(var u in units) if(u.Alive)
                    hash=(hash^(uint)(u.pos+256*(u.hp+16*(u.carrier+40*u.id))))*1099511628211UL;
                for(int p=0;p<132;p++) if(tiles[p]!=Ground.Plain)
                    hash=(hash^(uint)(p+132*((int)tiles[p]+32*(durability[p]+16*builders[p]))))*1099511628211UL;
            }
            return hash;
        }
    }
}
