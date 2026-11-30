using System;

public class BreathingActivity : Activity
{
    public BreathingActivity(string name, string description, int duration)
        : base(name, description, duration)
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        bool breatheIn = true;

        while (DateTime.Now < endTime)
        {
            int remainingSeconds = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            if (remainingSeconds <= 0)
            {
                break;
            }

            Console.WriteLine();
            if (breatheIn)
            {
                Console.Write("Breathe in...");
                int secondsToCount = Math.Min(4, remainingSeconds);
                ShowCountDown(secondsToCount);
            }
            else
            {
                Console.Write("Now breathe out...");
                int secondsToCount = Math.Min(6, remainingSeconds);
                ShowCountDown(secondsToCount);
            }
            Console.WriteLine();
            breatheIn = !breatheIn;
        }

        DisplayEndingMessage();
    }
}