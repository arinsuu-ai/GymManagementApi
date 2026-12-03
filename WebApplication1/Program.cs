// Program.cs
using GymManagementSystem.Data;
using GymManagementSystem.Repositories;
using GymManagementSystem.Services;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Keep credentials in user secrets or environment variables, outside source control.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Set ConnectionStrings:DefaultConnection in user secrets or ConnectionStrings__DefaultConnection. See README.md.");

builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseNpgsql(connectionString));

// Dependency injection - Member module
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddSingleton(TimeProvider.System);

// Dependency injection - Membership plans
builder.Services.AddScoped<IMembershipPlanRepository, MembershipPlanRepository>();
builder.Services.AddScoped<IMembershipPlanService, MembershipPlanService>();

// Dependency injection - Trainers
builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
builder.Services.AddScoped<ITrainerService, TrainerService>();

// Dependency injection - Equipment (only keep these if the files exist)
builder.Services.AddScoped<IEquipmentRepository, EquipmentRepository>();
// builder.Services.AddScoped<IEquipmentService, EquipmentService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Schema updates and sample records are explicit opt-ins, never destructive resets.
if (app.Configuration.GetValue<bool>("Database:ApplyMigrations") || app.Configuration.GetValue<bool>("SeedSampleData"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<GymDbContext>();
    if (app.Configuration.GetValue<bool>("Database:ApplyMigrations"))
        await db.Database.MigrateAsync();

    if (app.Configuration.GetValue<bool>("SeedSampleData"))
        await DbSeeder.SeedAsync(db);
}

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Expose the entry point to the HTTP integration test host.
public partial class Program { }