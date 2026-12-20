using System;
using Game.Core;
using Game.Rules;
using System.Collections.Generic;
namespace Game.Persistence
{
    [Serializable]
    public class Record
    {
        public const int CurrentCaptures=2;
        public int captureRevision; public bool advanced; public int seed;
        public int version = 2, red, blue, level = 1, human, lesson = -1, resign = -1; public bool tactics, local, minimal;
        public List<Move> moves = new List<Move>();
    }
    public class Match
    {
        public Record data; public BoardRules rules; public List<State> frames = new List<State>();
        readonly Dictionary<ulong,int> counts=new Dictionary<ulong,int>();
        public State S => frames[frames.Count - 1];
        public Match(Record record, State start = null)
        {
            if (record == null || record.captureRevision<0 || record.captureRevision>Record.CurrentCaptures || (record.version != 1 && record.version != 2 && record.version != 3 && record.version != 4 && record.version != 5 && record.version != 6 && record.version != 7) || (record.version>=4 && !record.advanced) || (record.advanced && (!record.tactics || record.version<3 || record.seed<=0 || record.lesson>=0)) || (record.minimal && (record.tactics || record.lesson >= 0 || record.version == 1)) || record.moves == null || record.moves.Count > 4000 || record.red < 0 || record.red > 10 || record.blue < 0 || record.blue > 10 || record.human < 0 || record.human > 1 || record.level < 0 || record.level > 2 || record.lesson < -1 || record.lesson >= Study.Count)
                throw new ArgumentException();
            if(Study.IsField(record.lesson) && (start==null || !start.monsoon || !record.local || !record.tactics || record.moves.Count!=0))
                throw new ArgumentException("Invalid field exercise");
            data = record;
            rules = new BoardRules(record.tactics, record.minimal, record.version == 1, record.version>=3 && record.lesson<0, record.advanced ? record.seed : 0, record.version>=4,record.version>=5);
            frames.Add(start ?? rules.Start());
            // Keep previous saves, replays and ongoing rooms on their original rules.
            // Practice always uses today's rules, including lessons created before v2.
            S.oldCaptures=record.captureRevision==0 && record.lesson<0;
            S.riverStay=record.captureRevision==1 && record.lesson<0;
            if(record.version>=6) S.EnableDoctrine(record.red,record.blue,record.version>=7);
            counts[S.Key()]=1;
            foreach (var m in record.moves)
                Advance(m);
            if (record.resign >= 0)
                S.result = record.resign == 0 ? Result.Blue : Result.Red;
        }
        void Advance(Move m)
        {
            var n = rules.Apply(S, m);
            frames.Add(n);
            var key=n.Key();
            counts.TryGetValue(key,out int count);
            counts[key]=count+1;
            if (n.result == Result.Playing && count>=2)
                n.result = Result.Draw;
        }
        // A frame is the position BEFORE the move with the same index.
        // Undo a player's decision, not an end-turn marker or the AI response.
        int UndoIndex()
        {
            if (data.resign >= 0 || (data.lesson < 0 && S.result != Result.Playing))
                return -1;
            for (int i = data.moves.Count - 1; i >= 0; --i)
                if (data.moves[i].op != Order.End &&
                    (data.local || frames[i].side == data.human))
                    return i;
            return -1;
        }
        public bool CanUndo => UndoIndex() >= 0;
        public bool TryUndo()
        {
            int index = UndoIndex();
            if (index < 0) return false;
            // A discarded continuation must not count towards a draw on the new line.
            for (int i = frames.Count - 1; i > index; --i)
            {
                ulong key = frames[i].Key();
                if (--counts[key] == 0) counts.Remove(key);
            }
            frames.RemoveRange(index + 1, frames.Count - index - 1);
            data.moves.RemoveRange(index, data.moves.Count - index);
            return true;
        }
        public void Play(Move m)
        {
            Advance(m);
            data.moves.Add(m);
        }
    }
}
