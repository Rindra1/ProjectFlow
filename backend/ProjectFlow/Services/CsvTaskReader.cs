using ProjectFlow.Interfaces;
using ProjectFlow.Models;
using System.Globalization;

namespace ProjectFlow.Services;

public class CsvTaskReader : ICsvTaskReader
{
    public async Task<List<PertTask>> ReadAsync(IFormFile file)
    {
        var tasks = new List<PertTask>();

        using var stream = file.OpenReadStream();
        using var reader = new StreamReader(stream);

        // Ignore l'en-tête
        await reader.ReadLineAsync();

        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();

            if (string.IsNullOrWhiteSpace(line))
                continue;

            var columns = line.Split(';');

            if (columns.Length < 4)
                continue;

            tasks.Add(new PertTask
            {
                TaskId = columns[0].Trim(),
                TaskName = columns[1].Trim(),
                Duration = int.Parse(columns[2].Trim(), CultureInfo.InvariantCulture),
                Predecessor = columns[3].Trim()
            });
        }
        return tasks;
    }
}
