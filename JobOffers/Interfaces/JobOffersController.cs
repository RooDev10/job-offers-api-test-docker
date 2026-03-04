using job_offers_api.JobOffers.Application.commands.CreateJobOffer;
using job_offers_api.JobOffers.Application.queries.GetJobOffers;
using job_offers_api.JobOffers.Interfaces.http;

namespace job_offers_api.JobOffers.Interfaces;

public static class JobOffersController
{
    public static void MapJobOfferEndpoints(this WebApplication app)
    {
        app.MapPost("/job-offers", async (
            CreateJobOfferRequest request,
            CreateJobOfferHandler handler) =>
        {
            var command = new CreateJobOfferCommand(
                request.Title,
                request.Company,
                request.Location
            );

            await handler.HandleAsync(command);

            return Results.Created("/job-offers", null);
        });

        app.MapGet("/job-offers", async (
            GetJobOffersHandler handler) =>
        {
            var result = await handler.HandleAsync(new GetJobOffersQuery());
            return Results.Ok(result);
        });
    }
}