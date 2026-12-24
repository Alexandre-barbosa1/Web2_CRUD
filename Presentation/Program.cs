using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<Web2_CRUD.Infrastructure.AppDbContext>(options =>
    options.UseNpgsql(Web2_CRUD.Infrastructure.ConnectionStringFactory.Build()));

builder.Services.AddScoped<Web2_CRUD.Application.Repositories.IClienteRepository,
    Web2_CRUD.Infrastructure.Repositories.ClienteRepository>();
builder.Services.AddScoped<Web2_CRUD.Application.Repositories.IPedidoRepository,
    Web2_CRUD.Infrastructure.Repositories.PedidoRepository>();
builder.Services.AddScoped<Web2_CRUD.Domain.Services.ClienteExclusaoDomainService>();
builder.Services.AddScoped<Web2_CRUD.Application.Services.ClienteService>();
builder.Services.AddScoped<Web2_CRUD.Application.Services.PedidoService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Web2_CRUD.Infrastructure.AppDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Web2_CRUD.Domain.Exceptions.NotFoundException ex)
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        await context.Response.WriteAsJsonAsync(new { erro = ex.Message });
    }
    catch (Web2_CRUD.Domain.Exceptions.ConflictException ex)
    {
        context.Response.StatusCode = StatusCodes.Status409Conflict;
        await context.Response.WriteAsJsonAsync(new { erro = ex.Message });
    }
    catch (ArgumentException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { erro = ex.Message });
    }
});

app.MapControllers();

app.Run();
