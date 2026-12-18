using Game.Core;
using Game.Rules;
using static Game.Core.Stats;
using static Game.Core.Kind;
namespace Game.Core
{
    public static partial class Study
    {
        public static State Setup(int lesson, out Move goal)
        {
            if(lesson==ShelterLesson) {
                var fort=new State();
                fort.Add(Commander,0,Cell("k1"));
                int chief=fort.Add(Commander,1,Cell("g10"));
                fort.units[chief].carrier=fort.Add(Base,1,Cell("g10"));
                goal=new Move(fort.Add(Artillery,0,Cell("g7")),Cell("g10"),Order.Capture);
                return fort;
            }
            if(IsField(lesson)) return FieldSetup(lesson,out goal);
            var s = new State { tactical = lesson == 7 };
            int i = lesson - 8;
            string[] cells = { "e7", "d6", "f6", "c5", "f3", "e6", "f5", "d5", "f6", "e5", "c7", "h5" };
            Kind[] types = { Infantry, Militia, Tank, Artillery, Plane, Engineer, Missile, Guard, Navy, Artillery, Plane, Tank };
            string[] king = { "e8", "e7", "f8", "f8", "f7", "e7", "f7", "d6", "c6", "e8", "g7", "j5" };
            s.Add(Commander, 0, Cell("k1"));
            s.Add(Commander, 1, Cell(i >= 0 ? king[i] : "h11"));
            int id;
            goal = default;
            if (i >= 0)
            {
                if (i == 8)
                    cells[i] = "b5";
                id = s.Add(types[i], 0, Cell(cells[i]));
                s.Add(Infantry, 1, Cell("i10"));
                s.Add(Infantry, 0, Cell("h3"));
                if (i == 9)
                    s.Add(Infantry, 1, Cell("e6"));
                if (i == 10)
                    s.Add(Militia, 0, Cell("e7"));
                goal = new Move(id, Cell(king[i]), Order.Capture);
            }
            else
            {
                switch (lesson)
                {
                    case 0:
                        id = s.Add(Infantry, 0, Cell("e4"));
                        goal = new Move(id, Cell("e5"), Order.Move);
                        break;
                    case 1:
                        id = s.Add(Militia, 0, Cell("e4"));
                        s.Add(Infantry, 1, Cell("f5"));
                        goal = new Move(id, Cell("f5"), Order.Capture);
                        break;
                    case 2:
                        id = s.Add(Artillery, 0, Cell("f6"));
                        goal = new Move(id, Cell("f7"), Order.Move);
                        break;
                    case 3:
                        id = s.Add(Navy, 0, Cell("b3"));
                        goal = new Move(id, Cell("b6"), Order.Move);
                        break;
                    case 4:
                        id = s.Add(Artillery, 0, Cell("d4"));
                        s.Add(Tank, 1, Cell("d7"));
                        s.Add(Infantry, 0, Cell("d5"));
                        goal = new Move(id, Cell("d7"), Order.Capture);
                        break;
                    case 5:
                        id = s.Add(Infantry, 0, Cell("f4"));
                        s.Add(Tank, 0, Cell("g4"));
                        goal = new Move(id, Cell("g4"), Order.Join);
                        break;
                    case 6:
                        id = s.Add(Infantry, 0, Cell("g4"));
                        s.units[id].carrier = s.Add(Tank, 0, Cell("g4"));
                        goal = new Move(id, Cell("g5"), Order.Move);
                        break;
                    case 7:
                        id = s.Add(Tank, 0, Cell("e4"));
                        s.Add(Infantry, 1, Cell("e5"));
                        goal = new Move(id, Cell("e5"), Order.Capture);
                        break;
                }
            }
            return s;
        }
    }
}
