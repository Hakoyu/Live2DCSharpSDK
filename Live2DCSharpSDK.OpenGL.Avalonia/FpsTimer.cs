using System;
using System.Threading;
using Avalonia.OpenGL.Controls;
using Avalonia.Threading;

namespace Live2DCSharpSDK.Avalonia;

public class FpsTimer
{
    private readonly OpenGlControlBase _render;
    private readonly Timer _timer;

    public int Fps { get; set; } = 60;
    public Action<int>? FpsTick { private get; init; }
    public bool Pause { get; set; }
    public int NowFps => Volatile.Read(ref _nowFps);

    private int _time;
    private int _nowFps;
    private int _renderPending;
    private volatile bool _run;

    public FpsTimer(OpenGlControlBase render)
    {
        _render = render;
        _run = true;
        _time = Math.Max(1, (int)(1000.0 / Math.Max(1, Fps)));
        _timer = new(Tick);
        _timer.Change(0, 1000);
        new Thread(() =>
        {
            while (_run)
            {
                if (Pause)
                {
                    Thread.Sleep(100);
                    continue;
                }

                if (Interlocked.Exchange(ref _renderPending, 1) == 0)
                {
                    Dispatcher.UIThread.Post(() =>
                    {
                        try
                        {
                            _render.RequestNextFrameRendering();
                        }
                        finally
                        {
                            Interlocked.Exchange(ref _renderPending, 0);
                        }
                    });
                    Interlocked.Increment(ref _nowFps);
                }

                Thread.Sleep(Volatile.Read(ref _time));
            }
        })
        {
            Name = "Live2D_Avalonia_Render_Timer",
            IsBackground = true,
        }.Start();
    }

    private void Tick(object? state)
    {
        int currentFps = Interlocked.Exchange(ref _nowFps, 0);
        int targetFps = Math.Max(1, Fps);
        int currentDelay = Volatile.Read(ref _time);

        if (Pause is false && currentFps != targetFps)
        {
            if (currentFps > targetFps)
            {
                Volatile.Write(ref _time, currentDelay + 1);
            }
            else if (currentDelay > 1)
            {
                Volatile.Write(ref _time, currentDelay - 1);
            }
        }

        FpsTick?.Invoke(currentFps);
    }

    public void Close()
    {
        _run = false;
        _timer.Dispose();
    }
}
