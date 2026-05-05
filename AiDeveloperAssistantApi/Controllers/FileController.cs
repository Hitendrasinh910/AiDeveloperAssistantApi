using AiDeveloperAssistantApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiDeveloperAssistantApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IFileAnalyzeRepository _fileAnalyzeRepository;

        public FileController(IFileAnalyzeRepository fileAnalyzeRepository)
        {
            _fileAnalyzeRepository = fileAnalyzeRepository;
        }

        [HttpPost("analyze-project")]
        [RequestSizeLimit(20_000_000)]
        public async Task<IActionResult> AnalyzeProject(List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
                return BadRequest("Please upload at least one file.");

            var result = await _fileAnalyzeRepository.AnalyzeProjectAsync(files);
            return Ok(result);
        }
    }
}
