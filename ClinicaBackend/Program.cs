using Microsoft.EntityFrameworkCore;
using ClinicaBackend.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ClinicaContext>(opt => opt.UseSqlite("Data Source=clinica.db"));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();