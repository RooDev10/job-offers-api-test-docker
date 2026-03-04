using job_offers_api.JobOffers.Application.commands.CreateJobOffer;
using job_offers_api.JobOffers.Application.queries.GetJobOffers;
using job_offers_api.JobOffers.Domain.Repositories;
using job_offers_api.JobOffers.Infrastructure.persistence;
using job_offers_api.JobOffers.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IJobOfferRepository, JobOfferRepository>();
builder.Services.AddScoped<CreateJobOfferHandler>();
builder.Services.AddScoped<GetJobOffersHandler>();

builder.Services.AddDbContext<JobOffersDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres"));
});

var app = builder.Build();
// Swagger pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapJobOfferEndpoints();


app.Run(); //Nos quedamos en saber usar UI de postgreSQL en rider Mirar chat gpt, basicamente la siguiente clase sera de levantar posSQL en mi servidor y luego conectarlo a la UI de rider


