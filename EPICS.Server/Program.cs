using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.Dependency.Service;
using EPICS.Server.Data;
using EPICS.Server.Domain.Mapping;
using EPICS.Server.Domain.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

#region AutoMapper
// Scan the assembly containing AppMapperProfile for all profiles
builder.Services.AddAutoMapper(typeof(AppMapperProfile).Assembly);
#endregion


#region Services Register

builder.Services.AddScoped<IUserTypeService, UserTypeService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<ICBDGroupService, CBDGroupService>();
builder.Services.AddScoped<ICurrencyService, CurrencyService>();
builder.Services.AddScoped<IUserAccessibleService, UserAccessibleService>();
builder.Services.AddScoped<IGeneralSettingService, GeneralSettingService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

#endregion

#region Serilog Configuration
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();


#endregion

#region DbContext
builder.Services.AddDbContext<EPicsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

#endregion

#region Identity
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireUppercase = true;
})
.AddEntityFrameworkStores<EPicsDbContext>()
.AddDefaultTokenProviders();
#endregion

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();   
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
