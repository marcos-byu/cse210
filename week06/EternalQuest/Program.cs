using System;

// Exceeding requirements:
// 1. Levels and ranks: every 1000 points the user levels up and gets a new
//    rank title (from "Novice Seeker" up to "Ninja Unicorn" and "Legendary
//    Saint"). The current level and the points needed for the next level are
//    shown above the menu, and a LEVEL UP message celebrates each new level.
// 2. Negative goals: a new goal type (NegativeGoal) for bad habits. Each time
//    the user records one, they lose points, and the goal tracks how many
//    times they slipped.
// 3. Completed simple and checklist goals can't be recorded again to farm
//    points, and the user gets a message explaining why.
// 4. Input validation: numbers, menu choices and goal numbers are checked, and
//    loading a file that doesn't exist shows a message instead of crashing.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
