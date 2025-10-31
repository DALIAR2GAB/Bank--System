using Banksystem.Data;
using Banksystem.Repo.Account;
using Banksystem.Repo.bankcard;
using Banksystem.Repo.branch;
using Banksystem.Repo.Customer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var con=builder.Configuration.GetConnectionString("connection");
builder.Services.AddDbContext<AppDbContext>(x =>x.UseSqlServer(con));

builder.Services.AddScoped<IRepo,Repocustomer>();
builder.Services.AddScoped<IRepoaccount, Repoaccount>();
builder.Services.AddScoped<IRepobranch, Repobranch>();
builder.Services.AddScoped<IRepobankcard, Repobankcard>();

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
