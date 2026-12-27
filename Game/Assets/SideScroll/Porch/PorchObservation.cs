using System;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Hourmorrow.Porch
{
    /// <summary>Wall-clock test. No simulated clock, fake resource counters or injected input.</summary>
    sealed class PorchObservation
    {
        readonly Stopwatch watch = Stopwatch.StartNew();
        readonly PorchRoom room;
        readonly Vector2 start;
        readonly long firstStep;
        float min = float.MaxValue, max = float.MinValue, last;
        int trend, reversals, frames;
        double reportAt;
        double lastTurn;
        double slowest;

        public PorchObservation(PorchRoom room)
        {
            this.room = room;
            start = room.Motor.Feet;
            firstStep = room.Steps;
            last = room.dish.bounds.center.x;
            Debug.Log($"[T08] start={DateTime.UtcNow:O} scale={Time.timeScale} captureRate={Time.captureFramerate}");
        }

        public bool Sample()
        {
            var t = watch.Elapsed.TotalSeconds;
            frames++;
            float x = room.dish.bounds.center.x;
            min = Mathf.Min(min,x);
            max = Mathf.Max(max,x);
            int sign = x > last ? 1 : x < last ? -1 : 0;
            if (sign != 0 && sign != trend)
            {
                if (trend != 0)
                {
                    if (reversals > 0) slowest = Math.Max(slowest, t - lastTurn);
                    lastTurn = t;
                    reversals++;
                }
                trend = sign;
            }
            last = x;
            var motor = room.Motor;
            if (room.Attempts != 1 || motor.StandingOn != Support.Left || motor.Arrived ||
                motor.Charge > 0 || (motor.Feet - start).sqrMagnitude > .000001f)
                throw new InvalidOperationException("Player left the observation point.");
            if (Time.timeScale != 1 || Time.captureFramerate != 0)
                throw new InvalidOperationException("Clock was modified.");
            var seconds = (room.Steps - firstStep) * PorchMotor.StepTime;
            bool done = t >= 185 && seconds > 180;
            if (t >= reportAt || done)
            {
                Debug.Log(FormattableString.Invariant($"[T08] elapsed={t:F3}s simulation={seconds:F3}s frames={frames} feet={motor.Feet:F3} dishX={x:F4} range=[{min:F4},{max:F4}] turns={reversals} longestHalfCycle={slowest:F3}s retries={room.Attempts-1}"));
                reportAt += 30;
            }
            if (t > 225 || t - lastTurn > room.period)
                throw new InvalidOperationException("Platform or simulation stopped.");
            if (!done) return false;
            if (reversals < 74 || max-min < 1.63f || slowest > room.period * .75)
                throw new InvalidOperationException("Insufficient platform travel.");
            Debug.Log($"[T08] end={DateTime.UtcNow:O} Resource system and wheel are not installed.");
            return true;
        }
    }
}
