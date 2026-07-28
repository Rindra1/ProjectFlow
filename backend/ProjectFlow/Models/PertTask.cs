namespace ProjectFlow.Models;
public class PertTask
{
    public string TaskId { get; set; }

    public string TaskName { get; set; }

    public string Predecessor { get; set; }

    public int Duration { get; set; }
}
