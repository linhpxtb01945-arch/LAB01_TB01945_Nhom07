using System;
using FirstTests.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FirstTests.Pages
{
    public abstract class BasePage
    {
        protected readonly IWebDriver driver;
        protected readonly WebDriverWait wait;

        // Khởi tạo WebDriver và Explicit Wait dùng chung cho mọi Page
        protected BasePage(IWebDriver driver)
        {
            this.driver = driver;

            // Timeout lấy từ appsettings.json (CI nâng lên 30s bằng biến môi trường TEST_TimeoutSeconds)
            wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(ConfigReader.Load().TimeoutSeconds)
            );

            // [Lab 8] Trong lúc chờ, BỎ QUA hai lỗi "chưa kịp" thay vì ném ngay:
            // - NoSuchElement: phần tử chưa kịp được vẽ ra.
            // - StaleElement: saucedemo là ứng dụng React, nó vẽ lại DOM liên tục nên
            //   phần tử tìm thấy ở giây trước có thể đã bị thay bằng node mới.
            // Đây là nguyên nhân test "xanh trên máy, đỏ trên CI".
            wait.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException)
            );
        }

        // Tìm phần tử KÈM chờ: chỉ trả về khi phần tử đã hiển thị
        protected IWebElement Tim(By locator)
        {
            return wait.Until(d =>
            {
                var element = d.FindElement(locator);

                return element.Displayed ? element : null;
            });
        }

        // Tìm phần tử KÈM chờ: phải hiển thị và bấm được (Enabled)
        protected IWebElement TimCoTheBam(By locator)
        {
            return wait.Until(d =>
            {
                var element = d.FindElement(locator);

                return element.Displayed && element.Enabled
                    ? element
                    : null;
            });
        }

        // [Lab 8] Click RỒI KIỂM TRA hiệu ứng; nếu click bị "rơi" thì click lại.
        // VÌ SAO CẦN: React có thể thay node cũ bằng node mới giữa lúc tìm và lúc click.
        // Selenium click vào node đã bị tháo khỏi DOM sẽ KHÔNG báo lỗi nhưng cũng KHÔNG có gì xảy ra.
        // Máy cá nhân nhanh nên ít gặp; CI chạy nhiều Chrome song song thì gặp thường xuyên.
        // Vì vậy chỉ chờ "phần tử có tồn tại" là chưa đủ, phải chờ KẾT QUẢ của cú click.
        protected void ClickChoDenKhi(By locator, Func<IWebDriver, bool> hieuUng, int soLanThu = 3)
        {
            for (int lan = 1; lan <= soLanThu; lan++)
            {
                // Chỉ lần cuối mới hạ xuống click bằng JS: ưu tiên click thật để giống người dùng.
                bool dungJs = lan == soLanThu;

                try
                {
                    var phanTu = TimCoTheBam(locator);

                    if (dungJs)
                    {
                        TestContext.Out.WriteLine(
                            $"[CANH BAO] Click thật vào {locator} không ăn -> chuyển sang click bằng JS.");
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", phanTu);
                    }
                    else
                    {
                        phanTu.Click();
                    }
                }
                catch (StaleElementReferenceException)
                {
                    continue;   // node bị thay ngay lúc click -> thử lại
                }
                catch (ElementClickInterceptedException)
                {
                    continue;   // có thứ gì che mất -> thử lại
                }

                if (ChoHieuUng(hieuUng))
                {
                    return;     // click đã ăn
                }
            }

            throw new WebDriverTimeoutException(
                $"Đã click {soLanThu} lần vào {locator} mà không thấy hiệu ứng mong đợi.");
        }

        // Chờ ngắn (5 giây) xem cú click vừa rồi có tạo ra hiệu ứng hay không
        private bool ChoHieuUng(Func<IWebDriver, bool> hieuUng)
        {
            var choNgan = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            choNgan.IgnoreExceptionTypes(
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException)
            );

            try
            {
                return choNgan.Until(hieuUng);
            }
            catch (WebDriverTimeoutException)
            {
                return false;   // click bị rơi -> để vòng lặp bên ngoài thử lại
            }
        }

        // [Lab 8] Nhập chữ RỒI KIỂM TRA ô đã nhận đúng giá trị.
        // Cùng lý do với ClickChoDenKhi: React vẽ lại ô input thì SendKeys cũng có thể mất trắng,
        // dẫn tới lỗi giả kiểu "First Name is required" dù test đã gõ tên.
        protected void NhapChu(By locator, string chu, int soLanThu = 3)
        {
            for (int lan = 1; lan <= soLanThu; lan++)
            {
                try
                {
                    var o = TimCoTheBam(locator);

                    if (lan == soLanThu)
                    {
                        TestContext.Out.WriteLine(
                            $"[CANH BAO] Gõ thật vào {locator} không ăn -> chuyển sang gán bằng JS.");
                        ((IJavaScriptExecutor)driver).ExecuteScript(JsGanGiaTriKieuReact, o, chu);
                    }
                    else
                    {
                        o.Clear();
                        o.SendKeys(chu);
                    }

                    if (o.GetDomProperty("value") == chu)
                    {
                        return;
                    }
                }
                catch (StaleElementReferenceException)
                {
                    // node bị thay giữa lúc gõ -> thử lại
                }
            }

            throw new WebDriverException($"Không nhập được '{chu}' vào {locator} sau {soLanThu} lần thử.");
        }

        // Gán giá trị cho ô input của React: không gán thẳng element.value vì React giữ state riêng.
        // Phải gọi setter gốc rồi tự bắn sự kiện input/change để React cập nhật state.
        private const string JsGanGiaTriKieuReact = @"
            var o = arguments[0], v = arguments[1];
            var setter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
            setter.call(o, v);
            o.dispatchEvent(new Event('input',  { bubbles: true }));
            o.dispatchEvent(new Event('change', { bubbles: true }));
        ";

        // Mở một trang của site the-internet; địa chỉ gốc lấy từ appsettings.json
        protected void MoTrangTheInternet(string duongDan)
        {
            string diaChiGoc = ConfigReader.Load().TheInternetUrl.TrimEnd('/');

            driver.Navigate().GoToUrl(diaChiGoc + "/" + duongDan);
        }

        // Hành vi dùng chung: test không cần chạm vào driver
        public string LayUrlHienTai()
        {
            return driver.Url;
        }

        public string LayTieuDeTrinhDuyet()
        {
            return driver.Title;
        }
    }
}
