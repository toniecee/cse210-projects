using System;
using System.Collections.Generic;

// Exceeding Requirements:
// 1. Both ReflectingActivity and ListingActivity track unused prompts/questions per session
//    so items are not repeated until all options in the pool have been shown.
// 2. Program.cs tracks and displays a session summary count of completed activities upon quitting.

class Program
{
    static void Main(string[] args)
    {
        Dictionary<string, int> activityCounts = new Dictionary<string, int>
        {
            { "Breathing", 0 },
            { "Reflecting", 0 },
            { "Listing", 0 }
        };

        string choice = "";
        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = (Console.ReadLine() ?? "").Trim();

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity(
                    "Breathing",
                    "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.",
                    30
                );
                breathing.Run();
                activityCounts["Breathing"]++;
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity(
                    "Reflecting",
                    "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.",
                    45
                );
                reflecting.Run();
                activityCounts["Reflecting"]++;
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity(
                    "Listing",
                    "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.",
                    45
                );
                listing.Run();
                activityCounts["Listing"]++;
            }
            else if (choice == "4")
            {
                Console.WriteLine();
                Console.WriteLine("Session Summary:");
                Console.WriteLine($"  Breathing sessions completed: {activityCounts["Breathing"]}");
                Console.WriteLine($"  Reflecting sessions completed: {activityCounts["Reflecting"]}");
                Console.WriteLine($"  Listing sessions completed: {activityCounts["Listing"]}");
                Console.WriteLine("Thank you for practicing mindfulness. Goodbye!");
            }
        }
    }
}