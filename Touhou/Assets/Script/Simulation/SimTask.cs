using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace Danmaku
{
    public static class SimTask
    {
        public static FrameWait DelayFrame(int frames, CancellationToken token)
        {
            if(!Simulation.IsRunning) throw new InvalidOperationException("[SimTask] 진행중인 시뮬레이션이 없습니다.");
            return Simulation.DelayFrame(frames, token);
        }

        public static FrameWait NextFrame(CancellationToken token) => DelayFrame(1,token);
    }

    public readonly struct FrameWait
    {
        readonly SimScheduler _scheduler;
        readonly int _wakeFrame;
        readonly CancellationToken _token;

        internal FrameWait(SimScheduler scheduler, int wakeFrame, CancellationToken token)
        {
            _scheduler = scheduler;
            _wakeFrame = wakeFrame;
            _token = token;
        }

        public Awaiter GetAwaiter() => new Awaiter(this);

        public readonly struct Awaiter : ICriticalNotifyCompletion
        {
            readonly FrameWait _wait;
            internal Awaiter(FrameWait wait) {_wait = wait;}

            public bool IsCompleted => false;
            public void GetResult() {}
            public void OnCompleted(Action resume) => _wait._scheduler.Add(_wait._wakeFrame, _wait._token, resume);
            public void UnsafeOnCompleted(Action resume) => OnCompleted(resume);
        }
    }

    internal sealed class SimScheduler
    {
        struct Pending
        {
            public CancellationToken Token;
            public Action Resume;
        }

        readonly Dictionary<int, List<Pending>> _byFrame = new Dictionary<int, List<Pending>>();
        readonly Stack<List<Pending>> _spare = new Stack<List<Pending>>();

        public void Add(int wakeFrame, CancellationToken token, Action resume)
        {
            if(token.IsCancellationRequested) return;

            if(!_byFrame.TryGetValue(wakeFrame, out List<Pending> list))
            {
                list = _spare.Count > 0 ? _spare.Pop() : new List<Pending>();
                _byFrame.Add(wakeFrame, list);
            }
            list.Add(new Pending {Token = token, Resume = resume});
        }

        public void Run(int frame)
        {
            if(!_byFrame.TryGetValue(frame, out List<Pending> due)) return;
            _byFrame.Remove(frame);

            for(int i=0; i<due.Count; i++)
            {
                if(!due[i].Token.IsCancellationRequested) due[i].Resume();
            }
            due.Clear();
            _spare.Push(due);
        }
    }
}