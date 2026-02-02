using Flux.Web.Components;
using Flux.Web.Domain.Entities;
using Flux.Web.Infrastructure.Persistence;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add MudBlazor services
builder.Services.AddMudServices();

// Add Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
    {
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 1; // Dev only
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Add MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Add SignalR
builder.Services.AddSignalR();

// Add Validators
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()

    .AddInteractiveServerRenderMode();



app.MapHub<Flux.Web.Hubs.ChatHub>("/chathub");







// Seed default user for MVP



using (var scope = app.Services.CreateScope())



{



    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();



    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();



        if (!context.Users.Any())



        {



            var guestId = Guid.Parse("00000000-0000-0000-0000-000000000001");



            var user = new ApplicationUser 



            { 



                Id = guestId,



                UserName = "Guest", 



                Email = "guest@flux.com",



                FullName = "Guest User"



            };



            await userManager.CreateAsync(user, "Password123!");



        }



}







app.Run();




