using JobTracker.API.Data;
using JobTracker.API.Interfaces;
using JobTracker.API.Models;
using Microsoft.EntityFrameworkCore;


namespace JobTracker.API.Services
{
    public class JobService : IJobService
    {
        private readonly AppDbContext _context;

        public JobService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<JobApplication> CreateJob(JobApplication job)
        {
            _context.JobApplications.Add(job);
            await _context.SaveChangesAsync();
            return job;
        }

        public async Task<bool> DeleteJob(int id, int userId)
        {
            var job = await _context.JobApplications.FirstOrDefaultAsync(j => j.Id == id && j.UserId == userId);
            if (job == null) return false;

            _context.JobApplications.Remove(job);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<JobApplication> GetJobById(int id, int userId)
        {
            return await _context.JobApplications.FirstOrDefaultAsync(j => j.Id == id && j.UserId == userId);
        }

        public async Task<List<JobApplication>> GetJobs(int userId)
        {
            return await _context.JobApplications
                                 .Where(j => j.UserId == userId)
                                 .ToListAsync();
        }

        public async Task<bool> UpdateJob(JobApplication job)
        {
            var existingJob = await _context.JobApplications.FirstOrDefaultAsync(j => j.Id == job.Id && j.UserId == job.UserId);
            if (existingJob == null) return false;

            existingJob.Company = job.Company;
            existingJob.Position = job.Position;
            existingJob.Status = job.Status;
            existingJob.AppliedDate = job.AppliedDate;
            existingJob.Notes = job.Notes;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
