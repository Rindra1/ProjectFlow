using ProjectFlow.Interfaces;
using ProjectFlow.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProjectFlow.Services;

public class ProjectService : IProjectService
{
    private readonly ICsvTaskReader csvTaskReader;
    private readonly IPertCalculator pertCalculator;
    private readonly IScheduleService scheduleService;

    public ProjectService(ICsvTaskReader csvTaskReader, IPertCalculator pertCalculator, IScheduleService scheduleService)
    {
        this.csvTaskReader = csvTaskReader;
        this.pertCalculator = pertCalculator;
        this.scheduleService = scheduleService;
    }

    public async Task<List<ProjectTask>> LoadProject(IFormFile file)
    {
        List<ProjectTask> projects = new();
        var tasks = await csvTaskReader.ReadAsync(file);
        Console.WriteLine("tasks");
        foreach(var t in tasks)
        {
            Console.WriteLine($"{t.TaskId} {t.TaskName} {t.Duration} {t.Predecessor}");
        }
        var details = await BuildDetails(tasks);
        Console.WriteLine("details");
        foreach (var t in details)
        {
            Console.WriteLine($"{t.TaskId} {t.TaskName} {t.Duration} {t.Predecessor}");
        }
        var earliestDates = pertCalculator.CalculateEarliestDates(details);
        Console.WriteLine("earliestdates");
        foreach (var t in earliestDates)
        {
            Console.WriteLine($"{t.TaskId} {t.TaskName} {t.Duration} {t.Predecessor}");
        }
        var latestDates = pertCalculator.CalculateLatestDates(details,earliestDates);
        Console.WriteLine("latestdates");
        foreach (var t in latestDates)
        {
            Console.WriteLine($"{t.TaskId} {t.TaskName} {t.Duration} {t.Predecessor}");
        }
        var totalFloat = pertCalculator.CalculateTotalFloat(details, latestDates, earliestDates);
        Console.WriteLine("totalfloat");
        foreach (var t in totalFloat)
        {
            Console.WriteLine($"{t.TaskId} {t.TaskName} {t.Duration} {t.Predecessor}");
        }
        var freeFloat = pertCalculator.CalculateFreeFloat(details, earliestDates, totalFloat, latestDates);
        Console.WriteLine("freefloat");
        foreach (var t in freeFloat)
        {
            Console.WriteLine($"{t.TaskId} {t.TaskName} {t.Duration} {t.Predecessor}");
        }

        foreach (var detail in tasks)
        {
            var earliest = earliestDates.First(x => x.TaskId == detail.TaskId).Duration;
            var latest = latestDates.First(x => x.TaskId == detail.TaskId).Duration;
            var total = totalFloat.First(x => x.TaskId == detail.TaskId).Duration;
            var free = freeFloat.First(x => x.TaskId == detail.TaskId).Duration;
            Console.WriteLine();
            projects.Add(new ProjectTask
            {
                TaskCode = detail.TaskId,
                Description = detail.TaskName,
                Duration = detail.Duration,
                Predecessors = detail.Predecessor,
                EarlyFinish = earliest,
                LateFinish = latest,
                TotalFloat = total,
                FreeFloat = free
            });
        }

        return projects;

    }

    private async Task<List<PertTask>> BuildDetails(List<PertTask> tasks)
    {
        List<PertTask> lst = new List<PertTask>();
        string[] split;
        foreach (var l in tasks)
        {
            if (l.Predecessor.Contains(","))
            {
                split = l.Predecessor.Split(',');
                for (int i = 0; i < split.Count(); i++)
                {
                    lst.Add(new PertTask
                    {
                        TaskId = l.TaskId,
                        Predecessor = split[i],
                        Duration = l.Duration,
                        TaskName = l.TaskName
                    });
                }
            }
            else
            {
                lst.Add(new PertTask
                {
                    TaskId = l.TaskId,
                    Predecessor = l.Predecessor,
                    Duration = l.Duration,
                    TaskName = l.TaskName
                });
            }
        }
        return lst;
    }
}
