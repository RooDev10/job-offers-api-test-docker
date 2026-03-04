namespace job_offers_api.JobOffers.Interfaces.http;

public sealed record CreateJobOfferRequest(
    string Title, 
    string Company,
    string? Location
);