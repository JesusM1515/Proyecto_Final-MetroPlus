using Application.Abstractions.Contracts;
using Application.Features.Stations.Queries;
using Infraestructure.DbContexts;
using Infraestructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddProblemDetails(); //Esto hace que las excepciones no controladas, como una caída de la base de datos,
                                      //también respondan con ProblemDetails (500) en lugar de una página de error
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? throw new InvalidOperationException("Connection string"
        + "'DefaultConnection' not found!!!!!"),
        npgsql => npgsql.UseNetTopologySuite()
    )
);

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(
        typeof(GetStationsQuery).Assembly));

builder.Services.AddScoped<IMetroReadRepository, MetroReadRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();//Esto hace que las excepciones no controladas, como una caída de la base de datos,
                          //también respondan con ProblemDetails (500) en lugar de una página de error

app.UseStatusCodePages();//Esto hace que las excepciones no controladas, como una caída de la base de datos,
                         //también respondan con ProblemDetails (500) en lugar de una página de error

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();