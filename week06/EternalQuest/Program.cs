///THIS ARE WHAT I ADDED:
/// 1. NegativeGoal Class: Added a fourth derived goal type that allows user to track bad habits
///  they want to break, deducting points from their score when recorded.
/// 2. Leveling & Title System: User level up every 1,000 points and unlock new titles 
///   from "Apprentice Seeker" to "Legendary Ninja Unicorn", with celebration message on level-up.

using System;
// <summary>
class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}