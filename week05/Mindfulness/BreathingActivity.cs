using System;
public class BreathingActivity : Activity
{
    public BreathingActivity() : base(
        "BreathingActivity",
        "This activity will help you relax by walking you through breathing in and out slowly. clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();
        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("\n\nBreathe in...");
            ShowCountDown(4);

            if (DateTime.Now >= endTime) break;

            Console.Write("\nNow breath out...");
            ShowCountDown(5);
        }

        Console.WriteLine();
        DisplayEndingMessage();
    }
}

