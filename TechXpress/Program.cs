using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechXpress.Data;
using TechXpress.Data.Repositories;
using TechXpress.Services.Implementations;
using TechXpress.Services.Interfaces;
using TechXpress.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

// 1. ربط قاعدة البيانات باستخدام Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// تسجيل وحدة العمل لاستخدامها داخل Controllers وServices
// Scoped تعني إنشاء نسخة لكل طلب HTTP، مع مشاركة نفس DbContext
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IProductService, ProductService>();

// ربط خدمة التصنيفات بنظام Dependency Injection
builder.Services.AddScoped<ICategoryService, CategoryService>();

// 2. تفعيل نظام المستخدمين والصلاحيات (Identity)
builder.Services.AddIdentity<IdentityUser,IdentityRole>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();


builder.Services.AddControllersWithViews();

// تفعيل صفحات Razor Pages الخاصة بتسجيل الدخول والتسجيل
builder.Services.AddRazorPages();

var app = builder.Build();

// إضافة التصنيفات والمنتجات التجريبية إلى قاعدة البيانات
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await DataSeeder.SeedAsync(context);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // تفعيل التحقق من هوية المستخدم
app.UseAuthorization();  // تفعيل الصلاحيات

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();
app.Run();
