using SmartCity.API.Hubs;
using SmartCity.API.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton < ICityDataService, CityDataService>();


builder.Services.AddControllers();
builder.Services.AddSignalR();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapControllers();
app.MapHub<CityHub>("/cityHub");

app.Run();
