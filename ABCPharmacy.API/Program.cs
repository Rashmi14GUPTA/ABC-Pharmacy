using ABCPharmacy.API.Interfaces;
using ABCPharmacy.API.Repositories;
using ABCPharmacy.API.Services;
using ABCPharmacy.API.Middleware;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IMedicineRepository,MedicineRepository>();

builder.Services.AddScoped<IMedicineService,MedicineService>();

builder.Services.AddScoped<ISalesRepository,SalesRepository>();

builder.Services.AddScoped<ISalesService,SalesService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();