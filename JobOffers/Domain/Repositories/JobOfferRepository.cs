using job_offers_api.JobOffers.Domain.model;
using job_offers_api.JobOffers.Infrastructure.persistence;
using Microsoft.EntityFrameworkCore;

namespace job_offers_api.JobOffers.Domain.Repositories;

public sealed class JobOfferRepository: IJobOfferRepository
{
    private readonly JobOffersDbContext _context; 
    public JobOfferRepository(JobOffersDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(JobOffer jobOffer)
    {
        await _context.JobOffers.AddAsync(jobOffer);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyCollection<JobOffer>> GetAllAsync()
    {
        return await _context.JobOffers.ToListAsync();
    }
}