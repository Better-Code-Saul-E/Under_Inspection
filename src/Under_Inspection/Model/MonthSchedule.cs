using System;

namespace Under_Inspection.Models;

public static class MonthSchedule
{
    public static ScheduledMonth[] Create(DateOnly firstInspectionDate, int monthCount, int seed)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(monthCount);

        Random random = new Random(seed);
        ScheduledMonth[] months = new ScheduledMonth[monthCount];
        int monthOffset = 0;

        for (int index = 0; index < months.Length; index++)
        {
            if (index > 0)
            {
                monthOffset += random.Next(1, 4);
            }

            months[index] = new ScheduledMonth(
                firstInspectionDate.AddMonths(monthOffset),
                random.Next());
        }

        return months;
    }
}