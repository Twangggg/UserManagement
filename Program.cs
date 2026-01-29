using UserManagement.API.Middleware;
using UserManagement.Application;
using UserManagement.Infrastructure;
using UserManagement.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(opt =>
{
    opt.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});
builder.Services.AddOpenApi();
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowReact",
        policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);


builder.Services.AddAuthorization();

var app = builder.Build();

app.UseCors("AllowReact");
app.UseMiddleware<ExceptionMiddleware>();

app.MapOpenApi();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
await DbInitializer.SeedData(app);
app.Run();
