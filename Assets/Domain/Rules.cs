using System;
using System.Collections.Generic;
using Game.Core;
using static Game.Core.Kind;
using static Game.Core.Stats;
namespace Game.Rules
{
    public interface IRuleSet
    {
        State Start(); List<Move> Legal(State s); State Preview(State s, Move m); State Apply(State s, Move m); Result Outcome(State s);
    }
    public sealed partial class BoardRules : IRuleSet
    {
        readonly bool tactics, minimal, legacy, modern, frontier, monsoon; readonly int seed;
        public BoardRules(bool tactical = false, bool minimal = false, bool legacy = false, bool modern=false, int seed=0, bool frontier=false, bool monsoon=false)
        {
            if (minimal && tactical) throw new ArgumentException("Choose one ruleset");
            tactics = tactical;
            this.minimal = minimal;
            this.legacy = legacy; this.modern=modern; this.seed=seed; this.frontier=frontier; this.monsoon=monsoon;
        }
        public State Start()
        {
            State s = new State { monsoon=monsoon, modern=modern, advanced=seed>0, seed=seed, tactical = tactics, minimal = minimal, legacy = legacy };
            string[] rows = minimal
                ? new[] { "......C....", ".....HFH...", ".N.A..G.S..", "....T...T..", ".....EMI..." }
                : new[] { "......C....", ".N..FH.HF..", "...A..S..A.", "..N.GT.TG..", "..IE..M..EI" };
            for (int side = 0; side < 2; side++)
            for (int y = 0; y < 5; y++)
            for (int x = 0; x < 11; x++)
            {
                int k = "CHIMETAGSFN".IndexOf(rows[y][x]);
                if (k >= 0)
                    s.Add((Kind)k, side, x + 11 * (side == 0 ? y : 11 - y));
            }
            if(s.advanced) { s.tiles=Battlefield.Generate(s,seed); s.Climate(); if(frontier) s.InitFrontier(); }
            return s;
        }
        static bool Cargo(Kind host, Kind sub)
        {
            bool light = sub == Commander || sub == Infantry || sub == Militia;
            switch (host)
            {
                case Base:
                    return sub == Commander;
                case Tank:
                    return light;
                case Engineer:
                    return Heavy(sub);
                case Navy:
                    return light || sub == Tank || sub == Plane;
                case Plane:
                    return light || sub == Tank;
                default:
                    return false;
            }
        }
        static bool Heavy(Kind k) => k == Artillery || k == Guard || k == Missile;
        static bool CanJoin(State s, Unit a, Unit b)
        {
            if (!Cargo(b.k, a.k) || a.carrier != 0 || s.Used(b.id))
                return false;
            foreach (var u in s.units)
            if (u.Alive)
            {
                if (u.carrier == a.id)
                    return false;
                if (u.carrier == b.id)
                {
                    Kind special = b.k == Navy ? Plane : Tank;
                    if ((b.k != Navy && b.k != Plane) || (u.k == special) == (a.k == special))
                        return false;
                }
            }
            return true;
        }
        // Flight follows the same eight cell rays as move generation. Centre included.
        public static int Circle(State s, int p, int side)
        {
            if (s.legacy) return 0;
            foreach (var u in s.units)
            {
                if (!u.Alive || u.side == side || u.carrier != 0 || u.k != Missile && !(s.modern && u.k==Guard)) continue;
                int dx = u.pos % 11 - p % 11, dy = u.pos / 11 - p / 11;
                if (dx * dx + dy * dy <= (u.k==Guard ? 1 : 4)) return u.id;
            }
            return 0;
        }
        public static int FallCell(State s, Move m)
        {
            var a = s.units[m.id];
            int dx = m.to % 11 - a.pos % 11, dy = m.to / 11 - a.pos / 11;
            int step = Math.Sign(dx) + 11 * Math.Sign(dy);
            for (int n = 1; n <= Math.Max(Math.Abs(dx), Math.Abs(dy)); n++)
            {
                int p = a.pos + n * step;
                if (Circle(s, p, a.side) != 0) return p;
            }
            return -1;
        }
        static bool Zone(State s, int p, int team) => Protector(s, p, team) != 0;
        public static int Protector(State s, int p, int team)
        {
            foreach (var u in s.units)
            if (u.Alive && u.side != team && u.carrier == 0 && (u.k == Guard || u.k == Navy || u.k == Missile))
            {
                int dx = Math.Abs(u.pos % 11 - p % 11), dy = Math.Abs(u.pos / 11 - p / 11);
                if (dx + dy > 0 && (dx + dy == 1 || u.k == Missile && dx + dy <= 2))
                    return u.id;
            }
            return 0;
        }
        static bool CanStop(Kind k, int p) => k == Navy ? Water(p) : !Sea(p);
        static bool Cross(Kind k, int a, int b)
        {
            if (k == Navy && a % 11 != b % 11 && a / 11 != b / 11 && !Water(a % 11 + b / 11 * 11) && !Water(b % 11 + a / 11 * 11))
                return false;
            return !Heavy(k) || (a / 11 < 6) == (b / 11 < 6) || a % 11 == b % 11 && (a % 11 == 5 || a % 11 == 7);
        }
        public static readonly int[] Ranges = { 12, 0, 1, 1, 1, 2, 3, 1, 2, 4, 4 };
        // Returns true on first attack when testing a commander's square.
        static bool Generate(State s, Unit a, List<Move> output, int test = -1, int special = 0)
        {
            Kind k = a.k;
            bool swim=s.modern && s.tactical && k==Infantry;
            int range = swim ? 2 : k==Plane ? s.Flight : Ranges[(int)k];
            if(special!=0 && k==Plane) range=4;
            int attack=s.monsoon?s.Reach(a):range;
            int limit=Math.Max(range,attack);
            for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                bool diag = dx * dy != 0;
                if (dx == 0 && dy == 0 || diag && !(k == Militia || k == Artillery || k == Missile || k == Plane || k == Navy))
                    continue;
                bool walk = true, intercepted = false;
                int prev = a.pos;
                int cost=s.monsoon?s.Cost(a,a.pos,true):0;
                if(special==2 && k==Tank) cost=0;
                for (int n = 1; n <= limit; n++)
                {
                    int x = a.pos % 11 + dx * n, y = a.pos / 11 + dy * n;
                    if (x < 0 || x >= 11 || y < 0 || y >= 12 || diag && k == Missile && n > 1)
                        break;
                    int p = x + 11 * y;
                    Ground ground=s.Tile(p);
                    bool water=Water(p) || Water(prev) || prev/11+p/11==11;
                    bool waterStart=Water(a.pos) || Water(prev) || a.pos/11+prev/11==11;
                    if(s.monsoon && k==Plane && ground==Ground.Peak) break;
                    if(s.monsoon && k==Plane && ground==Ground.Grove) {
                        if(Circle(s,p,a.side)!=0) intercepted=true;
                        prev=p;
                        continue;
                    }
                    if(s.monsoon) cost|=s.Cost(a,p,false);
                    bool inStride=!s.monsoon || n<=Math.Max(1,range-State.Penalty(special==0 || k==Tank && special==2 ? cost : cost & ~(k==Tank?1:4)));
                    if(s.monsoon && swim && n==2 && (!water && !waterStart || s.board[p]!=0)) inStride=false;
                    if(!s.monsoon && swim && n==2 && (!water && !waterStart || s.board[p]!=0)) break;
                    if(k==Navy && ground==Ground.Reef) break;
                    if(k!=Plane && !swim && (ground==Ground.Gap || ground==Ground.Scaffold)) {
                        walk=false;
                        if(k==Artillery && s.riverStay && s.board[p]!=0) {
                            var swimmer=s.units[s.board[p]];
                            if(swimmer.side!=a.side) {
                                if(test==p) return true;
                                if(test<0) output.Add(new Move(a.id,p,Order.Stay));
                            }
                        }
                        if(k==Artillery || k==Missile) continue;
                        break;
                    }
                    if(k!=Plane && k!=Navy && ground==Ground.Peak) {
                        walk=false;
                        if(k==Artillery || k==Missile) continue;
                        break;
                    }
                    Unit b = s.units[s.board[p]];
                    if (k == Plane && (intercepted || Circle(s, p, a.side) != 0))
                    {
                        // Offer a dangerous flight, never an attack, check, or embarkation.
                        if (test >= 0) break;
                        intercepted = true;
                        if (!Sea(p) && (!b.Alive || b.side != a.side))
                            output.Add(new Move(a.id, p, Order.Intercept));
                        continue;
                    }
                    bool defended = k == Plane && Zone(s, p, a.side);
                    bool pass = Cross(k, prev, p);
                    prev = p;
                    bool stop = (CanStop(k, p) || swim) && pass;
                    if (k == Navy && !pass)
                        break;
                    bool canWalk = walk && stop && !defended && inStride;
                    if (b.Alive && b.side != a.side)
                    {
                        bool remote = k == Artillery || k == Plane || k == Missile || k == Navy && n <= 3 || Sea(p) && (k == Guard || k == Tank);
                        if(s.monsoon && n>attack) break;
                        if(s.monsoon && !canWalk && walk && stop && k!=Commander && k!=Plane && k!=Navy) remote=true;
                        // A capture advances only on a kill. Artillery can clear screens
                        // on a capture, but cannot use that trajectory for an empty move.
                        if(!s.oldCaptures) {
                            if(k==Plane && b.k==Plane) remote=false;
                            if(k==Artillery) {
                                // Only open sea permits a stationary shot. A broken
                                // bridge cannot be occupied (handled above).
                                remote=Sea(p) || s.riverStay && (Mixed(p) && x>2 || State.Span(p));
                                if(!remote) canWalk=true;
                            }
                            if(k==Navy) remote=b.k!=Navy && x!=2 && (Sea(p) || n<=3);
                        }
                        bool hit = (k != Commander || n == 1) && (canWalk || remote);
                        if (hit)
                        {
                            if (test == p)
                                return true;
                            if (test < 0)
                            {
                                if (canWalk)
                                    output.Add(new Move(a.id, p, Order.Capture));
                                if (remote && (!s.oldCaptures || !canWalk || k != Navy || !Sea(p)))
                                    output.Add(new Move(a.id, p, Order.Stay));
                            }
                        }
                    }
                    else if (test < 0)
                    {
                        if (!b.Alive && canWalk)
                            output.Add(new Move(a.id, p, Order.Move));
                        if (b.Alive && inStride && walk && pass && !defended && (stop || b.k == Navy) && CanJoin(s, a, b))
                            output.Add(new Move(a.id, p, Order.Join));
                    }
                    if (k!=Plane && k!=Navy && ((!s.monsoon && ground==Ground.Hill) || ground==Ground.Grove)) {
                        walk=false;
                        if(k!=Artillery && k!=Missile) break;
                    }
                    if (defended && s.legacy)
                        break;
                    if (k != Plane && (!stop || b.Alive))
                    {
                        walk = false;
                        if (k != Artillery && k != Missile && k != Navy)
                            break;
                        if (k == Navy && b.Alive && b.k == Navy)
                            break;
                    }
                }
            }
            return false;
        }
        public static bool Threat(State s, int team)
        {
            Unit a = s.units[s.Commander(team)];
            if (!a.Alive)
                return true;
            if (!s.oldCaptures && a.carrier!=0 && s.units[a.carrier].k==Base) return false;
            Unit b = s.units[s.Commander(1 - team)];
            if (a.carrier == 0 && b.Alive && b.carrier == 0 && (a.pos % 11 == b.pos % 11 || a.pos / 11 == b.pos / 11))
            {
                int step = a.pos % 11 == b.pos % 11 ? 11 : 1;
                bool clear = true;
                for (int p = Math.Min(a.pos, b.pos) + step; p < Math.Max(a.pos, b.pos); p += step)
                if (s.board[p] != 0)
                {
                    clear = false;
                    break;
                }
                if (clear)
                    return true;
            }
            foreach (var u in s.units)
            if (u.Alive && u.side != team && u.k != Base && Generate(s, u, null, a.pos))
                return true;
            return false;
        }
        public List<Move> Legal(State s)
        {
            var moves = new List<Move>(80);
            if(s.advanced) s=s.View(s.side);
            if (s.result != Result.Playing)
                return moves;
            foreach (Unit a in s.units)
            if (a.Alive && a.side == s.side && !s.Used(a.id) && a.k != Base)
            {
                Generate(s, a, moves);
                if(s.frontier) s.Works(a,moves);
                if(s.monsoon && State.FieldUnit(a) && a.carrier==0) moves.Add(new Move(a.id,a.pos,Order.Watch));
            }
            if(s.doctrine && s.Wait(s.side)==0) DoctrineOrders(s,moves);
            if (!s.tactical)
            {
                int j = 0;
                for (int i = 0; i < moves.Count; i++)
                {
                    var m = moves[i];
                    var next = Preview(s, m);
                    if (next.Commander(s.side) != 0 && (next.Commander(1 - s.side) == 0 || !Threat(next, s.side)))
                        moves[j++] = m;
                }
                moves.RemoveRange(j, moves.Count - j);
            }
            else if (s.steps > 0)
                moves.Add(Move.Pass);
            return moves;
        }
        static void Remove(State s, int i)
        {
            var u = s.units[i];
            if (u.carrier == 0)
                s.board[u.pos] = 0;
            s.units[i].hp = 0;
            for (int j = 1; j < 39; j++)
            if (s.units[j].carrier == i)
                {
                    if((!s.oldCaptures || s.modern && s.tactical) && u.k==Base) {
                        s.units[j].carrier=0;
                        s.board[u.pos]=j;
                    } else s.units[j].hp = 0;
                }
        }
        // Resolve a declared order against the authoritative board only after selection.
        public static Move Resolve(State s,Move m)
        {
            // Stay fixes the landing square, not the flight path. Check even when
            // a caller previews a strike directly, without a visibility projection.
            if((s.frontier || m.op==Order.Stay) && m.id>0 && m.op<Order.Intercept &&
                s.units[m.id].k==Plane && FallCell(s,m)>=0)
                return new Move(m.id,m.to,Order.Intercept){skill=m.skill};
            return m;
        }
        static int Obstruction(State s, Move m)
        {
            if(!s.frontier || m.op==Order.Stay || m.op>=Order.Intercept) return -1;
            var u=s.units[m.id];
            if(!s.oldCaptures && u.k==Artillery && m.op==Order.Capture) return -1;
            int from=u.pos;
            int step=Math.Sign(m.to%11-from%11)+11*Math.Sign(m.to/11-from/11);
            if(step==0) return -1;
            for(int p=from+step;;p+=step) {
                if(u.k!=Plane || p==m.to) {
                    if(s.board[p]!=0 && (p!=m.to || m.op==Order.Move)) return p;
                    if(u.k!=Plane && u.k!=Infantry && (s.tiles[p]==Ground.Gap || s.tiles[p]==Ground.Scaffold)) return p;
                }
                if(p==m.to) break;
            }
            return -1;
        }
        public State Preview(State original, Move m)
        {
            State s = original.Copy();
            m=Resolve(original,m);
            s.reaction=s.reacted=s.reactionDamage=0;
            s.check = false;
            if (m.op != Order.End)
            {
                int i = m.id, p = m.to, t = s.board[p];
                Unit a = s.units[i];
                if(m.skill!=0) {
                    if(a.side==0) s.redWait=5; else s.blueWait=5;
                    if(m.op==Order.Watch) s.units[i].stance=true;
                }
                bool advance = m.op != Order.Stay && m.op != Order.Intercept;
                if (m.op == Order.Intercept)
                    Remove(s, i);
                if (s.tactical)
                {
                    s.used |= 1L << i;
                    if (a.carrier > 0)
                        s.used |= 1L << a.carrier;
                    if (m.op == Order.Join)
                        s.used |= 1L << t;
                    for (int j = 1; j < 39; j++)
                    if (s.units[j].carrier == i)
                        s.used |= 1L << j;
                }
                int obstacle=Obstruction(s,m);
                if(m.op==Order.Watch) {
                    s.units[i].watching=true; advance=false;
                } else if(s.frontier && m.op>=Order.Sandbags) {
                    s.Change(m); advance=false;
                    if(s.Tile(a.pos)==Ground.Grove) s.units[i].exposed=true;
                }
                else if(obstacle>=0) {
                    advance=false;
                    s.contact=obstacle+1;
                    if(s.board[obstacle]>0) s.units[s.board[obstacle]].exposed=true;
                }
                else if(s.advanced && t!=0 && s.units[t].side!=a.side && s.Concealed(s.units[t])) {
                    // A move into an unobserved occupied grove reveals the occupant.
                    advance=false;
                    s.units[t].exposed=true;
                }
                else if (m.op == Order.Capture || m.op == Order.Stay)
                {
                    if(s.advanced && s.Tile(a.pos)==Ground.Grove) s.units[i].exposed=true;
                    bool exchange = a.k == Plane && Zone(s, p, a.side);
                    int bonus=m.skill==1 && a.k==Missile ? 1 : 0;
                    int hit = s.tactical ? Math.Max(1,a.Power+bonus-s.Shield(p)) : 100;
                    if(s.doctrine && hit>1 && s.Absorb(s.units[t],a,m.op)) hit--;
                    s.units[t].hp -= hit;
                    if (s.units[t].hp <= 0)
                        { Remove(s, t); if(s.board[p]!=0) advance=false; }
                    else
                        advance = false;
                    if (exchange)
                    {
                        Remove(s, i);
                        advance = false;
                    }
                }
                if (advance)
                {
                    if (a.carrier == 0)
                        s.board[a.pos] = 0;
                    s.units[i].carrier = m.op == Order.Join ? t : 0;
                    if (m.op != Order.Join)
                        s.board[p] = i;
                    s.units[i].pos = p; s.units[i].exposed=false;
                    for (int j = 1; j < 39; j++)
                    if (s.units[j].carrier == i)
                        s.units[j].pos = p;
                }
                if(s.monsoon && advance && m.op!=Order.Join && s.units[i].Alive) React(s,i);
                s.steps++;
            }
            if (!s.tactical || s.steps >= 3 || m.op == Order.End)
            {
                s.side = 1 - s.side;
                s.turn++; s.contact=0;
                if(s.doctrine && s.side==0) {
                    s.redWait=Math.Max(0,s.redWait-1); s.blueWait=Math.Max(0,s.blueWait-1);
                    s.spent=0;
                }
                s.Climate();
                if(s.advanced) for(int i=1;i<s.units.Length;i++)
                    if(s.units[i].side==s.side) {s.units[i].exposed=false; s.units[i].watching=false; s.units[i].stance=false;}
                s.steps = 0;
                s.used = 0;
            }
            if(s.frontier) {
                s.phase=((s.turn-1)/2)%4; s.night=s.phase>=2;
                if(s.perspective!=0) {
                    if(s.monsoon && original.Commander(original.side)!=0 && s.Commander(original.side)==0)
                        s.result=original.side==0 ? Result.Blue : Result.Red;
                    else if(original.Commander(1-original.side)!=0 && s.Commander(1-original.side)==0)
                        s.result=original.side==0 ? Result.Red : Result.Blue;
                    return s;
                }
            }
            if (s.Commander(0) == 0)
                s.result = s.Commander(1) == 0 ? Result.Draw : Result.Blue;
            else if (s.Commander(1) == 0)
                s.result = Result.Red;
            return s;
        }
        static void React(State s,int id)
        {
            var target=s.units[id];
            if(s.Concealed(target)) return;
            foreach(var w in s.units) {
                if(!w.Alive || !w.watching || w.side==target.side || !s.Watches(w,target.pos)) continue;
                s.units[w.id].watching=false;
                s.units[w.id].exposed=true;
                s.reaction=w.id; s.reacted=id;
                s.reactionDamage=Math.Max(1,w.Power-s.Shield(target.pos));
                if(s.doctrine && target.k==Infantry && s.Nation(target.side)==6 && Stats.Mixed(target.pos) &&
                    s.Shield(target.pos)==0 && s.reactionDamage>1 && s.Spend(target.side)) s.reactionDamage--;
                s.reactionDamage=Math.Min(target.hp,s.reactionDamage);
                s.units[id].hp-=s.reactionDamage;
                if(!s.units[id].Alive) Remove(s,id);
                if(target.k==Commander) s.units[w.id].hero=true;
                break; // one response per arrival, stable unit order
            }
        }
        public State Apply(State s, Move m)
        {
            if (!Legal(s).Exists(a => a.Same(m)))
                throw new ArgumentException("Illegal move");
            State n = Preview(s, m);
            n.Observe();
            n.result = Outcome(n);
            // Marks are presentation state. They never affect search or threefold repetition.
            int enemy = s.Commander(1 - s.side);
            if (s.tactical && enemy != 0 && n.units[enemy].hp < s.units[enemy].hp)
                n.units[m.id].hero = true;
            for (int i = 1; i < n.units.Length; i++)
            {
                var u = n.units[i];
                bool checking = n.check && u.Alive && u.side != n.side && u.k != Base &&
                    Generate(n, u, null, n.units[enemy].pos);
                n.units[i].checking = checking;
                if (checking) n.units[i].hero = true;
            }
            return n;
        }
        public Result Outcome(State s)
        {
            if (s.result != Result.Playing)
                return s.result;
            s.check = !s.tactical && Threat(s, s.side);
            return Legal(s).Count > 0 ? Result.Playing : !s.check ? Result.Draw : s.side == 0 ? Result.Blue : Result.Red;
        }
    }
}