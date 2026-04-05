using SV22T1020606.Admin;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// 1. Add services to the container.
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews()
                .AddMvcOptions(option =>
                {
                    // Cho phép các thuộc tính kiểu Reference (như string) có thể null mà không báo lỗi Validation mặc định
                    option.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
                });

// 2. Configure Authentication (Cookie)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(option =>
                {
                    option.Cookie.Name = "SV22T1020606.Admin";
                    option.LoginPath = "/Account/Login";
                    option.AccessDeniedPath = "/Account/AccessDenied";
                    option.ExpireTimeSpan = TimeSpan.FromDays(7);
                    option.SlidingExpiration = true;
                    option.Cookie.HttpOnly = true;
                    option.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                });

// 3. Configure Session
builder.Services.AddSession(option =>
{
    option.IdleTimeout = TimeSpan.FromHours(2);
    option.Cookie.HttpOnly = true;
    option.Cookie.IsEssential = true;
});

// ==========================================================
// THÊM MỚI: Lấy ConnectionString và đăng ký DashboardRepository
// Bắt buộc phải đặt ở đây (trước builder.Build)
// ==========================================================
string connectionString = builder.Configuration.GetConnectionString("LiteCommerceDB")
    ?? throw new InvalidOperationException("ConnectionString 'LiteCommerceDB' not found.");

builder.Services.AddScoped<SV22T1020606.DataLayers.Interfaces.IDashboardRepository, SV22T1020606.DataLayers.SQLServer.DashboardRepository>(provider =>
    new SV22T1020606.DataLayers.SQLServer.DashboardRepository(connectionString));
// ==========================================================

var app = builder.Build();

// --- PHẦN QUAN TRỌNG NHẤT ĐỂ SỬA LỖI NULL ---
// Khởi tạo ApplicationContext ngay lập tức sau khi app được Build
ApplicationContext.Configure
(
    httpContextAccessor: app.Services.GetRequiredService<IHttpContextAccessor>(),
    webHostEnvironment: app.Environment, // Sử dụng app.Environment trực tiếp
    configuration: app.Configuration
);

// Gán trực tiếp thêm một lần nữa cho chắc chắn thuộc tính HostEnvironment
ApplicationContext.HostEnvironment = app.Environment;
// --------------------------------------------

// 4. Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

// 5. Configure Routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 6. Configure default format (Tiếng Việt)
var cultureInfo = new CultureInfo("vi-VN");
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

// 7. Initialize Business Layer (biến connectionString đã được khai báo ở trên)
SV22T1020606.BusinessLayers.Configuration.Initalize(connectionString);

app.Run();