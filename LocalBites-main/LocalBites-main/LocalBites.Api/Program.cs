using Amazon;
using Amazon.DynamoDBv2;
using Amazon.Runtime;
using LocalBites.Api.Mapping;
using LocalBites.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(cfg =>
{
    var key = builder.Configuration["AutoMapper:LicenseKey"];
    if (!string.IsNullOrWhiteSpace(key)) cfg.LicenseKey = key;
}, typeof(LocalBitesProfile).Assembly);
builder.Services.AddSingleton<IAmazonDynamoDB>(_ =>
{
    string region = builder.Configuration["DynamoDB:Region"] ?? "ca-central-1";
    string? endpoint = builder.Configuration["DynamoDB:ServiceUrl"];
    if (!string.IsNullOrWhiteSpace(endpoint))
    {
        if (!builder.Environment.IsDevelopment())
            throw new InvalidOperationException("A local DynamoDB endpoint is only supported in Development.");
        return new AmazonDynamoDBClient(new BasicAWSCredentials("local", "local"),
            new AmazonDynamoDBConfig { ServiceURL = endpoint, AuthenticationRegion = region });
    }
    return new AmazonDynamoDBClient(RegionEndpoint.GetBySystemName(region));
});
builder.Services.AddScoped(typeof(IRepository<>), typeof(DynamoRepository<>));

var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ??
    new[] { "http://localhost:5173", "http://localhost:3000" };
builder.Services.AddCors(options => options.AddPolicy("Client", policy =>
    policy.WithOrigins(origins).AllowAnyMethod().AllowAnyHeader().WithExposedHeaders("X-Total-Count", "Location")));

var app = builder.Build();
if (app.Environment.IsDevelopment() &&
    app.Configuration.GetValue<bool>("DynamoDB:CreateLocalTable") &&
    !string.IsNullOrWhiteSpace(app.Configuration["DynamoDB:ServiceUrl"]))
{
    await LocalTableInitializer.EnsureCreatedAsync(app.Services.GetRequiredService<IAmazonDynamoDB>(),
        app.Configuration["DynamoDB:TableName"] ?? "LocalBites");
}

app.UseExceptionHandler();
app.UseCors("Client");
app.UseSwagger();
app.UseSwaggerUI();
app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();
app.Run();
