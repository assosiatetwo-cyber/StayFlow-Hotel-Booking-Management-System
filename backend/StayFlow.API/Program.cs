using System.Text;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using StayFlow.API.Authentication;
using StayFlow.API.Middleware;
using StayFlow.Application.Bookings;
using StayFlow.Application.Dashboard;
using StayFlow.Application.Hotels;
using StayFlow.Application.Rooms;
using StayFlow.Infrastructure;
using StayFlow.Infrastructure.Identity;
using StayFlow.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddScoped<IValidator<CreateBookingRequest>, CreateBookingRequestValidator>();
builder.Services.AddScoped<IValidator<BookingSearchCriteria>, BookingSearchCriteriaValidator>();
builder.Services.AddScoped<CreateBookingUseCase>();
builder.Services.AddScoped<GetBookingByIdUseCase>();
builder.Services.AddScoped<BookingManagementUseCase>();
builder.Services.AddScoped<DashboardSummaryUseCase>();
builder.Services.AddScoped<HotelManagementUseCase>();
builder.Services.AddScoped<RoomManagementUseCase>();
builder.Services.AddScoped<IValidator<RoomSearchCriteria>, RoomSearchCriteriaValidator>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services
    .AddOptions<JwtTokenOptions>()
    .Bind(builder.Configuration.GetSection(JwtTokenOptions.SectionName))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.Issuer),
        "JWT issuer must be configured.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.Audience),
        "JWT audience must be configured.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.SigningKey) &&
            Encoding.UTF8.GetByteCount(options.SigningKey) >= 32,
        "JWT signing key must contain at least 32 UTF-8 bytes.")
    .Validate(
        options => options.AccessTokenMinutes is > 0 and <= 1440,
        "JWT access-token lifetime must be between 1 and 1440 minutes.")
    .ValidateOnStart();
var jwtSettings = builder.Configuration.GetSection(JwtTokenOptions.SectionName);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["SigningKey"] ?? string.Empty)),
            ValidateIssuer = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddSingleton<AccessTokenService>();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();

var app = builder.Build();

await IdentityRoleSeeder.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    await DevelopmentDataSeeder.SeedAsync(app.Services);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseStatusCodePages();
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
