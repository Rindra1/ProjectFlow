namespace ProjectFlow.Models;
public class TaskSchedule
{
    public string Task { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Predecessors { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public DateTime FreeFloatDate { get; set; }
}
