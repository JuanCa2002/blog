using Blog.Configuration;
using Blog.Jobs;
using Blog.Models.Entities;
using Blog.Services;
using Blog.Utils;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OpenAI;
using Microsoft.Azure.SignalR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<IAConfigurations>()
    .Bind(builder.Configuration.GetSection(IAConfigurations.section))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddScoped(serviceProvider =>
{
    var iAConfigurations = serviceProvider.GetRequiredService<IOptions<IAConfigurations>>();
    return new OpenAIClient(iAConfigurations.Value.OpenAIKey);
});

builder.Services.AddServerSideBlazor();

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddTransient<IFileStorage, FileAzureStorage>();
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddTransient<IChatService, ChatOpenAIService>();
builder.Services.AddTransient<IImageService, ImageOpenAIService>();
builder.Services.AddScoped<IFeelingsAnalysisService, FeelingsAnalysisOpenAIService>();

builder.Services.AddHttpClient();

builder.Services.AddHostedService<RecurrentFeelingsAnalysis>();

builder.Services.AddDbContextFactory<ApplicationDBContext>(options =>
{
    options.UseSqlServer("name=DefaultConnection");
    options.UseSeeding(Seeding.Apply);
    options.UseAsyncSeeding(Seeding.ApplyAsync);
});

builder.Services.AddIdentity<UserEntity, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireDigit = false;
}).AddEntityFrameworkStores<ApplicationDBContext>()
.AddDefaultTokenProviders();

builder.Services.PostConfigure<CookieAuthenticationOptions>(IdentityConstants.ApplicationScheme, options =>
{
    options.AccessDeniedPath = "/Users/LogIn";
    options.LoginPath = "/Users/LogIn";

});

if (builder.Environment.IsProduction())
{
    builder.Services.AddSignalR().AddAzureSignalR(builder.Configuration["Azure:SignalR:ConnectionString"]!);
}

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
    if (dbContext.Database.IsRelational())
    {
        dbContext.Database.Migrate();
    }
}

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

app.MapBlazorHub();

app.Run();
