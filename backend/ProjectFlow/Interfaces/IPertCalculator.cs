using ProjectFlow.Models;

namespace ProjectFlow.Interfaces;
public interface IPertCalculator
{
    List<PertTask> CalculateEarliestDates(List<PertTask> tasks);

    List<PertTask> CalculateLatestDates(List<PertTask> tasks, List<PertTask> earliestDates);

    List<PertTask> CalculateTotalFloat(List<PertTask> tasks, List<PertTask> latestDates, List<PertTask> earliestDates);

    List<PertTask> CalculateFreeFloat(List<PertTask> tasks, List<PertTask> earliestDates, List<PertTask> totalFloat, List<PertTask> latestDates);
}
