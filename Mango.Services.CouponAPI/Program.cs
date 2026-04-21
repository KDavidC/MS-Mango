using AutoMapper;
using Mango.Services.CouponAPI.Data;
using Microsoft.EntityFrameworkCore;
using Mango.Services.CouponAPI;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
/*************Configuración para la conexióna a la BD Microservicio*************/

builder.Services.AddDbContext<AppDbContext>(option => // Registrar la DI
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Crear un objeto de tipo mapper, accediendo a nuestro metodo
IMapper mapper = MappingConfig.RegisterMaps().CreateMapper();
//Indicar el tipo de dependencia
builder.Services.AddSingleton(mapper);
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());


/********************************************************************************/


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

ApplyMigration();

app.Run();

// Metodo para automatizar y enviar los pendientes a la BD
void ApplyMigration()
{
    using (var scope = app.Services.CreateScope())
    {
        var _db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (_db.Database.GetPendingMigrations().Count() > 0)
        {
            _db.Database.Migrate();
        }
    }
}
