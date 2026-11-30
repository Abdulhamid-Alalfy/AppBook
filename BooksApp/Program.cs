using Domin.Models;
using infrastructure.Data;
using infrastructure.Data.Seeding;
using infrastructure.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(); // استدعاء واحد كافٍ

builder.Services.AddDbContext<DB>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("Myconnection")));

// إعداد Identity
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<DB>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/AccountUser/Login";
    options.LogoutPath = "/AccountUser/Logout";
    options.AccessDeniedPath = "/Admin/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(24);
    options.SlidingExpiration = true;
});

builder.Services.AddScoped<IAccount, Account>();
builder.Services.AddScoped<IRole, Role>();
builder.Services.AddScoped<IuploadImage, ImageServices>();
builder.Services.AddScoped<IAuthor, AuthorServices>();
builder.Services.AddScoped<IPublisher, PublisherServices>();
builder.Services.AddScoped<ICategory, CategoryServices>();
builder.Services.AddScoped<IBook, BookServices>();
builder.Services.AddScoped<ICart, CartServices>();
builder.Services.AddScoped<IOrder, OrderServices>();
builder.Services.AddScoped<IUser, UserService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IExcelService, ExcelService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await SeedData.InitializeAsync(services, app.Configuration);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
} 

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// إذا كانت MapStaticAssets/WithStaticAssets دوال خاصة من مكتبة خارجية تأكد من إضافة using/Package.
// إن لم تكن متاحة، احذف/عطلها.
// app.MapStaticAssets(); // احذف إن لم تكن معرفة

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Account}/{action=Login}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}"
);// .WithStaticAssets(); // احذف إن لم تكن معرفة

app.Run();
