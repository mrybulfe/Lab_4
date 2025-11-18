using System;

namespace Lab_2
{
    public class CountdownTimer
    {
        private double currentTime;
        private double targetTime;

        public CountdownTimer(double targetTime)
        {
            this.targetTime = targetTime;
            this.currentTime = 0;
        }

        public void Update(double delta)
        {
            if (currentTime < targetTime)
            {
                currentTime += delta;
                if (currentTime > targetTime)
                    currentTime = targetTime;
            }
        }

        public double GetTime()
        {
            return currentTime;
        }

        public bool IsFinished()
        {
            return currentTime >= targetTime;
        }

        public void Reset()
        {
            currentTime = 0;
        }

        public void SetTargetTime(double newTargetTime)
        {
            targetTime = newTargetTime;
        }

        public double GetRemainingTime()
        {
            return targetTime - currentTime;
        }
    }
}