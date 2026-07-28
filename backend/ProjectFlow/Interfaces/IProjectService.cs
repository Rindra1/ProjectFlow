using ProjectFlow.Models;

namespace ProjectFlow.Interfaces;
public interface IProjectService
{
    Task<List<ProjectTask>> LoadProject(IFormFile file); 
}
