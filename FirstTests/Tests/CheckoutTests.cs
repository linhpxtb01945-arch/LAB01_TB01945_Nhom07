using System.Text.Json;
using FirstTests.Core;
using FirstTests.Data;
using FirstTests.Pages;
using NUnit.Framework;

namespace FirstTests.Tests
{
    [Category("Checkout")]
    public class CheckoutTests : BaseTest
    {
        // Dữ liệu ca BIÊN và ca LỖI nằm trong Data/checkout_cases.json:
        // thêm một ca chỉ cần thêm một khối JSON, không phải viết thêm code.
        private static IEnumerable<TestCaseData> DocCa(string nhom)
        {
            // AppContext.BaseDirectory trỏ đúng bin/Debug/..., nơi csproj đã chép file JSON ra
            string duongDan = Path.Combine(AppContext.BaseDirectory, "Data", "checkout_cases.json");

            var tuyChon = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            List<CheckoutCase> boDuLieu =
                JsonSerializer.Deserialize<List<CheckoutCase>>(File.ReadAllText(duongDan), tuyChon)
                ?? throw new InvalidOperationException("checkout_cases.json rỗng hoặc sai định dạng");

            foreach (CheckoutCase ca in boDuLieu.Where(c => c.Nhom == nhom))
            {
                TestCaseData du = nhom == "loi"
                    ? new TestCaseData(ca.Ten, ca.Ho, ca.MaBuuChinh, ca.ThongBaoLoi)
                    : new TestCaseData(ca.Ten, ca.Ho, ca.MaBuuChinh);

                yield return du.SetName(ca.TenCa);
            }
        }

        private static IEnumerable<TestCaseData> CaBien() => DocCa("bien");

        private static IEnumerable<TestCaseData> CaLoi() => DocCa("loi");

        // Bước chuẩn bị chung: đăng nhập -> thêm balo -> mở giỏ -> bấm Checkout
        // Tái dùng LoginPage, InventoryPage, CartPage; test KHÔNG chạm vào driver.
        private CheckoutPage DenTrangThongTin()
        {
            return new LoginPage(driver)
                .DangNhap(cfg.TaiKhoan, cfg.MatKhau)
                .ThemBaloVaoGio()
                .MoGioHang()
                .BamThanhToan();
        }

        // CA THƯỜNG: luồng đặt hàng trọn vẹn
        [Test]
        [Category("Smoke")]
        public void Checkout_ThongTinHopLe_DatHangThanhCong()
        {
            CheckoutPage trang = DenTrangThongTin()
                .NhapThongTin("John", "Doe", "10000")
                .BamTiepTuc();

            Assert.That(trang.DaSangBuocXacNhan(), Is.True,
                "Thông tin hợp lệ phải sang được bước xác nhận.");

            trang.HoanTat();

            Assert.That(trang.LayTieuDeTrang(), Is.EqualTo("Checkout: Complete!"));
            Assert.That(trang.LayLoiCamOn(), Is.EqualTo("Thank you for your order!"));
        }

        // CA BIÊN: dữ liệu ngắn nhất / có ký tự đặc biệt và tiếng Việt vẫn được chấp nhận
        [TestCaseSource(nameof(CaBien))]
        public void Checkout_DuLieuBien_VanSangBuocXacNhan(string ten, string ho, string ma)
        {
            CheckoutPage trang = DenTrangThongTin()
                .NhapThongTin(ten, ho, ma)
                .BamTiepTuc();

            Assert.That(trang.DaSangBuocXacNhan(), Is.True,
                $"Dữ liệu biên ({ten} | {ho} | {ma}) phải được chấp nhận.");
        }

        // CA LỖI: thiếu thông tin -> đúng thông báo, vẫn ở bước nhập
        [TestCaseSource(nameof(CaLoi))]
        public void Checkout_ThieuThongTin_HienLoiDung(string ten, string ho, string ma, string loiMongDoi)
        {
            CheckoutPage trang = DenTrangThongTin()
                .NhapThongTin(ten, ho, ma)
                .BamTiepTuc();

            Assert.That(trang.LayThongBaoLoi(), Is.EqualTo(loiMongDoi));
            Assert.That(trang.LayUrlHienTai(), Does.Contain("checkout-step-one.html"),
                "Thiếu thông tin thì phải ở lại bước nhập.");
        }
    }
}
