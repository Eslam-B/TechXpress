using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechXpress.Data;
using TechXpress.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. ربط قاعدة البيانات باستخدام Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// تسجيل وحدة العمل لاستخدامها داخل Controllers وServices
// Scoped تعني إنشاء نسخة لكل طلب HTTP، مع مشاركة نفس DbContext
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// 2. تفعيل نظام المستخدمين والصلاحيات (Identity)
builder.Services.AddIdentity<IdentityUser,IdentityRole>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();


builder.Services.AddControllersWithViews();

var app = builder.Build();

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


app.Run();
