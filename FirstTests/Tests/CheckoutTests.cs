using FirstTests.Core;
using FirstTests.Pages;
using NUnit.Framework;

namespace FirstTests.Tests
{
    [Category("Checkout")]
    public class CheckoutTests : BaseTest
    {
        // Bước chuẩn bị chung: đăng nhập -> thêm balo -> mở giỏ -> bấm Checkout
        // Tái dùng LoginPage, InventoryPage, CartPage; test KHÔNG chạm vào driver.
        private CheckoutPage DenTrangThongTin()
        {
            return new LoginPage(driver)
                .DangNhap("standard_user", "secret_sauce")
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
        [TestCase("A", "B", "1", TestName = "Checkout_Bien_MotKyTu")]
        [TestCase("Nguyễn @#$", "Văn A %^&", "70000", TestName = "Checkout_Bien_KyTuDacBietTiengViet")]
        public void Checkout_DuLieuBien_VanSangBuocXacNhan(string ten, string ho, string ma)
        {
            CheckoutPage trang = DenTrangThongTin()
                .NhapThongTin(ten, ho, ma)
                .BamTiepTuc();

            Assert.That(trang.DaSangBuocXacNhan(), Is.True,
                $"Dữ liệu biên ({ten} | {ho} | {ma}) phải được chấp nhận.");
        }

        // CA LỖI: thiếu thông tin -> đúng thông báo, vẫn ở bước nhập
        [TestCase("",     "Doe", "10000", "Error: First Name is required",  TestName = "Checkout_Loi_ThieuTen")]
        [TestCase("John", "",    "10000", "Error: Last Name is required",   TestName = "Checkout_Loi_ThieuHo")]
        [TestCase("John", "Doe", "",      "Error: Postal Code is required", TestName = "Checkout_Loi_ThieuMaBuuChinh")]
        [TestCase("",     "",    "",      "Error: First Name is required",  TestName = "Checkout_Loi_ThieuTatCa")]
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
