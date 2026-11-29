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
            Console.WriteLine();
            if (breatheIn)
            {
                Console.Write("Breathe in...");
                ShowCountDown(4);
            }
            else
            {
                Console.Write("Now breathe out...");
                ShowCountDown(6);
            }
            Console.WriteLine();
            breatheIn = !breatheIn;
        }

        DisplayEndingMessage();
    }
}