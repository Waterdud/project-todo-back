using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using todo_project_b.Data;
using todo_project_b.DTOs;
using todo_project_b.Models;
using todo_project_b.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secret = jwtSettings["Secret"] ?? throw new InvalidOperationException("JWT Secret not configured");
var key = Encoding.ASCII.GetBytes(secret);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Register services
builder.Services.AddScoped<IAuthService, AuthService>();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TODO List API",
        Version = "v1",
        Description = "REST API для управления учебными заданиями (TODO List для школьников/студентов)",
        Contact = new OpenApiContact
        {
            Name = "TODO API Support",
            Email = "support@todoapi.com"
        }
    });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.\n\nExample: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TODO List API v1");
        c.RoutePrefix = "docs"; // Swagger UI at /docs
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
    
    // Create default admin user if no users exist
    if (!dbContext.Users.Any())
    {
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
        await authService.Register(new RegisterRequest 
        { 
            Email = "admin@admin.com", 
            Password = "admin123",
            IsAdmin = true 
        });
        Console.WriteLine("Default admin user created: admin@admin.com / admin123");
    }
    
    // Initialize default task types if none exist
    if (!dbContext.TaskTypes.Any())
    {
        var defaultTaskTypes = new[]
        {
            new TaskType { Name = "homework", DisplayName = "Kodutöö", IsDefault = true },
            new TaskType { Name = "essay", DisplayName = "Essee", IsDefault = true },
            new TaskType { Name = "practical", DisplayName = "Praktiline töö", IsDefault = true },
            new TaskType { Name = "exam", DisplayName = "Eksam", IsDefault = true },
            new TaskType { Name = "project", DisplayName = "Projekt", IsDefault = true },
            new TaskType { Name = "presentation", DisplayName = "Esitlus", IsDefault = true },
            new TaskType { Name = "lab", DisplayName = "Laborant", IsDefault = true }
        };
        
        dbContext.TaskTypes.AddRange(defaultTaskTypes);
        await dbContext.SaveChangesAsync();
        Console.WriteLine("Default task types created");
    }
}

app.Run();
