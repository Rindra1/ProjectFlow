using ProjectFlow.Models;

namespace ProjectFlow.Interfaces;
public interface IScheduleService
{
    Task<List<TaskSchedule>> CalculateSchedule(
       List<ProjectTask> network,
       DateTime projectStart,
       bool excludeSaturday,
       bool excludeSunday);

     Task<DateTime> CalculateEndDate(
        int duration,
        bool excludeSaturday,
        bool excludeSunday,
        DateTime startDate);

    Task<List<TaskSchedule>> GetTimeline(
        List<TaskSchedule> schedule);
}
