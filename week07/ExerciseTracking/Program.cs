using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        activities.Add(new Running(new DateTime(2022, 11, 3), 30, 4.8));
        activities.Add(new Running(new DateTime(2022, 11, 4), 25, 4.0));
        activities.Add(new Cycling(new DateTime(2022, 11, 3), 45, 20.0));
        activities.Add(new Cycling(new DateTime(2022, 11, 5), 60, 25.5));
        activities.Add(new Swimming(new DateTime(2022, 11, 3), 30, 20));
        activities.Add(new Swimming(new DateTime(2022, 11, 6), 40, 30));

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}