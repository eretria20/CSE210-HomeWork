using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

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
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1": CreateGoal(); break;
                case "2": ListGoalDetails(); break;
                case "3": SaveGoals(); break;
                case "4": LoadGoals(); break;
                case "5": RecordEvent(); break;
                case "6": Console.WriteLine("Goodbye!"); break;
                default: Console.WriteLine("Invalid option. please try again."); break;
            }
        }
    }

    private void DisplayPlayerInfo()
    {
        int level = (_score / 1000) + 1;
        string title = GetLevelTitle(level);
        Console.WriteLine($"\n===========================================================");
        Console.WriteLine($"You have {_score} points. | Level {level}: {title}");
        Console.WriteLine($"==============================================================");
    }

    private string GetLevelTitle(int level)
    {
        if (level == 1) return "Apprentice Seeker";
        if (level == 2) return "Adapt";
        if (level == 3) return "Master";
        if (level == 4) return "Grand Master";
        return "Legendary Ninja Unicorn";
    }

    private void ListGoalDetails()
    {
        Console.WriteLine("\nThe goals are:");
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }
        
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void CreateGoal()
    {
        Console.WriteLine("\nThe types of Goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.WriteLine("4. Negative Goal (Lose points for bab habits)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        if (type != "1" && type != "2" && type != "3" && type != "4")
        {
            Console.WriteLine("Invalid goal type. Returning to main menu.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");
        int points = GetValidInt("What is the amount of points associated with this goal? ");

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
             _goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            int target = GetValidInt("How many times does this goal need to be accomplished for bonus? ");
            int bonus = GetValidInt("What is the bonus for accomplishing it that many times? ");

            _goals.Add(new ChecklistGoal(name, description, points, target,bonus));
        }
        else if (type == "4")
        {
            _goals.Add(new NegativeGoal(name, description, points));
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
        } 
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nYou have no goals to record yet!");
            return;
        }

        Console.WriteLine("\nThe goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }

        int choice = GetValidInt("Which goal did you accomplish? ");
        int index = choice - 1;

        if (index >= 0 && index <_goals.Count)
        {
            int oldLevel = (_score / 1000) + 1;
            int pointsEarned = _goals[index].RecordEvent();
            _score += pointsEarned;

            if (pointsEarned >= 0)
            {
                Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
            }
            else
            {
                Console.WriteLine($"Oh no! You lost {Math.Abs(pointsEarned)} points.");
            }

            int newLevel = (_score / 1000) + 1;
            if (newLevel > oldLevel)
            {
                Console.WriteLine($"*** LEVEL UP! You are now Level {newLevel}: {GetLevelTitle(newLevel)}! ***");
            }
        }
        else
        {
            Console.WriteLine("Invalid selection. That goal number does not exist.");
        }
    }

    private void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputfile = new StreamWriter(filename))
        {
            outputfile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputfile.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Goals saved successfully.");
    }

    private void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _goals.Clear();
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(':');
            string type = parts [0];
            string[] data = parts[1].Split('|');

            if (type == "SimpleGoal")
            {
                _goals.Add(new SimpleGoal(data[0], data[1], int.Parse(data[2]), bool.Parse(data[3])));
            }
            else if (type == "EternalGoal")
            {
                _goals.Add(new EternalGoal(data[0], data[1], int.Parse(data[2])));
            }
            else if (type == "ChecklistGoal")
            {
                _goals.Add(new ChecklistGoal(data[0], data[1], int.Parse(data[2]), int.Parse(data[4]), int.Parse(data[3]), int.Parse(data[5])));
            }
            else if (type == "NegativeGoal")
            {
                _goals.Add(new NegativeGoal(data[0], data[1], int.Parse(data[2])));
            }
        }
        Console.WriteLine("Goals loaded successfully.");
    }

    private int GetValidInt(string prompt)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            
            if (int.TryParse(input, out value))
            {
                return value;
            }
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
    }
}