using System;
using System.Collections.Generic;
using Game.Rules;

namespace Game.Core
{
    // Version 5. Surface moisture is public weather, independent of hidden construction.
    public partial class State
    {
        public bool monsoon;
        public int[] surface, outlook;
        public int reaction, reacted, reactionDamage;
        static int Sky(int seed,int round)
        {
            int weather=Battlefield.Weather(seed,round);
            return weather==0 && Battlefield.Mix((uint)seed+17u*(uint)round)%5==0 ? 4 : weather;
        }
        static int[] Soil(int seed,int now,int last)
        {
            var map=new int[132];
            if(now!=2 && now!=3 && last!=2 && last!=3) return map;
            for(int p=0;p<132;p++) {
                int x=p%11, row=Math.Min(p/11,11-p/11);
                if(row<2 || Stats.Water(p) || Span(p)) continue;
                uint roll=Battlefield.Mix((uint)(seed ^ (row*11+x)*797))%100;
                if(now==3 && row>=4 && roll<38) map[p]=2;
                else if(roll<(now==3?60:now==2?32:16)) map[p]=1;
            }
            return map;
        }
        public void Forecast()
        {
            int round=(turn-1)/2;
            weather=Sky(seed,round);
            forecast=Sky(seed,round+1);
            surface=Soil(seed,weather,round==0?0:Sky(seed,round-1));
            outlook=Soil(seed,forecast,weather);
        }
        public static bool FieldUnit(Unit a) => a.k>=Kind.Infantry && a.k<=Kind.Missile;
        public int Reach(Unit a)
        {
            if(a.k==Kind.Plane) return Flight;
            if(a.k==Kind.Commander) return 1;
            int r=BoardRules.Ranges[(int)a.k];
            return monsoon && FieldUnit(a) && (Tile(a.pos)==Ground.Hill || Tile(a.pos)==Ground.Pit)?r+1:r;
        }
        public int Cost(Unit a,int p,bool leaving)
        {
            if(!monsoon || a.k==Kind.Plane || a.k==Kind.Navy) return 0;
            switch(Tile(p)) {
                case Ground.Hill: return leaving?0:1;
                case Ground.Pit: return 2;
                case Ground.Plain: case Ground.Rubble: return surface[p]>0?4:0;
                default: return 0;
            }
        }
        public static int Penalty(int flags) => (flags&1)+((flags>>1)&1)+((flags>>2)&1);
        public bool InArc(Unit a,int p)
        {
            int dx=Math.Abs(p%11-a.pos%11),dy=Math.Abs(p/11-a.pos/11);
            bool diagonal=dx!=0 && dy!=0;
            if(Math.Max(dx,dy)>Reach(a) || p==a.pos) return false;
            return !diagonal || dx==dy && (a.k==Kind.Artillery || a.k==Kind.Militia || (a.k==Kind.Missile && dx==1));
        }
        public bool Watches(Unit a,int p)
        {
            if(!FieldUnit(a) || !InArc(a,p) || Distance(a.pos,p)>Radius(a)) return false;
            if(a.k==Kind.Artillery || a.k==Kind.Missile) return true;
            int step=Math.Sign(p%11-a.pos%11)+11*Math.Sign(p/11-a.pos/11);
            for(int q=a.pos+step;q!=p;q+=step) {
                Ground g=Tile(q);
                if(board[q]!=0 || Stats.Sea(q) || g==Ground.Peak || g==Ground.Grove || g==Ground.Gap || g==Ground.Scaffold)
                    return false;
            }
            return Tile(p)!=Ground.Peak && (!Stats.Sea(p) || a.k==Kind.Tank || a.k==Kind.Guard);
        }
        public int[] WatchArea(Unit a)
        {
            var cells=new List<int>();
            if(monsoon && a.Alive && a.carrier==0)
                for(int p=0;p<132;p++) if(Watches(a,p)) cells.Add(p);
            return cells.ToArray();
        }
    }
}
