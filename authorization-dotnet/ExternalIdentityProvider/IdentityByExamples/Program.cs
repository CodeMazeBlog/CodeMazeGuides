using IdentityByExamples;
using IdentityByExamples.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationContext>(opt =>
    opt.UseInMemoryDatabase("IdentityByExamples"));

builder.Services.AddIdentity<User, IdentityRole>(opt => opt.User.RequireUniqueEmail = true)
    .AddEntityFrameworkStores<ApplicationContext>();

builder.Services.AddAuthentication()
    .AddGoogle("google", opt =>
    {
        var googleAuth = builder.Configuration.GetSection("Authentication:Google");

        opt.ClientId = googleAuth["ClientId"]!;
        opt.ClientSecret = googleAuth["ClientSecret"]!;
        opt.SignInScheme = IdentityConstants.ExternalScheme;
        opt.AccessDeniedPath = "/Account/ExternalLoginCallback";
        opt.ClaimActions.MapJsonKey("email_verified", "email_verified");
    });

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await SeedUser.AddAsync(app);
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
