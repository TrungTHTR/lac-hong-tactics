using System;
using System.Linq;
using System.Text.Json;
using Game.Core;
using Game.Persistence;
using static Game.Core.Stats;

static class UndoTests
{
    static void Check(bool ok,string message)
    {
        if (!ok) throw new Exception("Undo: "+message);
    }

    static readonly JsonSerializerOptions Fields = new JsonSerializerOptions { IncludeFields=true };
    static string Snapshot(State s) => JsonSerializer.Serialize(s, Fields);
    static Match Resume(Match game) => new Match(JsonSerializer.Deserialize<Record>(
        JsonSerializer.Serialize(game.data,Fields),Fields));
    static Move Step(Match m) => m.rules.Legal(m.S).First(a=>a.op==Order.Move);

    public static void Run()
    {
        foreach(bool minimal in new[]{false,true})
        foreach(int human in new[]{0,1})
        {
            var m=new Match(new Record { human=human, minimal=minimal, version=3, captureRevision=2 });
            if (human==1) m.Play(Step(m));
            Check(!m.CanUndo && !m.TryUndo(), "opening belongs to machine");
            var before=Snapshot(m.S);
            var order=Step(m);
            for(int i=0;i<4;i++) {
                m.Play(order);
                Check(m.S.result==Result.Playing, "discarded branch counted as repetition");
                m.Play(Step(m));
                Check(m.CanUndo && m.TryUndo() && Snapshot(m.S)==before, "AI takeback");
                Check(m.data.moves.Count==human && m.frames.Count==human+1, "truncated history");
            }
            m.Play(m.rules.Legal(m.S).Last(a=>a.op==Order.Move));
            Check(Snapshot(Resume(m).S)==Snapshot(m.S),"alternate line after takeback");
        }

        foreach(bool advanced in new[]{false,true})
        foreach(bool early in new[]{false,true})
        {
            var m=new Match(new Record { tactics=true, advanced=advanced, version=advanced?7:3,
                seed=advanced?1:0, captureRevision=2 });
            var opening=Snapshot(m.S);
            var first=advanced?m.rules.Legal(m.S).First(x=>x.skill==2 && x.op==Order.Watch):Step(m);
            m.Play(first);
            if(!early)m.Play(Step(m));
            string previous=Snapshot(m.S);
            var last=Step(m);
            m.Play(last);
            if(early)m.Play(Move.Pass);
            Check(m.S.side==1,"reply side");
            m.Play(Step(m));
            m.Play(Move.Pass);
            Check(m.S.turn==3,"next round");
            m=Resume(m);
            Check(m.TryUndo() && Snapshot(m.S)==previous,"restore full tactical state after reload");
            Check(m.rules.Legal(m.S).Any(x=>x.Same(last)), "can play restored order");
            if(!early)Check(m.TryUndo(), "second action");
            Check(m.TryUndo() && !m.CanUndo && Snapshot(m.S)==opening,"skill, fog and weather reset");
        }

        var local=new Match(new Record {local=true,version=3,tactics=true,captureRevision=2});
        var initial=Snapshot(local.S);
        var join=local.rules.Legal(local.S).First(x=>x.op==Order.Join);
        local.Play(join);
        var carried=Snapshot(local.S);
        local.Play(Move.Pass);
        local.Play(Step(local));
        Check(local.TryUndo() && local.S.side==1 && local.S.steps==0,"one local order");
        Check(local.TryUndo() && local.S.side==0 && Snapshot(local.S)==initial,"undo join through pass");
        local.Play(join);
        Check(Snapshot(local.S)==carried,"repeat join");

        var study=Study.Setup(Study.SeaLane,out var goal);
        var puzzle=new Match(new Record {local=true,version=3,tactics=true,lesson=Study.SeaLane},study);
        var wrong=new Move(goal.id,Cell("b4"),Order.Capture);
        puzzle.Play(wrong);
        Check(puzzle.TryUndo() && Study.Guide(puzzle.S,Study.SeaLane,puzzle.rules).Same(goal),"restore puzzle guide");
        puzzle.Play(goal);
        var next=Study.Guide(puzzle.S,Study.SeaLane,puzzle.rules);
        puzzle.Play(next);
        Check(puzzle.S.result==Result.Red && puzzle.TryUndo() && puzzle.S.result==Result.Playing &&
            puzzle.S.units[puzzle.S.board[next.to]].Alive,"restore captured commander in exercise");
        var closed=new Match(new Record {local=true,version=3});
        closed.Play(Step(closed));
        closed.S.result=Result.Draw;
        Check(!closed.TryUndo(),"finished match");
        closed.S.result=Result.Playing;
        closed.data.resign=0;
        Check(!closed.TryUndo(),"resignation");
        Console.WriteLine("Undo passed: classic, minimal, AI both sides, repetition, tactical, doctrine, saves, cargo, study, result guards");
    }
}
