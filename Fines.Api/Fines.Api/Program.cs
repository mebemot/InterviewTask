using Fines.Api;
using Fines.Data;
using Fines.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Map application validation failures to 400 ProblemDetails responses.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();

// Configure CORS policy to allow all origins
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configure Entity Framework with In-Memory Database
builder.Services.AddDbContext<FinesDbContext>(options =>
    options.UseInMemoryDatabase("FinesDb"));

// Register services
builder.Services.AddScoped<IFinesRepository, FinesRepository>();
builder.Services.AddScoped<IFinesService, FinesService>();

var app = builder.Build();

// Convert unhandled exceptions (e.g. validation failures) into ProblemDetails.
app.UseExceptionHandler();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<FinesDbContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();

// Enable CORS
app.UseCors("AllowAll");

app.MapControllers();

app.Run();
