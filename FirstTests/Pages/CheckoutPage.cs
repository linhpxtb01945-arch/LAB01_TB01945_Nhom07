using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FirstTests.Pages
{
    // Trang thanh toán của saucedemo: nhập thông tin -> xác nhận -> hoàn tất
    public class CheckoutPage : BasePage
    {
        // Thời gian chờ ngắn dùng cho hàm trả lời CÓ/KHÔNG (giống InventoryPage)
        private const int GiayChoNgan = 3;

        // Locator private: file test KHÔNG thấy, KHÔNG cần biết
        private readonly By oTen =
            By.Id("first-name");

        private readonly By oHo =
            By.Id("last-name");

        private readonly By oMaBuuChinh =
            By.Id("postal-code");

        private readonly By nutTiepTuc =
            By.Id("continue");

        private readonly By nutHoanTat =
            By.Id("finish");

        private readonly By thongBaoLoi =
            By.CssSelector("[data-test='error']");

        private readonly By tieuDeTrang =
            By.ClassName("title");

        private readonly By loiCamOn =
            By.CssSelector("[data-test='complete-header']");

        public CheckoutPage(IWebDriver driver) : base(driver)
        {
        }

        // Điền 3 ô thông tin; ô nào truyền chuỗi rỗng thì BỎ TRỐNG (để test ca lỗi)
        public CheckoutPage NhapThongTin(string ten, string ho, string maBuuChinh)
        {
            Dien(oTen, ten);
            Dien(oHo, ho);
            Dien(oMaBuuChinh, maBuuChinh);

            return this;
        }

        // Bấm Continue và ở lại đối tượng này (kết quả là sang bước 2 hoặc hiện lỗi)
        public CheckoutPage BamTiepTuc()
        {
            // [Lab 8] Hiệu ứng hợp lệ có HAI khả năng: sang bước xác nhận, hoặc ở lại và báo lỗi thiếu trường
            ClickChoDenKhi(
                nutTiepTuc,
                d => d.Url.Contains("checkout-step-two.html") || d.FindElements(thongBaoLoi).Count > 0
            );

            return this;
        }

        // Hàm trả về bool thì PHẢI trả lời được cả "KHÔNG":
        // chưa sang được bước xác nhận là một CÂU TRẢ LỜI (false), không phải sự cố.
        public bool DaSangBuocXacNhan()
        {
            var choNgan = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(GiayChoNgan)
            );

            try
            {
                return choNgan.Until(d => d.Url.Contains("checkout-step-two.html"));
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // Bấm Finish rồi chờ trang hoàn tất tải xong (tránh đọc nhầm tiêu đề trang cũ)
        public CheckoutPage HoanTat()
        {
            // [Lab 8] ClickChoDenKhi đã chờ tới khi URL sang trang hoàn tất
            ClickChoDenKhi(
                nutHoanTat,
                d => d.Url.Contains("checkout-complete.html") && d.FindElements(loiCamOn).Count > 0
            );

            return this;
        }

        // Thông báo lỗi khi nhập thiếu thông tin
        public string LayThongBaoLoi()
        {
            return Tim(thongBaoLoi).Text;
        }

        // Tiêu đề của trang hiện tại (Checkout: Complete! sau khi hoàn tất)
        public string LayTieuDeTrang()
        {
            return Tim(tieuDeTrang).Text;
        }

        // Lời cảm ơn trên trang hoàn tất
        public string LayLoiCamOn()
        {
            return Tim(loiCamOn).Text;
        }

        // Dùng chung cho 3 ô: bỏ qua nếu rỗng, còn lại thì xóa cũ rồi gõ mới
        private void Dien(By oNhap, string giaTri)
        {
            if (string.IsNullOrEmpty(giaTri))
            {
                return;
            }

            // [Lab 8] NhapChu (BasePage) gõ rồi kiểm tra ô đã nhận đúng giá trị
            NhapChu(oNhap, giaTri);
        }
    }
}
