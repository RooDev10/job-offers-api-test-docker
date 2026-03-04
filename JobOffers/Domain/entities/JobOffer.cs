namespace job_offers_api.JobOffers.Domain.model;

public class JobOffer
{
    public int Id { get; private set; }
    public string Title { get; private set; }
    public string Company { get; private set; }
    public string? Location { get; private set; }
    public DateTime CreatedAt { get; private set; }

    protected JobOffer() { } // Para EF (infraestructura)

    public JobOffer(string title, string company, string? location)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required");

        if (string.IsNullOrWhiteSpace(company))
            throw new ArgumentException("Company is required");

        Title = title;
        Company = company;
        Location = location;
        CreatedAt = DateTime.UtcNow;
    }
}