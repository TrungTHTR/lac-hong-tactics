using System;
using System.Collections.Generic;
using Game.Core;
using Game.Rules;
using System.Diagnostics;
namespace Game.AI
{
    public interface IAiOpponent
    {
        IEnumerable<int> Think(State s, int level, int milliseconds); Move Best
        {
            get;
        }
    }
    public partial class Search : IAiOpponent
    {
        readonly IRuleSet rules;
        readonly Random rng;
        public readonly HashSet<ulong> Seen = new HashSet<ulong>();
        public Search(IRuleSet r, int seed = 17)
        {
            rules = r;
            rng = new Random(seed);
        }
        public Move Best
        {
            get; private set;
        }
        int root, depth, nodes, cap; long limit; bool stop;
        Stopwatch timer = new Stopwatch(); Dictionary<ulong, int> cache = new Dictionary<ulong, int>();
        static int Dist(int a, int b) => Math.Abs(a % 11 - b % 11) + Math.Abs(a / 11 - b / 11);
        static readonly int[] values = { 4000, 40, 100, 105, 110, 210, 315, 125, 180, 400, 420 };
        public static int Score(State s, int side)
        {
            if (s.result != Result.Playing)
                return s.result == Result.Draw ? 0 : ((int)s.result == side + 1 ? 100000 : -100000);
            int v = 0, p = s.units[s.Commander(1 - side)].pos, q = s.units[s.Commander(side)].pos;
            foreach (var u in s.units)
            if (u.Alive)
            {
                int w = values[(int)u.k] * u.hp / u.Max;
                if (u.k != Kind.Base && u.k != Kind.Commander)
                {
                    int foe = u.side == side ? p : q;
                    int home = u.side == 0 ? u.pos / 11 : 11 - u.pos / 11;
                    w += 2 * home + Math.Max(0, 7 - Dist(u.pos, foe)) * 5;
                }
                if (s.tactical)
                    w += s.Shield(u.pos) * 4 + (s.Concealed(u) ? 9 : 0);
                v += u.side == side ? w : -w;
            }
            return v;
        }
        public Move Quick(State s, List<Move> ms, int noise = 16)
        {
            s=s.View(s.side);
            if(s.frontier) { Routes.Add(s.PositionKey()); return Ranked(s,ms,Math.Max(9,noise))[0].move; }
            int top = int.MinValue;
            Move best = ms[0];
            foreach (var m in ms)
            {
                var next = rules.Preview(s, m);
                int v = Score(next, s.side) + rng.Next(noise) - (m.op == Order.End ? 45 : 0);
                if (m.id != 0 && s.units[m.id].k == Kind.Commander)
                    v -= 32;
                if (Seen.Contains(next.Key()))
                    v -= 85;
                if (!s.tactical && BoardRules.Threat(next, 1 - s.side))
                    v += 26;
                if (v > top)
                {
                    top = v;
                    best = m;
                }
            }
            Seen.Add(s.Key());
            return best;
        }
        // Enumerate work so the Web player can yield between nodes.
        sealed class Value
        {
            public int n;
        }
        IEnumerable<int> Visit(State s, int d, int lo, int hi, Value answer)
        {
            if (++nodes > cap || timer.ElapsedMilliseconds > limit)
            {
                stop = true;
                yield break;
            }
            yield return nodes;
            if (s.result != Result.Playing || d == 0)
            {
                answer.n = Score(s, root);
                yield break;
            }
            ulong key = s.Key() ^ (ulong)d * 7919UL;
            if (d < depth && cache.TryGetValue(key, out answer.n))
                yield break;
            var ms = rules.Legal(s);
            bool max = s.side == root;
            if (ms.Count == 0)
            {
                answer.n = !s.tactical && BoardRules.Threat(s, s.side) ? (max ? -99999 : 99999) : 0;
                yield break;
            }
            var rank = new List<(Move move, int score)>();
            foreach (var m in ms)
                rank.Add((m, Score(rules.Preview(s, m), s.side) - (m.op == Order.End ? 40 : 0)));
            rank.Sort((a, b) => b.score.CompareTo(a.score));
            int best = max ? -200000 : 200000, count = 0;
            foreach (var item in rank)
            {
                var val = new Value();
                foreach (int work in Visit(rules.Preview(s, item.move), d - 1, lo, hi, val))
                    yield return work;
                if (stop)
                    yield break;
                if (d == depth && Seen.Contains(rules.Preview(s, item.move).Key()))
                    val.n -= 85;
                if (max ? val.n > best : val.n < best)
                {
                    best = val.n;
                    if (d == depth)
                        Best = item.move;
                }
                if (max)
                    lo = Math.Max(lo, best);
                else
                    hi = Math.Min(hi, best);
                if (lo >= hi || ++count >= (s.tactical ? 5 : 14))
                {
                    answer.n = best;
                    yield break;
                }
            }
            answer.n = best;
            cache[key] = best;
        }
        public IEnumerable<int> Think(State s, int level, int milliseconds)
        {
            s=s.View(s.side);
            if(s.frontier) { foreach(int step in Plan(s,level,milliseconds)) yield return step; yield break; }
            root = s.side;
            var moves = rules.Legal(s);
            if (moves.Count == 0)
                yield break;
            Best = Quick(s, moves, level == 0 ? 115 : 12);
            if (level == 0)
                yield break;
            timer.Restart();
            limit = milliseconds;
            nodes = 0;
            cap = level == 1 ? 1500 : 18000;
            cache.Clear();
            stop = false;
            for (depth = 1; depth <= (level == 1 ? (s.tactical ? 3 : 2) : (s.tactical ? 6 : 5)); depth++)
            {
                Move previous = Best;
                foreach (int w in Visit(s, depth, -200000, 200000, new Value()))
                    yield return w;
                if (stop)
                {
                    Best = previous;
                    break;
                }
            }
        }
    }
}


