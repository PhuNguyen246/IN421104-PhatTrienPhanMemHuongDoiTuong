using EduHub.API.Middleware;
using EduHub.Application.Clubs;
using EduHub.Application.Events;
using EduHub.Application.Registrations;
using EduHub.Application.Reports;
using EduHub.Domain.Abstractions;
using EduHub.Infrastructure.Persistence;
using EduHub.Infrastructure.Reports;
using EduHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog: cấu hình đọc từ appsettings.json (mục "Serilog"), ghi log có cấu trúc ra console
builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ProblemDetails (RFC 9457) + bộ xử lý lỗi toàn cục
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Connection string: hỗ trợ cả PostgreSQL (Host=...) và SQLite cục bộ (Data Source=...) khi máy không cài PostgreSQL/Docker
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=eduhub.db";
var usePostgres = connectionString.Contains("Host=", StringComparison.OrdinalIgnoreCase)
    || connectionString.Contains("Server=", StringComparison.OrdinalIgnoreCase);

builder.Services.AddDbContext<EduHubDbContext>(options =>
{
    if (usePostgres)
        options.UseNpgsql(connectionString);
    else
        options.UseSqlite(connectionString);
});

// Scoped: một DbContext cho mỗi request; repository, Unit of Work và handler cùng dùng chung nó
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();
builder.Services.AddScoped<IClubRepository, EfClubRepository>();
builder.Services.AddScoped<IEventRepository, EfEventRepository>();
builder.Services.AddScoped<IRegistrationRepository, EfRegistrationRepository>();
builder.Services.AddScoped<IEventReportQuery, DapperEventReportQuery>();
builder.Services.AddScoped<ClubService>();
builder.Services.AddScoped<EventService>();
builder.Services.AddScoped<GetEventsQueryHandler>();
builder.Services.AddScoped<RegisterForEventCommandHandler>();
builder.Services.AddScoped<GetEventRegistrationsQueryHandler>();
builder.Services.AddScoped<CancelRegistrationCommandHandler>();

var app = builder.Build();

// Tự áp migration + seed khi khởi động (đặt Database__AutoMigrate=true, mặc định bật ở Development)
if (app.Configuration.GetValue("Database:AutoMigrate", app.Environment.IsDevelopment()))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<EduHubDbContext>();
    if (usePostgres)
        await db.Database.MigrateAsync();
    else
        await db.Database.EnsureCreatedAsync();
    await db.SeedAsync();
}

app.UseSerilogRequestLogging(); // đứng trước UseExceptionHandler để log đúng mã trạng thái sau khi lỗi đã được đổi thành ProblemDetails
app.UseExceptionHandler();      // bắt lỗi của mọi middleware/controller phía sau
app.UseStatusCodePages();       // 404/405... không có body cũng trả ProblemDetails

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
