using System;
using System.Collections.Generic;

namespace Game.Core
{
    public enum Ground { Plain, Hill, Peak, Pit, Bags, Wall, Grove, Reef, Fort, Foundation, Rubble, Bridge, Gap, Scaffold }

    // Generated once per match. No Unity or system RNG in the replay protocol.
    public static class Battlefield
    {
        internal static uint Mix(uint x)
        {
            unchecked {
                x ^= x >> 16; x *= 0x7feb352d; x ^= x >> 15;
                x *= 0x846ca68b; return x ^ (x >> 16);
            }
        }
        public static int Weather(int seed, int round)
        {
            uint roll = Mix((uint)seed ^ (uint)round * 2654435761u) % 10;
            return roll < 5 ? 0 : roll < 7 ? 1 : roll < 9 ? 2 : 3;
        }
        public static int Cover(Ground g) => g==Ground.Fort || g==Ground.Pit || g==Ground.Wall ? 2 :
            g==Ground.Hill || g==Ground.Bags ? 1 : 0;
        static bool Connected(Ground[] tiles, bool sea)
        {
            bool[] seen = new bool[132];
            var q = new Queue<int>();
            int total=0;
            for(int i=0;i<132;i++) {
                if(sea ? !Stats.Water(i) || tiles[i]==Ground.Reef : Stats.Sea(i) || tiles[i]==Ground.Peak) continue;
                if(total++==0) { q.Enqueue(i); seen[i]=true; }
            }
            while(q.Count>0) {
                int p=q.Dequeue(); total--;
                foreach(int d in new[]{-1,1,-11,11}) {
                    int j=p+d;
                    if(j<0 || j>=132 || seen[j] || Math.Abs(j%11-p%11)>1) continue;
                    if(sea ? !Stats.Water(j) || tiles[j]==Ground.Reef : Stats.Sea(j) || tiles[j]==Ground.Peak) continue;
                    seen[j]=true; q.Enqueue(j);
                }
            }
            return total==0;
        }
        public static bool Balanced(Ground[] tiles) => Connected(tiles,true) && Connected(tiles,false);
        public static Ground[] Generate(State s, int seed)
        {
            uint cursor=(uint)seed;
            for(int attempt=0;attempt<64;attempt++) {
                var cells=new Ground[132];
                for(int side=0;side<2;side++) {
                    var available=new List<int>();
                    for(int i=11;i<66;i++) {
                        int x=i%11, y=side==0 ? i/11 : 11-i/11, p=x+y*11;
                        if(s.board[p]!=0 || Stats.Water(p) || (i>=55 && (x==5 || x==7))) continue;
                        available.Add(p);
                    }
                    // Keep both bridges and the exit lanes of the initial formation clear.
                    var peaks=available.FindAll(p=>p%11!=5 && p%11!=7 && p%11!=6 && p%11!=10);
                    cursor=Mix(cursor+1);
                    int peak=peaks[(int)(cursor%(uint)peaks.Count)];
                    cells[peak]=Ground.Peak; available.Remove(peak);
                    foreach(var kind in new[]{Ground.Hill,Ground.Hill,Ground.Pit,Ground.Bags,Ground.Bags,Ground.Wall,Ground.Grove,Ground.Grove}) {
                        cursor=Mix(cursor+1);
                        int pick=(int)(cursor%(uint)available.Count);
                        cells[available[pick]]=kind; available.RemoveAt(pick);
                    }
                    cursor=Mix(cursor+1);
                    int row=2+(int)(cursor%4);
                    cells[(side==0?row:11-row)*11+(int)(cursor>>8&1)]=Ground.Reef;
                }
                if(Balanced(cells) && Array.Exists(new[]{Ground.Hill,Ground.Grove,Ground.Peak},g=>{
                    for(int p=0;p<66;p++) if(cells[p]==g && cells[p%11+(11-p/11)*11]!=g) return true;
                    return false;
                })) return cells;
            }
            throw new ArgumentException("Cannot generate battlefield");
        }
    }

    public partial class State
    {
        public bool modern, advanced;
        public int seed, weather, forecast;
        public Ground[] tiles;
        public Ground Tile(int p) => advanced ? tiles[p] : Ground.Plain;
        public int Shield(int p) => advanced ? Battlefield.Cover(tiles[p]) : Stats.Cover(p);
        public int Flight => weather==3 ? 2 : weather==2 ? 3 : 4;
        public void Climate()
        {
            if (!advanced) return;
            if(monsoon) { Forecast(); return; }
            weather=Battlefield.Weather(seed,(turn-1)/2);
            forecast=Battlefield.Weather(seed,(turn-1)/2+1);
        }
        public bool Concealed(Unit u)
        {
            if(!advanced || !u.Alive || u.carrier!=0 || u.exposed || Tile(u.pos)!=Ground.Grove ||
                (u.k!=Kind.Infantry && u.k!=Kind.Militia && u.k!=Kind.Engineer)) return false;
            foreach(var v in units) if(v.Alive) {
                if(v.carrier==u.id) return false;
                if(v.side!=u.side && (!monsoon || (v.k!=Kind.Plane && v.carrier==0)) && Math.Abs(u.pos%11-v.pos%11)<=1 && Math.Abs(u.pos/11-v.pos/11)<=1) return false;
            }
            return true;
        }
        public State View(int team)
        {
            if(!advanced || team<0) return this;
            if(frontier) return Project(team);
            if(result!=Result.Playing) return this;
            State copy=Copy();
            foreach(var u in units) if(u.side!=team && Concealed(u)) {
                copy.board[u.pos]=0;
                copy.units[u.id]=default;
            }
            return copy;
        }
    }
}
