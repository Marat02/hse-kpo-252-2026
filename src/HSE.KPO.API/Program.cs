using Hangfire;
using HSE.KPO.Application.Interfaces;
using HSE.KPO.Application.Services;
using HSE.KPO.Infrastructure;
using HSE.KPO.Infrastructure.Extensions;
using HSE.KPO.Infrastructure.Jobs;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddCarsInfrastructure(builder.Configuration);
builder.Services.AddScoped<ICarService, CarService>();


builder.Services.AddMassTransit(t =>
{
    t.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMq:Host"], x =>
        {
            x.Username(builder.Configuration["RabbitMq:Username"]);
            x.Password(builder.Configuration["RabbitMq:Password"]);
        });
        cfg.ConfigureEndpoints(context);
    });

    t.AddConsumers(typeof(Program).Assembly);
});
var app = builder.Build();
app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => { options.SwaggerEndpoint("/openapi/v1.json", "v1"); });
}

app.UseHangfireDashboard();
app.UseHttpsRedirection();
await CarsStartup.Migrate(app.Services);
RecurringJob.AddOrUpdate<CarEventSendJob>("car-event-send-job", t =>
    t.SendCarEvent(CancellationToken.None), Cron.Minutely);
app.Run();