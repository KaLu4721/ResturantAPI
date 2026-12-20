using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using OllamaSharp;
using Restaurant.Api.Middleware;
using Restaurant.Api.Services;
using Restaurant.Application.Common.Behaviors;
using Restaurant.Application.Interfaces;
using Restaurant.Application.Reservations.FromText;
using Restaurant.Infrastructure.Ai;
using Restaurant.Infrastructure.Identity;
using Restaurant.Infrastructure.Persistence;
using Restaurant.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Dugme Authorize: Swagger posle unosa tokena šalje zaglavlje "Authorization: Bearer <token>".
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Nalepite samo token, bez reči Bearer."
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

builder.Services.AddDbContext<RestaurantDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Scoped, kao i DbContext: jedna instanca po HTTP zahtevu.
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITableRepository, TableRepository>();
builder.Services.AddScoped<IMenuItemRepository, MenuItemRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();

// Identity: korisnici, uloge i heširanje lozinki. Core varijanta, bez kolačića, jer koristimo JWT.
builder.Services.AddIdentityCore<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<RestaurantDbContext>();

var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>() ?? new JwtSettings();
if (string.IsNullOrEmpty(jwtSettings.Key))
{
    throw new InvalidOperationException("Nedostaje Jwt:Key. Postavite ga kroz user-secrets.");
}

builder.Services.AddSingleton(jwtSettings);
builder.Services.AddSingleton<JwtTokenGenerator>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IdentitySeeder>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

// Provera tokena na svakom zahtevu: potpis, izdavalac, primalac i rok trajanja.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Claim-ovi zadržavaju nazive iz tokena ("sub", "role").
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

// Sistemski sat. Validator i handleri ga dobijaju kroz DI, pa merenje može da podmetne fiksirano vreme.
builder.Services.AddSingleton(TimeProvider.System);

// Model radi lokalno, preko Ollame. Ostatak koda zna samo za IChatClient.
builder.Services.AddSingleton<IChatClient>(new OllamaApiClient(
    new Uri(builder.Configuration["Ollama:Url"]!),
    builder.Configuration["Ollama:Model"]!));
builder.Services.AddKeyedScoped<IReservationParser, PromptReservationParser>(ParserModes.Prompt);
builder.Services.AddKeyedScoped<IReservationParser, StructuredReservationParser>(ParserModes.Structured);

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

// Uloge i početni admin. Scope je potreban jer van HTTP zahteva nema Scoped servisa.
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();
    await seeder.SeedAsync(app.Configuration["Admin:Email"]!, app.Configuration["Admin:Password"]);
}

// Prvi u pipeline-u, da bi uhvatio izuzetke iz svega što dolazi posle.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Prvo ko je korisnik (čita token), pa šta sme.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
