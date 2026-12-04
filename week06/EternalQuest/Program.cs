// Exceeds Core Requirements:
// 1. Leveling System - Player levels up every 1000 points and earns a title
//    (Level 1 Novice, Level 2 Apprentice, Level 3 Warrior, Level 4 Master,
//     Level 5 Champion, Level 6+ Ninja Unicorn). A celebration message shows on level up.
//    Implemented in GoalManager.DisplayPlayerInfo() and GoalManager.RecordEvent().
// 2. NegativeGoal (NegativeGoal.cs) - For bad habits. Recording it SUBTRACTS points
//    instead of adding them, and it can never be marked complete.
// 3. ProgressGoal (ProgressGoal.cs) - For large goals. The user enters how much
//    progress they made (e.g. 5 km), earns points per unit, and gets a bonus on completion.
// 4. Streak Bonus - EternalGoal gives +25 bonus every 5th recording.
// All of these use the same inheritance + polymorphism as the core goals.

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager goalManager = new GoalManager();
        goalManager.Start();
    }
}