using Customer_Plan_Task.Repositories;
using Customer_Plan_Task.Services;
using Microsoft.EntityFrameworkCore;
using usage_based_plans.Infrastructure.Presistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

SQLitePCL.Batteries.Init();
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICustomerPlanRepository, CustomerPlanRepository>();
builder.Services.AddScoped<UsageService>();
builder.Services.AddScoped<StatusService>();
builder.Services.AddScoped<CustomerService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();

}
app.UseFileServer();
app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();
