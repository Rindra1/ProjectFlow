using ProjectFlow.Models;

namespace ProjectFlow.Interfaces;
public interface ICsvTaskReader
{
    Task<List<PertTask>> ReadAsync(IFormFile file);
}
