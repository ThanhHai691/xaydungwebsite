using Doan1.Data;
using Doan1.Middlewares;
using Doan1.Repositories;
using Doan1.Repositories.Brandmanagement;
using Doan1.Repositories.Categorymanagement;
using Doan1.Repositories.Repository;
using Doan1.Repositories.User;
using Doan1.Repositories.UserClaims;
using Doan1.Services.Auth;
using Doan1.Services.Brandmanagement;
using Doan1.Services.Categorymanagement;
using Doan1.Services.Email;
using Microsoft.EntityFrameworkCore;
using static Microsoft.AspNetCore.Builder.WebApplication;

var builder = CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ICategorymanagementRepository, CategorymanagementRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork<AppDbContext>>();
builder.Services.AddScoped<IUserClaimsRepository, UserClaimsRepository>();
builder.Services.AddScoped<IBrandmanagementRepository, BrandmanagementRepository>();

// Services
builder.Services.AddScoped<ICategorymanagementServices, CategorymanagementServices>();
builder.Services.AddScoped<IAuthServices, AuthServices>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IBrandmanagementServices, BrandmanagementServices>();

var app = builder.Build();

// Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    });
}

app.UseMiddleware<ExceptionMiddlewares>();
app.UseMiddleware<UserContextMiddlewares>();    
app.UseHttpsRedirection();
app.MapControllers();
app.Run();

