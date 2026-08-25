var builder = WebApplication.CreateBuilder(args);

// Dependency Injection: Adding services to use from other places
builder.Services.AddOpenApiDocument();
builder.Services.AddControllers();
builder.Services.AddCors(); //cross origin resource sharing

var app = builder.Build();

// Middleware: Functions to run before request/response patterns
app.MapControllers();
app.UseOpenApi();
app.UseSwaggerUi();
app.UseCors(_ => _.AllowAnyHeader()
    .AllowAnyMethod()
    .AllowAnyOrigin()
    .SetIsOriginAllowed(_ => true));

app.Run();