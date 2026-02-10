using ItemService.BusinessLogics;
using ItemService.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ThaiBevDbContext>(options =>
{
	options.UseMySql(
		builder.Configuration.GetConnectionString("DbContext"),
		ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DbContext"))
	);
});

builder.Services.AddCors(x =>
{
	x.AddPolicy("allow", policy => {
		policy.AllowAnyOrigin();
		policy.AllowAnyMethod();
		policy.AllowAnyHeader();
	});
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ItemOverview>();
builder.Services.AddScoped<ItemManage>();

var app = builder.Build();

app.UseCors("allow");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
