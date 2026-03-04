using job_offers_api.JobOffers.Domain.model;
using job_offers_api.JobOffers.Domain.Repositories;

namespace job_offers_api.JobOffers.Application.queries.GetJobOffers;

public sealed class GetJobOffersHandler
{
    private readonly IJobOfferRepository _repository;

    public GetJobOffersHandler(IJobOfferRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<JobOffer>> HandleAsync(GetJobOffersQuery query)
    {
        return await _repository.GetAllAsync();
    }
}