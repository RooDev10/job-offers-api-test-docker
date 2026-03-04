using job_offers_api.JobOffers.Domain.model;
using Microsoft.EntityFrameworkCore;

namespace job_offers_api.JobOffers.Infrastructure.persistence;

public sealed class JobOffersDbContext : DbContext
{
    public JobOffersDbContext(DbContextOptions<JobOffersDbContext> options) : base(options)
    {
    }
    
    public DbSet<JobOffer> JobOffers { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobOffer>(entity =>
        {
            entity.ToTable("job_offers");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Company)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Location)
                .HasMaxLength(200);

            entity.Property(e => e.CreatedAt)
                .IsRequired();
        });
    }
}