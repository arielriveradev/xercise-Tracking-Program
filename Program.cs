using System;
using System.Collections.Generic;

class Programñ
{
    static void Main(string [] args)
    {
        List<Activity> activities = new List<Activity>();

        activities.Add(new Running("2025-10-01", 30, 5.0)); // 5 km in 30 minutes
        activities.Add(new cycling("2025-10-02", 60, 20.0)); // 20 km/h for 60 minutes
        activities.Add(new swimming("2025-10-03", 45, 20)); // 20 laps in 45 minutes

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
       
    }
}