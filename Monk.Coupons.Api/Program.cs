using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Monk.Coupons.Api.Application.Services;
using Monk.Coupons.Api.Application.Strategies;
using Monk.Coupons.Api.Domain.Interfaces;
using Monk.Coupons.Api.Infrastructure.Persistence;
using Monk.Coupons.Api.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: true));
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Monk Coupons API",
        Version = "v1"
    });
});

builder.Services.AddDbContext<CouponsDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres"));
});

builder.Services.AddScoped<ICouponRepository, CouponRepository>();
builder.Services.AddScoped<ICouponService, CouponService>();
builder.Services.AddScoped<ICouponStrategy, CartWiseCouponStrategy>();
builder.Services.AddScoped<ICouponStrategy, ProductWiseCouponStrategy>();
builder.Services.AddScoped<ICouponStrategy, BxGyCouponStrategy>();
builder.Services.AddScoped<ICouponStrategyResolver, CouponStrategyResolver>();
builder.Services.AddScoped<CouponEvaluationService>();
builder.Services.AddScoped<ApplyCouponService>();

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "Monk Coupons API v1"); });
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();