using job_offers_api.JobOffers.Domain.model;

namespace job_offers_api.JobOffers.Domain.Repositories;

public interface IJobOfferRepository
{
    Task AddAsync(JobOffer jobOffer);
    Task<IReadOnlyCollection<JobOffer>> GetAllAsync();
}