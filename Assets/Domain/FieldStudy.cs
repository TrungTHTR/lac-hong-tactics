using Game.Rules;
using static Game.Core.Kind;
using static Game.Core.Stats;

namespace Game.Core
{
    public static partial class Study
    {
        // Never renumber earlier lessons. Completion IDs persist on the device.
        public const int FieldStart=20, CombinationStart=28, ShelterLesson=48, SeaLane=49, Count=50;
        public static bool IsField(int lesson) => lesson>=FieldStart && lesson<Count && lesson!=ShelterLesson;
        public static bool IsCombination(int lesson) => IsField(lesson) && lesson>=CombinationStart;
        static State FieldSetup(int lesson,out Move goal)
        {
            var s=new State { tactical=true,modern=true,advanced=true,monsoon=true,
                seed=1400+lesson,tiles=new Ground[132],turn=lesson==38?7:1 };
            int Red(Kind kind,string cell) => s.Add(kind,0,Cell(cell));
            int Blue(Kind kind,string cell,int hp=0) => s.Add(kind,1,Cell(cell),hp);
            void Tile(string cell,Ground g) => s.tiles[Cell(cell)]=g;
            Move Drill(Kind k,string from,string to,Order op) => new Move(Red(k,from),Cell(to),op);
            Red(Commander,"k1");
            goal=default;
            if(lesson<CombinationStart) Blue(Commander,"j11");
            // Deliberately sparse terrain. Pick a reproducible forecast rather than
            // changing weather after generating the moisture and outlook maps.
            int weather=lesson==33?2:lesson==39?3:lesson==38?4:0;
            do { s.seed++; s.Forecast(); } while(s.weather!=weather);
            switch(lesson)
            {
                case 20:
                    Tile("g4",Ground.Hill); Blue(Tank,"g7");
                    goal=Drill(Tank,"g4","g7",Order.Stay); break;
                case 21:
                    Tile("e5",Ground.Pit); Blue(Guard,"g7");
                    goal=Drill(Militia,"e5","g7",Order.Stay); break;
                case 22: goal=Drill(Engineer,"g4","g5",Order.Sandbags); break;
                case 23: goal=Drill(Engineer,"f5","f6",Order.Repair); break;
                case 24:
                    Blue(Infantry,"h7");
                    goal=Drill(Tank,"h5","h5",Order.Watch); break;
                case 25:
                    Tile("g5",Ground.Grove);
                    goal=Drill(Missile,"e5","g5",Order.Demolish); break;
                case 26:
                    Red(Militia,"g5"); Blue(Guard,"i6"); Blue(Tank,"g7");
                    goal=Drill(Plane,"g4","g7",Order.Stay); break;
                case 27: goal=Drill(Infantry,"c5","a5",Order.Move); break;

                case 28: Blue(Commander,"g5"); Red(Tank,"g3"); Red(Infantry,"f5"); break;
                case 29: Blue(Commander,"f5"); Red(Militia,"e4"); Red(Artillery,"i5"); break;
                case 30: Blue(Commander,"d7"); Red(Navy,"b7"); Red(Artillery,"d4"); break;
                case 31: Blue(Commander,"h5"); Tile("h5",Ground.Hill); Red(Tank,"h3"); Red(Tank,"f5"); break;
                case 32:
                    Blue(Commander,"i5"); Tile("i5",Ground.Pit);
                    Red(Tank,"g5"); Red(Artillery,"i2"); Red(Missile,"k5"); break;
                case 33: Blue(Commander,"g8"); Red(Plane,"g5"); Red(Missile,"e8"); break;
                case 34:
                    Blue(Commander,"h8"); Blue(Guard,"g8",4);
                    Red(Tank,"g6"); Red(Plane,"h5"); Red(Missile,"j8"); break;
                case 35:
                    int cmd=Blue(Commander,"g8");
                    s.units[cmd].carrier=Blue(Base,"g8",5);
                    Red(Tank,"g6"); Red(Artillery,"d8"); Red(Militia,"h7"); break;
                case 36:
                    Blue(Commander,"g8"); Tile("g8",Ground.Wall);
                    Red(Tank,"f8"); Red(Artillery,"g5"); Red(Militia,"h7"); break;
                case 37:
                    Blue(Commander,"i8"); Tile("f8",Ground.Hill);
                    Red(Tank,"f8"); Red(Infantry,"j8"); break;
                case 38:
                    Blue(Commander,"g9"); Red(Artillery,"g6"); Red(Artillery,"d9"); Red(Tank,"k9"); break;
                case 39:
                    Blue(Commander,"g8"); Tile("g8",Ground.Pit); Tile("i8",Ground.Pit);
                    Red(Artillery,"g5"); Red(Guard,"i8"); Red(Tank,"e8"); break;
                // The first kill moves the observer into sight of the wounded commander.
                case 40:
                    Blue(Commander,"i10",5); Blue(Plane,"h8",4);
                    Red(Plane,"h5"); Red(Artillery,"f10"); break;
                case 41:
                    Blue(Commander,"d9",5); Blue(Navy,"b6",5);
                    Red(Navy,"b3"); Red(Artillery,"d6"); break;
                case 42:
                    Blue(Commander,"d8",5); Blue(Infantry,"c4",5);
                    Red(Navy,"b3"); Red(Artillery,"d5"); break;
                case 43:
                    Blue(Commander,"i6",5); Blue(Tank,"g4",5); Blue(Infantry,"f4");
                    Red(Artillery,"d4"); Red(Artillery,"f9"); Red(Infantry,"g1"); break;
                case 44: // Clear a ship blocking the diagonal approach to the coast.
                    Blue(Commander,"c5",5); Blue(Navy,"b4",5);
                    Red(Artillery,"e4"); Red(Navy,"a3"); break;
                case 45:
                    Blue(Commander,"f9",5); Blue(Tank,"d7",5);
                    Red(Infantry,"d5"); Red(Artillery,"d4"); Red(Artillery,"i9"); break;
                case 46:
                    Blue(Commander,"h9",5); Blue(Guard,"f7",5);
                    Red(Infantry,"f5"); Red(Artillery,"f4"); Red(Artillery,"k9"); break;
                case 47:
                    Blue(Commander,"e5",4); Blue(Guard,"e3",5);
                    Red(Navy,"b3"); Red(Plane,"e2"); break;
                case SeaLane:
                    // B2 must stay outside B4 so A3 can take the coast at C5.
                    Blue(Commander,"c5",5); Blue(Infantry,"b4");
                    Red(Navy,"b2"); Red(Navy,"a3"); break;
                default: throw new System.ArgumentOutOfRangeException(nameof(lesson));
            }
            s.InitFrontier();
            if(lesson==23) { s.durability[Cell("f6")]=s.durability[Cell("f7")]=6; s.Observe(); }
            if(lesson==36) { s.durability[Cell("g8")]=5; s.Observe(); }
            if(lesson>=CombinationStart) goal=Guide(s,lesson,new BoardRules(true));
            return s;
        }

        // A hint is a possible route, not an answer key. Other winning sequences count.
        public static Move Guide(State s,int lesson,BoardRules rules)
        {
            if(s.side!=0 || s.result!=Result.Playing) return default;
            foreach(var m in rules.Legal(s)) {
                bool scout=lesson==38 && m.op==Order.Move && m.to==Cell("i9");
                bool breach=lesson==36 && m.op==Order.Demolish && m.to==Cell("g8");
                if(!scout && !breach && m.op!=Order.Capture && m.op!=Order.Stay) continue;
                var n=rules.Apply(s,m);
                if(n.result==Result.Red || Guide(n,lesson,rules).id>0) return m;
            }
            return default;
        }
    }
}
