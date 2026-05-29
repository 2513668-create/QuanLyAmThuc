var builder = WebApplication.CreateBuilder(args);

// 1. THÊM SERVICES VÀO CONTAINER (Sinh viên lưu ý đoạn này)
// Thêm dịch vụ hỗ trợ Mô hình MVC (Controllers với Views)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 2. CẤU HÌNH PIPELINE XỬ LÝ YÊU CẦU HTTP (Middleware)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // HSTS (HTTP Strict Transport Security) giúp tăng tính bảo mật cho ứng dụng
    app.UseHsts();
}

// Bắt buộc chuyển hướng từ HTTP sang HTTPS bảo mật hơn
app.UseHttpsRedirection();

// Cho phép ứng dụng truy cập các file tĩnh trong thư mục 'wwwroot' (css, js, hình ảnh món ăn...)
app.UseStaticFiles();

// Kích hoạt tính năng định tuyến (Routing) của hệ thống
app.UseRouting();

// Cấu hình quyền kiểm soát truy cập (mặc định của ASP.NET)
app.UseAuthorization();

// 3. ĐỊNH NGHĨA ROUTE (Đường dẫn URL mặc định của Website)
// Khi chạy ứng dụng lên, nó sẽ tự động tìm đến HomeController và chạy Action Index đầu tiên
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Khởi chạy ứng dụng
app.Run();