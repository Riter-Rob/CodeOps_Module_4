using AddisEats.Api.Models;
using AddisEats.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IClock, UtcClock>();
builder.Services.AddScoped<IPaymentProvider, CbeBirrProvider>();

builder.Services.Configure<DeliveryOptions>(builder.Configuration.GetSection("Delivery"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
