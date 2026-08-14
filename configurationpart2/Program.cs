using configurationpart2.ServiceContract;
using configurationpart2.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddScoped<MyService>();
builder.Services.AddScoped<IFinhubService, FinhubService>();
var app = builder.Build();

//app.MapGet("/", () => "Hello World!");

app.UseRouting();
app.UseStaticFiles();
app.MapControllers();
app.Run();
