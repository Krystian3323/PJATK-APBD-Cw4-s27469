using Microsoft.EntityFrameworkCore;
using PcManagment.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection(); - nwm dlaczego nie działa coś z ciastkami ?, czy z samym serwerem https?, zabezpieczenia ? - do sprawdzenia  

app.UseAuthorization();

app.MapControllers();

app.Run();