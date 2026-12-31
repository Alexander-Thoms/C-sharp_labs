//⬅️Add this line


using Microsoft.EntityFrameworkCore;
using MyCourses.Data;
// The local server is MySQL 9.5 (service "MySQL95"), not MariaDB.
ServerVersion serverVersion = new MySqlServerVersion(new Version(9, 5, 0));
var builder = WebApplication.CreateBuilder(args);




// Add services to the container.
builder.Services.AddRazorPages();
//Add the FakeDbService as a singleton service
//builder.Services.AddSingleton<IFakeDbService, FakeDbService>();

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddDbContext<MyCoursesDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("MyCoursesDb"), serverVersion)
        .LogTo(Console.WriteLine, LogLevel.Information)
        .EnableSensitiveDataLogging()
        .EnableDetailedErrors()
        
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
