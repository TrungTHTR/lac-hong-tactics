using System;
using System.Collections.Generic;
namespace Game.Core
{
    public enum Kind
    {
        Commander, Base, Infantry, Militia, Engineer, Tank, Artillery, Guard, Missile, Plane, Navy
    }
    public enum Order
    {
        Move, Capture, Stay, Join, End, Intercept, Sandbags, Fortify, Repair, Demolish, Rebuild, Watch
    }
    public enum Result
    {
        Playing, Red, Blue, Draw
    }
    [Serializable]
    public struct Unit
    {
        public Kind k; public int id, side, pos, hp, carrier;
        public bool hero, checking, exposed, watching, stance; public int capacity;
        public bool Alive => hp > 0;
        public int Max => capacity>0 ? capacity : Stats.Health[(int)k];
        public int Power => Stats.Damage[(int)k];
    }
    public static class Stats
    {
        public static readonly int[] Health = { 8, 10, 5, 4, 5, 9, 6, 6, 6, 6, 10 }, Damage = { 3, 0, 3, 3, 3, 5, 5, 4, 4, 4, 5 };
        public static int Cell(string name) => name[0] - 'a' + (int.Parse(name.Substring(1)) - 1) * 11;
        public static string Label(int p) => ((char)('a' + p % 11)).ToString() + (p / 11 + 1);
        public static bool Sea(int p) => p % 11 < 2;
        public static bool Mixed(int p) => p % 11 == 2 || (p % 11 <= 4 && p % 11 >= 3 && (p / 11 == 5 || p / 11 == 6));
        public static bool Water(int p) => Sea(p) || Mixed(p);
        public static int Cover(int p)
        {
            int x = p % 11, y = Math.Min(p / 11, 11 - p / 11);
            return (y == 4 && (x == 4 || x == 8)) ? 2 : (y == 5 && x == 6 || y == 3 && x == 3) ? 1 : 0;
        }
    }
    [Serializable]
    public struct Move
    {
        public int id, to, skill; public Order op;
        public Move(int i, int t, Order o)
        {
            skill = 0;
            id = i;
            to = t;
            op = o;
        }
        public bool Same(Move m) => id == m.id && to == m.to && op == m.op && skill == m.skill;
        public static Move Pass => new Move(0, -1, Order.End);
    }
    [Serializable]
    public partial class State
    {
        public Unit[] units = new Unit[39]; public int[] board = new int[132];
        public int side, steps, turn = 1; public bool oldCaptures, riverStay, tactical, check, minimal, legacy; public Result result; public long used;
        public State Copy()
        {
            var s = (State)MemberwiseClone();
            s.units = (Unit[])units.Clone();
            s.board = (int[])board.Clone();
            return s;
        }
        public bool Used(int i) => (used & (1L << i)) != 0;
        public int Add(Kind k, int team, int p, int hp = 0)
        {
            for (int i = 1; i < 39; i++)
            if (units[i].id == 0)
            {
                int max = modern && tactical && k==Kind.Base ? 12 : Stats.Health[(int)k];
                units[i] = new Unit { capacity=max, id = i, k = k, side = team, pos = p, hp = hp == 0 ? max : hp };
                board[p] = i;
                return i;
            }
            throw new InvalidOperationException();
        }
        public int Commander(int team)
        {
            foreach (var u in units)
            if (u.Alive && u.k == Kind.Commander && u.side == team)
                return u.id;
            return 0;
        }
        public ulong Key()
        {
            ulong h = (ulong)(1 + side + steps * 2 + (tactical ? 8 : minimal ? 16 : 0));
            unchecked
            {
                foreach (var u in units)
                if (u.Alive)
                    h = (h ^ (ulong)(u.pos + 256 * (u.hp + 16 * (u.carrier + 40 * u.id)))) * 1099511628211UL;
                if(advanced) {
                    foreach(var u in units) if(u.Alive && u.exposed) h=(h^(uint)u.id)*1099511628211UL;
                    h ^= (uint)seed + ((ulong)(weather+4*forecast)<<41);
                }
                if(frontier) h ^= PositionKey() ^ ((ulong)phase<<56) ^ (uint)contact;
                if(monsoon) {
                    foreach(var u in units) if(u.Alive && u.watching) h=(h^(uint)(100+u.id))*1099511628211UL;
                    foreach(int wet in surface) h=(h^(uint)wet)*1099511628211UL;
                }
                if(doctrine) {
                    h=(h^(uint)(redNation+16*blueNation+256*redWait+2048*blueWait+16384*spent))*1099511628211UL;
                    foreach(var u in units) if(u.Alive && u.stance) h=(h^(uint)(200+u.id))*1099511628211UL;
                    for(int p=0;p<132;p++) if(reinforced[p]) h=(h^(uint)(300+p))*1099511628211UL;
                }
                return h ^ (ulong)used;
            }
        }
    }
}
