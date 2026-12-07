using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private const int PointsPerLevel = 1000;

    private List<Goal> _goals;
    private int _score;
    private string[] _rankTitles =
    {
        "Novice Seeker",
        "Faithful Traveler",
        "Steady Pilgrim",
        "Valiant Servant",
        "Mighty Disciple",
        "Ninja Unicorn",
        "Legendary Saint"
    };

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalDetails();
            }
            else if (choice == "3")
            {
                SaveGoals();
            }
            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
            else if (choice != "6")
            {
                Console.WriteLine("Please choose an option from 1 to 6.");
            }
        }

        Console.WriteLine("Keep going on your Eternal Quest. Goodbye!");
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel();
        int pointsToNext = level * PointsPerLevel - _score;

        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {level} - {GetRankTitle(level)} ({pointsToNext} points to the next level)");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (a bad habit to avoid)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        if (type != "1" && type != "2" && type != "3" && type != "4")
        {
            Console.WriteLine("That is not a valid goal type.");
            return;
        }

        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");

        if (type == "4")
        {
            int penalty = ReadPositiveInt("How many points do you lose each time you do it? ");
            _goals.Add(new NegativeGoal(name, description, penalty));
            return;
        }

        int points = ReadPositiveInt("What is the amount of points associated with this goal? ");

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else
        {
            int target = ReadPositiveInt("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadPositiveInt("What is the bonus for accomplishing it that many times? ");
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet.");
            return;
        }

        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");
        string input = Console.ReadLine();

        if (!int.TryParse(input, out int index) || index < 1 || index > _goals.Count)
        {
            Console.WriteLine("That is not a valid goal.");
            return;
        }

        int oldLevel = GetLevel();
        int earned = _goals[index - 1].RecordEvent();
        _score += earned;

        if (earned > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {earned} points!");
        }
        else if (earned < 0)
        {
            Console.WriteLine($"You lost {-earned} points.");
        }

        Console.WriteLine($"You now have {_score} points.");

        int newLevel = GetLevel();
        if (newLevel > oldLevel)
        {
            Console.WriteLine();
            Console.WriteLine("*************************************");
            Console.WriteLine($"  LEVEL UP! You reached level {newLevel}!");
            Console.WriteLine($"  New rank: {GetRankTitle(newLevel)}");
            Console.WriteLine("*************************************");
        }
        else if (newLevel < oldLevel)
        {
            Console.WriteLine($"You dropped to level {newLevel}. You can climb back up!");
        }
    }

    public void SaveGoals()
    {
        string filename = ReadText("What is the filename for the goal file? ");

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Goals saved to {filename}.");
    }

    public void LoadGoals()
    {
        string filename = ReadText("What is the filename for the goal file? ");

        if (!File.Exists(filename))
        {
            Console.WriteLine($"The file {filename} was not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);

        _goals.Clear();
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            Goal goal = CreateGoalFromString(lines[i]);
            if (goal != null)
            {
                _goals.Add(goal);
            }
        }

        Console.WriteLine($"Loaded {_goals.Count} goals from {filename}.");
    }

    // Factory method: turns one saved line back into the right kind of goal.
    private Goal CreateGoalFromString(string line)
    {
        string[] typeAndData = line.Split(":", 2);
        if (typeAndData.Length < 2)
        {
            return null;
        }

        string type = typeAndData[0];
        string[] parts = typeAndData[1].Split("|");

        string name = parts[0];
        string description = parts[1];
        int points = int.Parse(parts[2]);

        if (type == "SimpleGoal")
        {
            return new SimpleGoal(name, description, points, bool.Parse(parts[3]));
        }
        else if (type == "EternalGoal")
        {
            return new EternalGoal(name, description, points);
        }
        else if (type == "ChecklistGoal")
        {
            int target = int.Parse(parts[3]);
            int bonus = int.Parse(parts[4]);
            int amountCompleted = int.Parse(parts[5]);
            return new ChecklistGoal(name, description, points, target, bonus, amountCompleted);
        }
        else if (type == "NegativeGoal")
        {
            return new NegativeGoal(name, description, points, int.Parse(parts[3]));
        }

        return null;
    }

    private int GetLevel()
    {
        if (_score < 0)
        {
            return 1;
        }

        return _score / PointsPerLevel + 1;
    }

    private string GetRankTitle(int level)
    {
        int index = Math.Min(level - 1, _rankTitles.Length - 1);
        return _rankTitles[index];
    }

    // The "|" character separates fields in the save file, so it is replaced
    // in user text to keep saving and loading safe.
    private string ReadText(string prompt)
    {
        string text = "";

        while (text == "")
        {
            Console.Write(prompt);
            text = Console.ReadLine().Replace("|", "/").Trim();
        }

        return text;
    }

    private int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a whole number greater than zero.");
        }
    }
}
