using PhoneLookup.Application;
using PhoneLookup.Infrastructure;
using PhoneLookup.Infrastructure.Persistence;
using PhoneLookup.Infrastructure.Persistence.Seed;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ✅ Swagger Configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Phone Lookup API",
        Version = "v1",
        Description = "Detect country and operators from phone number"
    });

    // ✅ XML Comments (for better Swagger docs)
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// ✅ Seed Database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(context);
}

// ✅ Swagger Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Phone Lookup API v1");
            c.RoutePrefix = "swagger"; // now accessible at /swagger
        });
    });
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();