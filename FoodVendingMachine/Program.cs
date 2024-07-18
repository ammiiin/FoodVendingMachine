using FoodVendingMachine;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Services;
using WebFramework.Middleware;
using WebFramework.StartupConfig;


var builder = WebApplication.CreateBuilder(args);
//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<DAL.AppDbContext>(ServiceLifetime.Transient);
builder.Services.AddScoped(typeof(DAL.Repository.IRepository<>), typeof(DAL.Repository.Repository<>));
builder.Services.AddScoped(typeof(DAL.Repository.IRepository<Entities.Basic.Device>), typeof(DAL.Repository.Basic.DeviceRepository));
builder.Services.AddScoped(typeof(DAL.Repository.IRepository<Entities.Basic.CashRegister>), typeof(DAL.Repository.Basic.CashRegisterRepository));
builder.Services.AddScoped(typeof(DAL.Repository.IRepository<Entities.Basic.Transaction>), typeof(DAL.Repository.Basic.TransactionRepository));
builder.Services.AddScoped(typeof(DAL.Repository.IRepository<Entities.Basic.CashType>), typeof(DAL.Repository.Basic.CashTypeRepository));
builder.Services.AddScoped(typeof(DAL.Repository.IRepository<Entities.Basic.TransactionCashType>), typeof(DAL.Repository.Basic.TransactionCashTypeRepository));
builder.Services.AddScoped(typeof(DAL.Repository.IRepository<Entities.Security.User>), typeof(DAL.Repository.Basic.UserRepository));
builder.Services.AddScoped<IJWTService, JWTService>();

//builder.Services.AddControllersWithViews().AddNewtonsoftJson(options => options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);
builder.Services.AddJWTAuthentication();
builder.Services.AddMvc(options =>
{
    options.Filters.Add(new AuthorizeFilter());
}).SetCompatibilityVersion(CompatibilityVersion.Version_3_0);

var app = builder.Build();
app.UseCustomExceptionHandler();
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowOrigin");
app.UseAuthentication();
app.UseAuthorization();
app.UseEndpoints(endpoints => endpoints.MapControllers());
app.Run();

