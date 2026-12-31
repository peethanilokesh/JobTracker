using JobTracker.Api.Domain;
using JobTracker.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Application;

public class JobService(JobContext db)
{
    public Task<List<JobApplication>> ListAsync(CancellationToken ct) =>
        db.Applications.AsNoTracking().OrderByDescending(x => x.AppliedOn)
            .ThenByDescending(x => x.Id).ToListAsync(ct);

    public Task<JobApplication?> GetAsync(int id, CancellationToken ct) =>
        db.Applications.SingleOrDefaultAsync(x => x.Id == id, ct);

    public async Task<JobApplication> CreateAsync(JobRequest request, CancellationToken ct)
    {
        var job = new JobApplication
        {
            Company = request.Company.Trim(),
            Position = request.Position.Trim(),
            AppliedOn = request.AppliedOn!.Value,
            Status = request.Status
        };
        db.Applications.Add(job);
        await db.SaveChangesAsync(ct);
        return job;
    }

    public async Task<bool> UpdateAsync(int id, JobRequest request, CancellationToken ct)
    {
        var job = await GetAsync(id, ct);
        if (job is null) return false;

        job.Company = request.Company.Trim();
        job.Position = request.Position.Trim();
        job.AppliedOn = request.AppliedOn!.Value;
        job.Status = request.Status;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct) =>
        await db.Applications.Where(x => x.Id == id).ExecuteDeleteAsync(ct) > 0;
}

