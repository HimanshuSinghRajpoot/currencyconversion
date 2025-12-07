using CurrencyConversion.BackgroundServices;
using CurrencyConversion.BLL.Implemenatation;
using CurrencyConversion.BLL.Interface;
using CurrencyConversion.BLL.Mapper.DtoToDOMapper;
using CurrencyConversion.BLL.Mapper.NationalBankDataMapper;
using CurrencyConversion.DAL;
using CurrencyConversion.DAL.Implementation;
using CurrencyConversion.DAL.Interface;
using CurrencyConversion.Mapper;
using CurrencyConversion.Middleware;
using CurrencyConversion.ServiceAgents.Client.NationalBank.Api;
using CurrencyConversion.ServiceAgents.Client.Settings;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<CurrencyConversionContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
);
builder.Services.AddAutoMapper(cfg => { },
    typeof(CurrencyMappingProfile).Assembly,
    typeof(CurrencyMappingBLLProfile).Assembly,
    typeof(ExchangeRateProfile).Assembly,
    typeof(ReferenceCurrencyProfile).Assembly
);

//register service agent & settings

builder.Services.Configure<ServiceAgentsApiSettings>(builder.Configuration.GetSection("ServiceAgentsApi"));
builder.Services.AddHttpClient<IExchangeRateService, ExchangeRateService>();

//register DAl Services
builder.Services.AddScoped<ICurrencyRepository, CurrencyRepository>();
builder.Services.AddScoped<IExchangeRateRepository, ExchangeRateRepository>();
builder.Services.AddScoped<ICurrencyConversionRepository, CurrencyConversionRepository>();

//register BLL services
builder.Services.AddScoped<ICurrencyBLL, CurrencyBLL>();
builder.Services.AddScoped<ICurrencyConversionBLL, CurrencyConversionBLL>();

//register background services
builder.Services.AddHostedService<ExchangeRateBackgroundService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
