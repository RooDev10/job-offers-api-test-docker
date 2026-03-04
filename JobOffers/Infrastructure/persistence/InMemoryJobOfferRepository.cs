using job_offers_api.JobOffers.Domain.model;
using job_offers_api.JobOffers.Domain.Repositories;

namespace job_offers_api.JobOffers.Infrastructure.persistence;

public sealed class InMemoryJobOfferRepository : IJobOfferRepository
{
    private readonly List<JobOffer> _store = new();

    public Task AddAsync(JobOffer jobOffer)
    {
        _store.Add(jobOffer);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<JobOffer>> GetAllAsync()
    {
        return Task.FromResult((IReadOnlyCollection<JobOffer>)_store);
    }
}