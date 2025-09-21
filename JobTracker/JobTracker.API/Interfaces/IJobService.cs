using JobTracker.API.Models;

namespace JobTracker.API.Interfaces
{
    public interface IJobService
    {
        Task<List<JobApplication>> GetJobs(int userId);
        Task<JobApplication> GetJobById(int id, int userId);
        Task<JobApplication> CreateJob(JobApplication job);
        Task<bool> UpdateJob(JobApplication job);
        Task<bool> DeleteJob(int id, int userId);
    }
}
