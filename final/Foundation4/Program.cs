using System;

class Program
{
    static void Main(string[] args)
    {
        Running running = new Running("Dec 16 2026", 30, "Running", 3);
        Cycling cycling = new Cycling("Dec 16 2026", 30, "Cycling", 10);
        Swimming swimming = new Swimming("Dec 16 2026", 30, "Swimming", 15);

        List<Activity> activities = new List<Activity>();
        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}