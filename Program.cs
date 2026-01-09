using AssgignmentModule.Models;
using AssgignmentModule.Repositories;
using AssgignmentModule.Services;
using AssignmentModule.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews()
    .AddSessionStateTempDataProvider();

builder.Services.AddHttpClient();


builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});


builder.Services.Configure<AIApiSettings>(builder.Configuration.GetSection("AIApi"));


builder.Services.AddScoped<CohereService>();
builder.Services.AddScoped<LoggingRepository>();
builder.Services.AddScoped<AIManualAssignementRepository>();
builder.Services.AddScoped<QuestionRepository>();
builder.Services.AddScoped<RequestContext>();




if (builder.Environment.IsDevelopment())
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader());
    });
}
else
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowLegacyApp", policy =>
            policy.WithOrigins("http://122.252.249.26:5057")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials());
    });
}


builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestHeadersTotalSize = 65536; // 64KB
    options.Limits.MaxRequestHeaderCount = 200;
});

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();


if (!app.Environment.IsDevelopment())
{
    app.UseCors("AllowLegacyApp");
}
else
{
    app.UseCors("AllowAll");
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=DisplayAssignment}/{action=ShowAssignment}/{id?}");

app.Run();
