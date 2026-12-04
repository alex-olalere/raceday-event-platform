
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using RaceDay___MS.Data;
using RaceDay___MS.Services;
using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using System.Text;


// References
// Lecturer demo project - CampusLibraryiAPI (Program.cs JWT + Swagger setup) https://mystudies.iie.edu.za/d2l/le/lessons/95411/topics/7207054
// https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication
// https://learn.microsoft.com/en-us/aspnet/core/tutorials/getting-started-with-swashbuckle
// https://learn.microsoft.com/en-us/azure/storage/blobs/storage-quickstart-blobs-dotnet


var builder = WebApplication.CreateBuilder(args);

// Part 3: use the invariant culture so decimals (e.g. 21.1 km) and dates sent by the MVC app
// are parsed the same way on every machine and inside Docker.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

builder.Services.AddControllers();

            builder.Services.AddDbContext<RaceDayDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("RaceDayConnection")));

            builder.Services.AddScoped<JwtService>();
            builder.Services.AddScoped<PasswordHashService>();

            // Azure Blob Storage (profile pictures + event banners)
            builder.Services.AddSingleton(_ =>
                new BlobServiceClient(
                    builder.Configuration["BlobStorage:ConnectionString"]));
            builder.Services.AddScoped<IBlobStorage, BlobStorageService>();

            builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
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
                        Encoding.UTF8.GetBytes(
                            builder.Configuration[
                                "Jwt:Key"]!))
            };
        });


            // Authorization
            builder.Services.AddAuthorization();

            // OpenAPI / Swagger
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "RaceDay API",
                    Version = "v1",
                    Description = "API for the RaceDay event management system. " +
                      "Log in with POST /api/Auth/login, click Authorize and paste the token. " +
                      "Roles: Organiser and Participant."
                });

                options.AddSecurityDefinition(
                    "Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "Bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "Enter your JWT token."
                    });

                options.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
                        [
                            new OpenApiSecuritySchemeReference(
                                "Bearer",
                                document)
                        ] = new List<string>(Array.Empty<string>())
            });
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        });
        var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();

            }
            if (!app.Environment.IsDevelopment())
            {
                app.UseHttpsRedirection();
            }

app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        
