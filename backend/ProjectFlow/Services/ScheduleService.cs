using ProjectFlow.Interfaces;
using ProjectFlow.Models;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProjectFlow.Services;

public class ScheduleService : IScheduleService
{
    public async Task<DateTime> CalculateEndDate(int duration, bool excludeSaturday, bool excludeSunday, DateTime startDate)
    {
        DayOfWeek saturday = new DayOfWeek();
        DayOfWeek sunday = new DayOfWeek();

        sunday = DayOfWeek.Sunday;
        saturday = DayOfWeek.Saturday;
        int nbr = 0;
        while (nbr < duration)
        {
            if ((excludeSaturday && startDate.DayOfWeek == saturday) || (excludeSunday && startDate.DayOfWeek == sunday))
            {
                startDate = startDate.AddDays(1);
            }
            else
            {
                nbr++;
                if (nbr == duration)
                {
                    break;
                }
                else
                {
                    startDate = startDate.AddDays(1);
                }
            }

        }
        return startDate;
    }

    public async Task<List<TaskSchedule>> CalculateSchedule(List<ProjectTask> network, DateTime projectStart, bool excludeSaturday, bool excludeSunday)
    {
        List<TaskSchedule> liste = new List<TaskSchedule>();

        foreach (var r in network)
        {
            if (r.EarlyFinish - r.Duration == 0)
            {
                var date = await CalculateEndDate(Convert.ToInt32(r.EarlyFinish), excludeSaturday, excludeSunday, projectStart);
                var libre = await CalculateEndDate(Convert.ToInt32(r.EarlyFinish - r.FreeFloat), excludeSaturday, excludeSunday, date);
                liste.Add(new TaskSchedule
                {
                    Task = r.TaskCode,
                    Predecessors = r.Predecessors,
                    StartDate = Convert.ToDateTime(projectStart.ToShortDateString()),
                    EndDate = Convert.ToDateTime(date.ToShortDateString()),
                    FreeFloatDate = Convert.ToDateTime(libre.ToShortDateString())
                });
            }
            else
            {
                int val = Convert.ToInt32(r.EarlyFinish - r.Duration);
                var deb = await CalculateEndDate(val, excludeSaturday, excludeSunday, projectStart.AddDays(1));
                var date = await CalculateEndDate(Convert.ToInt32(r.Duration), excludeSaturday, excludeSunday, deb);
                var libre = await CalculateEndDate(Convert.ToInt32(r.FreeFloat), excludeSaturday, excludeSunday, date);
                liste.Add(new TaskSchedule
                {
                    Task = r.TaskCode,
                    Predecessors = r.Predecessors,
                    StartDate =  Convert.ToDateTime(deb.ToShortDateString()),
                    EndDate = Convert.ToDateTime(date.ToShortDateString()),
                    FreeFloatDate =  Convert.ToDateTime(libre.ToShortDateString())
                });
            }
        }
        return liste;
    }

    public async Task<List<TaskSchedule>> GetTimeline(List<TaskSchedule> schedule)
    {
        List<TaskSchedule> listeDate = new List<TaskSchedule>();

        listeDate.Add(new TaskSchedule
        {
            StartDate = schedule.First().StartDate,
            Task = schedule.First().Task
        });
        foreach (var l in schedule)
        {
            var tmp = listeDate.Exists(x => Convert.ToDateTime(x) == Convert.ToDateTime(l.StartDate));
            if (tmp == false)
            {
                listeDate.Add(new TaskSchedule
                {
                    StartDate = l.StartDate,
                    Task = l.Task
                });
            }
        }
        foreach (var l in schedule)
        {
            var tmp = listeDate.Exists(x => Convert.ToDateTime(x) == Convert.ToDateTime(l.EndDate));
            if (tmp == false)
            {
                listeDate.Add(new TaskSchedule
                {
                    StartDate = l.EndDate,
                    Task = l.Task
                });
            }

        }
        foreach (var l in schedule)
        {
            var tmp = listeDate.Exists(x => Convert.ToDateTime(x) == Convert.ToDateTime(l.FreeFloatDate));
            if (tmp == false)
            {
                listeDate.Add(new TaskSchedule
                {
                    StartDate = l.FreeFloatDate,
                    Task = l.Task
                });
            }
        }
        return listeDate.OrderBy(x => Convert.ToDateTime(x)).ToList();
    }
}
