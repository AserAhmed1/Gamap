using FluentValidation;
using GameStore.Api.Middleware;
using GameStore.Core.Features.Games.Validators;
using GameStore.Infrastructure;
using GameStore.Infrastructure.Context;
using GameStore.Infrastructure.Seeding;
using GameStore.Service;
using MediatR;

#region Service Registration

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructureDependencies(builder.Configuration);
builder.Services.AddServiceDependencies();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateGameValidator).Assembly));
builder.Services.AddValidatorsFromAssembly(typeof(CreateGameValidator).Assembly);

#endregion

var app = builder.Build();

#region Database Migration and Seeding

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DataSeeder.Seed(db);
}

#endregion

#region Middleware Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

#endregion
