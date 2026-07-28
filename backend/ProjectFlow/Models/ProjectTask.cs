namespace ProjectFlow.Models;
public class ProjectTask
{
    public string TaskCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Predecessors { get; set; } = string.Empty;

    public double Duration { get; set; }

    public double EarlyFinish { get; set; }

    public double LateFinish { get; set; }

    public double TotalFloat { get; set; }

    public double FreeFloat { get; set; }
}
