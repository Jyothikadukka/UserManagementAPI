using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ✅ 1. Error handling FIRST
app.UseMiddleware<ErrorHandlingMiddleware>();

// ✅ 2. Authentication NEXT
app.UseMiddleware<AuthenticationMiddleware>();

// ✅ 3. Logging LAST
app.UseMiddleware<LoggingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();