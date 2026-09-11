using PostoCombustivel.API.Services;
using PostoCombustivel.API.Interfaces;
using PostoCombustivel.API.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<ICombustivelService, CombustivelService>();
builder.Services.AddScoped<ICombustivelRepository, CombustivelRepository>();
builder.Services.AddScoped<IAbastecimentosService, AbastecimentoService>();
builder.Services.AddScoped<IAbastecimentoRepository, AbastecimentoRepository>();
builder.Services.AddScoped<IAbastecimentosService, AbastecimentoService>();
builder.Services.AddScoped<IAbastecimentoRepository, AbastecimentoRepository>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
