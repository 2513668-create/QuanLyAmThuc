using System;
using System.Collections.Generic;

namespace QuanLyAmThuc.Models
{
    public class MonAn
    {
        public int Id { get; set; }
        public string TenMon { get; set; }
        public string VungMien { get; set; } // Bắc, Trung, Nam
        public string DacSan { get; set; }  // Tỉnh thành đặc sản (Ví dụ: Hà Nội, Huế, Sài Gòn...)
        public string MoTa { get; set; }
        public string NguyenLieu { get; set; }
        public string HinhAnh { get; set; } // Đường dẫn URL ảnh trực tuyến
    }

    // Lớp chứa dữ liệu mẫu để hiển thị lên giao diện website
    public static class DataMockup
    {
        public static List<MonAn> DanhSachMonAn = new List<MonAn>()
        {
            // ================= MIỀN BẮC =================
            new MonAn
            {
                Id = 1,
                TenMon = "Phở Bò",
                VungMien = "Bắc",
                DacSan = "Hà Nội",
                MoTa = "Món ăn quốc hồn quốc túy của Việt Nam với nước dùng thanh ngọt tinh tế ninh từ xương ống bò hòa quyện cùng các loại gia vị thảo mộc.",
                NguyenLieu = "Bánh phở tươi, thịt bò phi lê, xương ống bò, quế, hồi, thảo quả, sá sùng, hành tây, hành lá, rau thơm.",
                HinhAnh = "https://fohlafood.vn/cdn/shop/articles/bi-quyet-nau-phi-bo-ngon-tuyet-dinh.webp?v=1734785797"
            },
            new MonAn
            {
                Id = 4,
                TenMon = "Bún Chả",
                VungMien = "Bắc",
                DacSan = "Hà Nội",
                MoTa = "Món ăn nức tiếng Hà Thành từng được tổng thống Mỹ Obama ghé thử. Điểm nhấn là chả viên và chả miếng nướng than hoa thơm phức, thả trong bát nước chấm chua ngọt kèm đu đủ xanh.",
                NguyenLieu = "Thịt ba chỉ, thịt nạc vai xay, bún sợi nhỏ, đu đủ xanh, cà rốt, nước mắm, dấm, tỏi, ớt, rau húng, tía tô.",
                HinhAnh = "https://cdn.zsoft.solutions/poseidon-web/app/media/uploaded-files/090724-bun-cha-ha-noi-buffet-poseidon-1.jpeg"
            },

            // ================= MIỀN TRUNG =================
            new MonAn
            {
                Id = 2,
                TenMon = "Bún Bò Huế",
                VungMien = "Trung",
                DacSan = "Thừa Thiên Huế",
                MoTa = "Món bún nước nổi tiếng của cố đô Huế, mang hương vị đậm đà, cay nồng nàn đặc trưng của mắm ruốc và sả.",
                NguyenLieu = "Bún sợi to, nạm bò, chả cua Huế, huyết heo, giò heo, mắm ruốc Huế, sả cây, ớt sa tế, hoa chuối bào.",
                HinhAnh = "https://file.hstatic.net/200000700229/article/bun-bo-hue-1_da318989e7c2493f9e2c3e010e722466.jpg"
            },
            new MonAn
            {
                Id = 5,
                TenMon = "Mì Quảng",
                VungMien = "Trung",
                DacSan = "Quảng Nam",
                MoTa = "Món ăn đặc sản mang linh hồn xứ Quảng. Sợi mì dày, mướt, ăn kèm với nước lèo cô đặc (nước nhưn) béo ngậy và bánh tráng nướng giòn rụm.",
                NguyenLieu = "Sợi mì Quảng (vàng hoặc trắng), thịt heo, tôm, gà, trứng cút, đậu phộng rang, bánh tráng mè, bắp chuối, cải non.",
                HinhAnh = "https://cooponline.vn/tin-tuc/wp-content/uploads/2025/10/mi-quang-mon-dac-san-dam-da-thom-lung-xu-quang.png"
            },

            // ================= MIỀN NAM =================
            new MonAn
            {
                Id = 3,
                TenMon = "Cơm Tấm Sườn Bì Chả",
                VungMien = "Nam",
                DacSan = "Sài Gòn",
                MoTa = "Món ăn sáng và tối đặc trưng của người dân miền Nam, nổi bật với đĩa cơm tấm thơm phức ăn kèm sườn nướng mật ong và nước mắm kẹo ngọt.",
                NguyenLieu = "Gạo tấm, sườn cốt lết heo, bì heo, thính gạo, chả trứng chưng, mỡ hành, đồ chua, nước mắm ngon.",
                HinhAnh = "https://i1-giadinh.vnecdn.net/2024/03/07/7-Hoan-thien-thanh-pham-1-6244-1709800134.jpg?w=1020&h=0&q=100&dpr=1&fit=crop&s=Y03-BsY4ORbpVkG4zm_DcA"
            },
            new MonAn
            {
                Id = 6,
                TenMon = "Lẩu Mắm Miền Tây",
                VungMien = "Nam",
                DacSan = "Cần Thơ",
                MoTa = "Món ăn hào sảng mang đậm hương vị sông nước miền Tây Nam Bộ, nước lẩu được nấu từ mắm cá linh hoặc cá sặc, ăn kèm với hàng chục loại rau đồng nội sinh động.",
                NguyenLieu = "Mắm cá linh/cá sặc, cá hú (hoặc cá lóc), tôm, mực, thịt ba chỉ, cà tím, rau nhút, rau muống, bông súng, bông điên điển.",
                HinhAnh = "https://dulich.tayninh.gov.vn/uploads/images/2025-03//110724-lau-mam-mien-tay-cung-buffet-poseidon-1-1.jpg"
            }
        };
    }
}