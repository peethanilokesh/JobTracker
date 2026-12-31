using JobTracker.Api.Application;
using JobTracker.Api.Domain;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Api.Controllers;

[ApiController]
[Route("api/job-applications")]
public class JobApplicationsController(JobService service) : ControllerBase
{
    [HttpGet]
    public Task<List<JobApplication>> List(CancellationToken ct) => service.ListAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<JobApplication>> Get(int id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } job ? Ok(job) : NotFound();

    [HttpPost]
    [ProducesResponseType<JobApplication>(201)]
    public async Task<ActionResult<JobApplication>> Create(JobRequest request, CancellationToken ct)
    {
        var job = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = job.Id }, job);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, JobRequest request, CancellationToken ct) =>
        await service.UpdateAsync(id, request, ct) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
}

