using OpenQA.Selenium;

namespace FirstTests.Pages
{
    public class CartPage : BasePage
    {
        private readonly By tenSanPham =
            By.CssSelector("[data-test='inventory-item-name']");

        // [Lab 7] Nút Checkout ở trang giỏ hàng
        private readonly By nutThanhToan =
            By.Id("checkout");

        public CartPage(IWebDriver driver) : base(driver)
        {
        }

        // Chờ trang giỏ hàng tải xong rồi lấy tên sản phẩm đầu tiên
        public string LayTenSanPhamDauTien()
        {
            wait.Until(d => d.Url.Contains("cart.html"));

            return wait.Until(d =>
            {
                var cacTen = d.FindElements(tenSanPham);

                return cacTen.Count > 0 ? cacTen[0].Text : null;
            });
        }

        // [Lab 7] Bấm Checkout và chuyển sang trang nhập thông tin thanh toán
        public CheckoutPage BamThanhToan()
        {
            // [Lab 8] Hiệu ứng chứng minh click đã ăn: URL đã sang bước nhập thông tin
            ClickChoDenKhi(nutThanhToan, d => d.Url.Contains("checkout-step-one.html"));

            return new CheckoutPage(driver);
        }
    }
}
