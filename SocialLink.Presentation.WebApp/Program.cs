using SocialLink.Core.Application;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Infrastructure.Identity;
using SocialLink.Infrastructure.Persistence;
using SocialLink.Infrastructure.Shared;
using SocialLink.Presentation.WebApp.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSession(opt =>
{
    opt.IdleTimeout = TimeSpan.FromMinutes(60);
    opt.Cookie.HttpOnly = true;
});

// Add services to the container.
builder.Services.AddControllersWithViews();

//Infrastructure layer services
builder.Services.AddPersistenceLayer(builder.Configuration);
builder.Services.AddIdentityLayer(builder.Configuration);

//Application layer services
builder.Services.AddApplicationLayer();

//Application layer services
builder.Services.AddSharedLayer(builder.Configuration);

//Presentation layer services
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddScoped<IPositioningSession, PositioningSession>();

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
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
