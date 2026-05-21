using BarcodeUtility.Extensions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Ticketing.FcmService;
using TicketingBusiness.FcmService;
using TicketingBusiness.Middleware;
using TicketingBusiness.Specifications;
using TicketingData.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter());
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

builder.Services.AddRazorPages().AddRazorRuntimeCompilation();

builder.Services.AddKendo();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// ===================== FCM Service ============================
builder.Services.AddHttpClient();
builder.Services.AddScoped<IFcmService>(sp =>
{
    var clientFactory = sp.GetRequiredService<IHttpClientFactory>();
    var client = clientFactory.CreateClient();

    var env = sp.GetRequiredService<IWebHostEnvironment>();
    var serviceAccountsPath =
        Path.Combine(env.WebRootPath, "ServiceAccounts");

    return new FcmService(client, serviceAccountsPath);
});


// ==========================Tenant Configuration==================
var tenants = builder.Configuration.GetSection("Tenants").Get<string[]>();
builder.Services.AddSingleton(new TenantConstraint(tenants));

builder.Services.Configure<RouteOptions>(options =>
{
    options.ConstraintMap["tenant"] = typeof(TenantConstraint);
});

// ==========================Database Configuration=========
builder.Services.AddDbContext<ApplicationDbContext>();

// Dependency Injection
builder.Services.RegisterServices();

//Authentication / Authorization
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";
        options.LogoutPath = "/Login/Logout";
        options.AccessDeniedPath = "/Login/Index";
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
    });

//  Session Configuration
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod()
    );
});

var app = builder.Build();

// Middleware Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseMiddleware<TenantMiddleware>();
app.UseAuthorization();
app.UseSession();
app.UseCors("AllowAll");
//Custom Tenant Redirect Logic
//app.Use(async (context, next) =>
//{
//    var path = context.Request.Path.Value?.TrimEnd('/');
//    if (!string.IsNullOrEmpty(path))
//    {
//        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
//        if (segments.Length == 1)
//        {
//            // When only tenant segment is present, redirect to its login
//            context.Response.Redirect($"/{segments[0]}/Login/Index");
//            return;
//        }
//    }
//    await next();
//});
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.TrimEnd('/');
    if (!string.IsNullOrEmpty(path))
    {
        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length == 1)
        {
            context.Response.Redirect($"/{segments[0]}/Login/Index");
            return;
        }
    }
    await next();
});

//  Endpoint Routing 
// ==========================
app.UseEndpoints(endpoints => 
{
    // Tenant-based route
    endpoints.MapControllerRoute(
        name: "tenant",
        pattern: "{tenant}/{controller=Login}/{action=Index}/{id?}",
        constraints: new { tenant = new TenantConstraint(tenants) }
    );

    // Default fallback route
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index2}/{id?}"
    );
});

app.Run();
