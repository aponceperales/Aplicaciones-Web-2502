using KgToLbConverter.Context.Application.Services;
using KgToLbConverter.Context.Domain.Repositories;
using KgToLbConverter.Context.Domain.Services;
using KgToLbConverter.Context.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IConversionOperationRepository, InMemoryConversionOperationRepository>();
builder.Services.AddSingleton<IConversionCalculator, ConversionCalculator>();
builder.Services.AddScoped<IConversionCommandService, ConversionCommandService>();
builder.Services.AddScoped<IConversionQueryService, ConversionQueryService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();