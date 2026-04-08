using FluentValidation;
using GameStore.Api.Middleware;
using GameStore.Core.Features.Games.Validators;
using GameStore.Infrastructure;
using GameStore.Infrastructure.Context;
using GameStore.Infrastructure.Seeding;
using GameStore.Service;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructureDependencies(builder.Configuration);
builder.Services.AddServiceDependencies();
builder.Services.AddValidatorsFromAssembly(typeof(CreateGameValidator).Assembly);


var app = builder.Build();

// ← Seed the database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DataSeeder.Seed(db);
}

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