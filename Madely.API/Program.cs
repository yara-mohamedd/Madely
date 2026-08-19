using FluentValidation;
using FluentValidation.AspNetCore;
using Madely.API.Middleware;
using Madely.Application.Interfaces.Identity;
using Madely.Application.Interfaces.Repositories;
using Madely.Application.Interfaces.Services;
using Madely.Application.Services;
using Madely.Application.Validators.Auth;
using Madely.Domain.Entities;
using Madely.Infrastructure.Identity;
using Madely.Infrastructure.Persistence;
using Madely.Infrastructure.Repositories;
using Madely.Infrastructure.UnitOfWork;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace Madely.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // =========================================
            // Controllers
            // =========================================
            builder.Services.AddControllers();

            builder.Services
    .AddFluentValidationAutoValidation();

            builder.Services
                .AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();

            // =========================================
            // Database
            // =========================================
            builder.Services.AddDbContext<Context>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // =========================================
            // Identity
            // =========================================
            builder.Services
                .AddIdentity<AppUser, IdentityRole<int>>(options =>
                {
                    options.Password.RequireDigit = true;
                    options.Password.RequiredLength = 6;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireNonAlphanumeric = false;

                    options.User.RequireUniqueEmail = true;
                })
                .AddEntityFrameworkStores<Context>()
                .AddDefaultTokenProviders();

            // =========================================
            // Dependency Injection
            // =========================================

            // Identity
            builder.Services.AddScoped<IIdentityService, IdentityService>();

            // Authentication Services
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IJwtService, JwtService>();

            // Repositories
            builder.Services.AddScoped(
                typeof(IGenericRepository<>),
                typeof(GenericRepository<>));

            // Unit Of Work
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Application Services
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IStoreService, StoreService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICartRepository, CartRepository>();
            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IReviewRepository, ReviewRepository>();

            builder.Services.AddScoped<IReviewService, ReviewService>();

            builder.Services.AddScoped<
    IWishlistRepository,
    WishlistRepository>();

            builder.Services.AddScoped<
                IWishlistService,
                WishlistService>();
            // =========================================
            // JWT Authentication
            // =========================================
            builder.Services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme =
                        JwtBearerDefaults.AuthenticationScheme;

                    options.DefaultChallengeScheme =
                        JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,

                            ValidIssuer =
                                builder.Configuration["Jwt:Issuer"],

                            ValidAudience =
                                builder.Configuration["Jwt:Audience"],

                            IssuerSigningKey =
                                new SymmetricSecurityKey(
                                    System.Text.Encoding.UTF8.GetBytes(
                                        builder.Configuration["Jwt:Key"]!))
                        };
                });

            // =========================================
            // Authorization
            // =========================================
            builder.Services.AddAuthorization();

            // =========================================
            // Swagger
            // =========================================
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                const string schemeId = "Bearer";

                // Define JWT Bearer Authentication
                options.AddSecurityDefinition(
                    schemeId,
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header, 
                        Description =
                            "Enter your JWT token like: Bearer {your token}"
                    });

                // Apply JWT Authentication
                // to Swagger endpoints
                options.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(
                            schemeId,
                            document)] = []
                    });
            });

            // =========================================
            // OpenAPI
            // =========================================
            builder.Services.AddOpenApi();

            // =========================================
            // Build Application
            // =========================================
            var app = builder.Build();

            app.UseMiddleware<GlobalExceptionMiddleware>();
            // =========================================
            // Seed Roles
            // =========================================
            using (var scope = app.Services.CreateScope())
            {
                var roleManager =
                    scope.ServiceProvider
                        .GetRequiredService<RoleManager<IdentityRole<int>>>();

                await IdentitySeeder.SeedRolesAsync(roleManager);
            }

            // =========================================
            // Swagger
            // =========================================
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();

                app.MapOpenApi();
            }

            // =========================================
            // Middleware
            // =========================================
            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}