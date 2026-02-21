using ServiceContracts;
using Services;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Entities;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((HostBuilderContext context,IServiceProvider service,LoggerConfiguration loggerConfigrution) =>
{
	
	loggerConfigrution.ReadFrom.Configuration(context.Configuration)
	
	.ReadFrom.Services(service);

});
builder.Services.AddControllersWithViews();
//add services into IoC container
builder.Services.AddScoped<ICountriesService, CountriesService>();
builder.Services.AddScoped<IPersonsService, PersonsService>();

builder.Services.AddDbContext<PersonsDbContext>(options =>
{

	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
var app = builder.Build();

app.Logger.LogInformation("Information-message");
//app.Logger.LogDebug("Debuge-message");
//app.Logger.LogError("error-message");
//app.Logger.LogWarning("waring-message");
//app.Logger.LogCritical("critical-message");





if (builder.Environment.IsDevelopment())
{
  app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.MapControllers();

app.Run();
