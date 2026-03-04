namespace job_offers_api.JobOffers.Application.commands.CreateJobOffer;

public sealed record CreateJobOfferCommand(
    string Title,
    string Company,
    string? Location
);