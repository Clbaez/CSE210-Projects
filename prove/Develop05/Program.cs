using System.IO;

class Program
{
    static void Main(string[] args)
    {
        List<Goal> goals = new List<Goal>();

        int points = 0;

        bool quit = false;
        while (quit == false)
        {
            Console.WriteLine($"\nYou have {points} points.");

            Console.WriteLine("""

            Menu Options:
            1. Create New Goal
            2. List Goals
            3. Save Goals
            4. Load Goals
            5. Record Event
            6. Quit

            """);

            Console.Write("Select a choice from the menu: ");

            int responseInt = 0;
            bool moveOn = false;
            while (moveOn == false)
            {
                string response = Console.ReadLine();
                bool success = int.TryParse(response, out responseInt);
                if (success == true)
                {
                    moveOn = true;
                }
                else
                {
                    Console.WriteLine("\nInvalid choice.");
                    Console.Write("Select a choice from the menu: ");
                }
            }

            if (responseInt == 1)
            // Create New Goal
            {
                int responseInt2 = 0;
                bool moveOn2 = false;
                while (moveOn2 == false)
                {
                    Console.WriteLine("""
                    
                    The types of Goals are:
                    1. Simple Goal
                    2. Eternal Goal
                    3. Checklist Goal
                    """);
                    Console.Write("Which type of goal would you like to create? ");
                    string response = Console.ReadLine();
                    bool success = int.TryParse(response, out responseInt2);
                    if (success == true)
                    {
                        moveOn2 = true;
                    }
                    else
                    {
                        Console.WriteLine("\nInvalid choice.");
                        Console.Write("Which type of goal would you like to create? ");
                    }
                }

                if (responseInt2 == 1)
                // Simple Goal
                {
                    Console.Write("What is the name of your goal? ");
                    string goalName = Console.ReadLine();
                    Console.Write("What is a short description of it? ");
                    string description = Console.ReadLine();
                    Console.Write("How many points will be associated with this goal? ");
                    string goalPointString = Console.ReadLine();

                    int goalPoints = 0;
                    bool moveOn3 = false;
                    while (moveOn3 == false)
                    {
                        bool success = int.TryParse(goalPointString, out goalPoints);
                        if (success == true)
                        {
                            moveOn3 = true;
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid point value.");
                            Console.Write("How many points will be associated with this goal? ");
                            goalPointString = Console.ReadLine();
                        }
                    }
                    SimpleGoal simpleGoal = new SimpleGoal(goalName, description, goalPoints, false);
                    goals.Add(simpleGoal);
                }
                else if (responseInt2 == 2)
                // Eteral Goal
                {
                    Console.Write("What is the name of your goal? ");
                    string goalName = Console.ReadLine();
                    Console.Write("What is a short description of it? ");
                    string description = Console.ReadLine();
                    Console.Write("How many points will be associated with this goal? ");
                    string goalPointString = Console.ReadLine();

                    int goalPoints = 0;
                    bool moveOn3 = false;
                    while (moveOn3 == false)
                    {
                        bool success = int.TryParse(goalPointString, out goalPoints);
                        if (success == true)
                        {
                            moveOn3 = true;
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid point value.");
                            Console.Write("How many points will be associated with this goal? ");
                            goalPointString = Console.ReadLine();
                        }
                    }
                    EternalGoal eternalGoal = new EternalGoal(goalName, description, goalPoints);
                    goals.Add(eternalGoal);
                }
                else if (responseInt2 == 3)
                // Checklist Goal
                {
                    Console.Write("What is the name of your goal? ");
                    string goalName = Console.ReadLine();
                    Console.Write("What is a short description of it? ");
                    string description = Console.ReadLine();
                    Console.Write("How many points will be associated with this goal? ");
                    string goalPointString = Console.ReadLine();

                    int goalPoints = 0;
                    bool moveOn3 = false;
                    while (moveOn3 == false)
                    {
                        bool success = int.TryParse(goalPointString, out goalPoints);
                        if (success == true)
                        {
                            moveOn3 = true;
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid point value.");
                            Console.Write("How many points will be associated with this goal? ");
                            goalPointString = Console.ReadLine();
                        }
                    }
                    Console.Write("How many times does this goal need to be completed for a bonus? ");
                    string requiredNumString = Console.ReadLine();

                    int requiredNum = 0;
                    moveOn3 = false;
                    while (moveOn3 == false)
                    {
                        bool success = int.TryParse(requiredNumString, out requiredNum);
                        if (success == true)
                        {
                            moveOn3 = true;
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid Value.");
                            Console.Write("How many times does this goal need to be completed for a bonus? ");
                            requiredNumString = Console.ReadLine();
                        }
                    }
                    Console.Write("How many bonus points will be awarded for completing the goal the required number of times? ");
                    string bonusPointString = Console.ReadLine();

                    int bonusPoints = 0;
                    moveOn3 = false;
                    while (moveOn3 == false)
                    {
                        bool success = int.TryParse(bonusPointString, out bonusPoints);
                        if (success == true)
                        {
                            moveOn3 = true;
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid point value.");
                            Console.Write("How many bonus points will be awarded for completing the goal the required number of times? ");
                            bonusPointString = Console.ReadLine();
                        }
                    }
                    ChecklistGoal checklistGoal = new ChecklistGoal(goalName, description, goalPoints, 0, requiredNum, bonusPoints);
                    goals.Add(checklistGoal);
                }
            }
            else if (responseInt == 2)
            // List Goals
            {
                Console.WriteLine("The goals are:");

                int goalIndex = 0;
                foreach (Goal goal in goals)
                {
                    goalIndex += 1;
                    Console.Write($"{goalIndex}. ");
                    goal.Display();
                    Console.WriteLine("");
                }
            }
            else if (responseInt == 3)
            // Save Goals
            {
                Console.Write("What is the name for the goal file? ");
                string file = Console.ReadLine();
                string filename = $"{file}.txt";

                using (StreamWriter outputFile = new StreamWriter(filename))
                {
                    outputFile.WriteLine($"{points}");
                    foreach (Goal goal in goals)
                    {
                        outputFile.WriteLine(goal.GetSaveString());
                    }
                }
            }
            else if (responseInt == 4)
            // Load Goals
            {
                goals.Clear();
                Console.Write("What is the name for the goal file? ");
                string file = Console.ReadLine();
                string filename = $"{file}.txt";

                string[] lines = System.IO.File.ReadAllLines(filename);
                string totalPointString = lines[0];
                points = int.Parse(totalPointString);
                foreach (string line in lines.Skip(1))
                {
                    string[] parts = line.Split(":");
                    string goalType = parts[0];
                    string goalData = parts[1];

                    string[] dataParts = parts[1].Split(",");
                    string title = dataParts[0];
                    string description = dataParts[1];
                    string pointString = dataParts[2];
                    int goalPoints = int.Parse(pointString);

                    if (goalType == "SimpleGoal")
                    {
                        string isCompletedString = dataParts[3];
                        bool isCompleted = bool.Parse(isCompletedString);
                        SimpleGoal simpleGoal = new SimpleGoal(title, description, goalPoints, isCompleted);
                        goals.Add(simpleGoal);
                    }
                    else if (goalType == "EternalGoal")
                    {
                        EternalGoal eternalGoal = new EternalGoal(title, description, goalPoints);
                        goals.Add(eternalGoal);
                    }
                    else if (goalType == "ChecklistGoal")
                    {
                        string completedString = dataParts[3];
                        int completed = int.Parse(completedString);
                        string requiredString = dataParts[4];
                        int required = int.Parse(requiredString);
                        string bonusPointString = dataParts[5];
                        int bonusPoints = int.Parse(bonusPointString);
                        ChecklistGoal checklistGoal = new ChecklistGoal(title, description, goalPoints, completed, required, bonusPoints);
                        goals.Add(checklistGoal);
                    }
                }
            }
            else if (responseInt == 5)
            // Record Event
            {
                Console.WriteLine("The goals are:");

                int goalIndex = 0;
                foreach (Goal goal in goals)
                {
                    goalIndex += 1;
                    Console.Write($"{goalIndex}. ");
                    goal.Display();
                    Console.WriteLine("");
                }

                Console.Write("Which goal did you accomplish? ");
                string response = Console.ReadLine();

                int responseInt3 = 0;
                bool moveOn4 = false;
                while (moveOn4 == false)
                {
                    bool success = int.TryParse(response, out responseInt3);
                    if (success == true && responseInt3 >= 1 && responseInt3 <= goals.Count)
                    {
                        moveOn4 = true;
                    }
                    else
                    {
                        Console.WriteLine("\nInvalid goal value.");
                        Console.Write("Which goal did you accomplish? ");
                        response = Console.ReadLine();
                    }
                }

                int goalChoice = responseInt3 - 1;
                int pointsEarned = goals[goalChoice].ApplyPoints();
                points += pointsEarned;

                Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
            }
            else if (responseInt == 6)
            // Quit
            {
                Console.WriteLine("Goodbye!");
                quit = true;
            }
        }
    }
}