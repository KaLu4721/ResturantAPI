using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Restaurant.Api.Middleware;
using Restaurant.Application.Common.Behaviors;
using Restaurant.Application.Interfaces;
using Restaurant.Infrastructure.Identity;
using Restaurant.Infrastructure.Persistence;
using Restaurant.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<RestaurantDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Scoped, kao i DbContext: jedna instanca po HTTP zahtevu.
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITableRepository, TableRepository>();
builder.Services.AddScoped<IMenuItemRepository, MenuItemRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();

// PRIVREMENO do koraka 4.
builder.Services.AddScoped<ICurrentUser, TemporaryCurrentUser>();

// Sistemski sat. Validator i handleri ga dobijaju kroz DI, pa merenje može da podmetne fiksirano vreme.
builder.Services.AddSingleton(TimeProvider.System);

// MediatR pronalazi sve handlere u Application projektu.
// ValidationBehavior se ubacuje ispred svakog handlera.
var applicationAssembly = typeof(ValidationBehavior<,>).Assembly;
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(applicationAssembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});
builder.Services.AddValidatorsFromAssembly(applicationAssembly);

var app = builder.Build();

// Prvi u pipeline-u, da bi uhvatio izuzetke iz svega što dolazi posle.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
