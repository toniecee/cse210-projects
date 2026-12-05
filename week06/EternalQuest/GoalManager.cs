using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    private int _eventsRecorded;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
        _eventsRecorded = 0;
    }

    public void Start()
    {
        string choice = "";
        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = (Console.ReadLine() ?? "").Trim();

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
            else if (choice == "6")
            {
                Console.WriteLine("Goodbye! Keep progressing on your Eternal Quest.");
            }
            else
            {
                Console.WriteLine("Please enter a valid menu option (1-6).");
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = (_score / 1000) + 1;
        string rankTitle = GetRankTitle(level);
        Console.WriteLine($"You have {_score} points. | Level {level} ({rankTitle}) | Events logged: {_eventsRecorded}");
    }

    private string GetRankTitle(int level)
    {
        if (level >= 5) return "Quest Master";
        if (level >= 3) return "Seasoned Adventurer";
        if (level >= 2) return "Wayfinder";
        return "Novice Seeker";
    }

    public void ListGoalNames()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals created yet.");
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
        Console.Write("Which type of goal would you like to create? ");
        string typeChoice = (Console.ReadLine() ?? "").Trim();

        Console.Write("What is the name of your goal? ");
        string name = (Console.ReadLine() ?? "").Trim();

        Console.Write("What is a short description of it? ");
        string description = (Console.ReadLine() ?? "").Trim();

        int points = ReadInt("What is the amount of points associated with this goal? ");

        if (typeChoice == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
            Console.WriteLine("Simple goal created.");
        }
        else if (typeChoice == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
            Console.WriteLine("Eternal goal created.");
        }
        else if (typeChoice == "3")
        {
            int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadInt("What is the bonus for accomplishing it that many times? ");
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
            Console.WriteLine("Checklist goal created.");
        }
        else
        {
            Console.WriteLine("Invalid goal type selected.");
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal before recording an event.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();
        int goalNumber = ReadInt("Which goal did you accomplish? ");

        if (goalNumber < 1 || goalNumber > _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        Goal selectedGoal = _goals[goalNumber - 1];
        int earnedPoints = selectedGoal.RecordEvent();
        _score += earnedPoints;
        _eventsRecorded++;

        Console.WriteLine($"Congratulations! You have earned {earnedPoints} points!");
        Console.WriteLine($"You now have {_score} points.");
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(filename))
        {
            filename = "goals.txt";
        }

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            outputFile.WriteLine(_eventsRecorded);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Saved {_goals.Count} goals and score {_score} to {filename}.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrWhiteSpace(filename) || !File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("The selected file is empty.");
            return;
        }

        _goals.Clear();
        _score = int.Parse(lines[0]);
        _eventsRecorded = 0;

        int startIndex = 1;
        if (lines.Length > 1 && int.TryParse(lines[1], out int savedEvents))
        {
            _eventsRecorded = savedEvents;
            startIndex = 2;
        }

        for (int i = startIndex; i < lines.Length; i++)
        {
            Goal loadedGoal = Goal.FromStringRepresentation(lines[i]);
            if (loadedGoal != null)
            {
                _goals.Add(loadedGoal);
            }
        }

        Console.WriteLine($"Loaded {_goals.Count} goals from {filename}.");
    }

    private int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out int value))
            {
                return value;
            }
            Console.WriteLine("Please enter a valid whole number.");
        }
    }
}