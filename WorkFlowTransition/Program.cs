using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using WorkFlowTransition.Application.DTO;
using WorkFlowTransition.Application.Services;
using WorkFlowTransition.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<CarDbContext>(options =>{
    options.UseSqlServer(
    builder.Configuration.GetConnectionString(
    "DefaultConnection"));
});
builder.Services.AddScoped< ICarWorkflowService, CarWorkflowService>();
builder.Services.AddControllers()
 .AddJsonOptions(options =>
 {
     options.JsonSerializerOptions.Converters.Add(
     new JsonStringEnumConverter());
 });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
