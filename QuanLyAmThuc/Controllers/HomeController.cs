using Microsoft.AspNetCore.Mvc;
using QuanLyAmThuc.Models;
using System;
using System.Linq;

namespace QuanLyAmThuc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index(string vungMien)
        {
            // Khởi tạo danh sách lấy từ Mockup chứa đầy đủ 3 miền
            var danhSach = DataMockup.DanhSachMonAn;

            // Logic bóc tách chuỗi: Nếu nhấn "🍜 Miền Bắc" -> hàm Contains sẽ nhận diện được chữ "Miền Bắc"
            if (!string.IsNullOrEmpty(vungMien))
            {
                danhSach = danhSach.Where(m => vungMien.Trim().Contains(m.VungMien.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // Đồng bộ trạng thái Active cho các nút bấm ngoài View
            ViewBag.VungMienHienTai = vungMien;
            return View(danhSach);
        }

        public IActionResult Details(int id)
        {
            var monAn = DataMockup.DanhSachMonAn.FirstOrDefault(m => m.Id == id);
            if (monAn == null)
            {
                return NotFound();
            }
            return View(monAn);
        }
    }
}