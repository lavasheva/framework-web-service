using Task1Framework.Middleware;
using Task1Framework.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ItemRepository>();
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<TimingMiddleware>();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();