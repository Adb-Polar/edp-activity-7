using ScholarTrackIS.Services;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
// this is a sample edit for edp activity 7
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<DataService>(); // Register DataService as a singleton

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Enable serving static files from wwwroot
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
