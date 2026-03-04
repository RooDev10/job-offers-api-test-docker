using job_offers_api.JobOffers.Domain.model;
using job_offers_api.JobOffers.Domain.Repositories;

namespace job_offers_api.JobOffers.Application.commands.CreateJobOffer;

public class CreateJobOfferHandler
{
    private readonly IJobOfferRepository _repository;

    public CreateJobOfferHandler(IJobOfferRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(CreateJobOfferCommand command)
    {
        var jobOffer = new JobOffer(
            command.Title,
            command.Company,
            command.Location
        );
        await _repository.AddAsync(jobOffer);
    }
}