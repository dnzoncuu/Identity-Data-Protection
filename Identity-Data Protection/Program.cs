using Identity_Data_Protection.Context;
using Identity_Data_Protection.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<PatikaIdentityDb>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<AppUser, IdentityRole>(option =>
{
    option.Password.RequiredLength = 15;// burda þifre uzunluðunu 15 karakter olarak belirledik
    option.Password.RequireNonAlphanumeric = false; // þifrede alfanümerik olmayan karakterlerin bulunmasýný zorunlu kýldýk
    option.Password.RequireDigit = true;// þifrede rakam bulunmasýný zorunlu kýldýk
    option.Password.RequireLowercase = true;// þifrede küçük harf bulunmasýný zorunlu kýldýk
    option.Password.RequireUppercase = true;// þifrede büyük harf bulunmasýný zorunlu kýldýk

}).AddEntityFrameworkStores<PatikaIdentityDb>()
.AddDefaultTokenProviders();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
