using Microsoft.AspNetCore.Mvc;
using ProjectFlow.Interfaces;
using ProjectFlow.Models;
using ProjectFlow.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProjectFlow.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectFlowController : ControllerBase
    {
        private readonly IProjectService _projectService;
        public ProjectFlowController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        // GET: api/<ProjectFlowController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ProjectFlowController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ProjectFlowController>
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<List<ProjectTask>>> PostAsync(IFormFile formFile)
        {
            if (formFile == null || formFile.Length == 0)
                return BadRequest("Aucun fichier reçu.");

            var result = await _projectService.LoadProject(formFile);
            return Ok(result);
        }

        // PUT api/<ProjectFlowController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ProjectFlowController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
