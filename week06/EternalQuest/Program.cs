using System;

// Exceeding Requirements:
// 1. Added a gamified level and rank title system in GoalManager (Novice Seeker,
//    Wayfinder, Seasoned Adventurer, Quest Master) that scales every 1,000 points.
// 2. Tracked total recorded events (_eventsRecorded) alongside _score and persisted
//    both values when saving and loading goal files.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}