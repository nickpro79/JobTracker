using JobTracker.API.Interfaces;
using JobTracker.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        private readonly IJobService _jobService;

        public JobController(IJobService jobService)
        {
            _jobService = jobService;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        [HttpGet]
        public async Task<IActionResult> GetJobs() => Ok(await _jobService.GetJobs(GetUserId()));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetJob(int id)
        {
            var job = await _jobService.GetJobById(id, GetUserId());
            if (job == null) return NotFound();
            return Ok(job);
        }

        [HttpPost]
        public async Task<IActionResult> CreateJob(JobApplication job)
        {
            job.UserId = GetUserId();
            var created = await _jobService.CreateJob(job);
            return Ok(created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateJob(int id, JobApplication job)
        {
            job.Id = id;
            job.UserId = GetUserId();
            var updated = await _jobService.UpdateJob(job);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var deleted = await _jobService.DeleteJob(id, GetUserId());
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
