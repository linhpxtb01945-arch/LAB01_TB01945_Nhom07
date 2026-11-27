using System.Diagnostics;
using FirstTests.Config;
using FirstTests.Utilities;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;

namespace FirstTests.Core;

public abstract class BaseTest
{
    // Field thường (KHÔNG static): mỗi class test có đối tượng riêng nên có driver riêng
    protected IWebDriver driver = null!;
    protected TestConfig cfg    = null!;

    // [Lab 8] Đo thời gian chạy của từng ca để ghi vào file Excel
    private Stopwatch dongHo = new();
    private DateTime thoiDiemBatDau;

    // Ghi mốc bắt đầu -> đọc config -> tạo driver -> mở URL
    [SetUp]
    public void BaseSetup()
    {
        thoiDiemBatDau = DateTime.Now;
        dongHo = Stopwatch.StartNew();

        Log.Info($"===== BẮT ĐẦU: {TestContext.CurrentContext.Test.Name} =====");

        cfg    = ConfigReader.Load();
        driver = DriverFactory.Create(cfg);
        Log.Info($"Mở {cfg.Browser} (headless={cfg.Headless}), tới {cfg.BaseUrl}");

        // KHÔNG gọi Maximize(): ở chế độ headless nó vô nghĩa.
        // Kích thước đã đặt trong DriverFactory nên headed và headless giống nhau.
        driver.Navigate().GoToUrl(cfg.BaseUrl);
    }

    // Ghi kết quả (OK/RỚT) -> chụp ảnh khi rớt -> luôn đóng trình duyệt
    [TearDown]
    public void BaseTearDown()
    {
        string ten = TestContext.CurrentContext.Test.Name;

        try
        {
            var ketQua = TestContext.CurrentContext.Result;

            if (ketQua.Outcome.Status == TestStatus.Failed)
            {
                Log.Error($"RỚT: {ten} | {DongDau(ketQua.Message)}");
                ScreenshotHelper.Chup(driver);
            }
            else if (ketQua.Outcome.Status == TestStatus.Passed)
            {
                Log.Info($"XONG: OK - {ten}");
            }
            else
            {
                Log.Warn($"XONG: {ketQua.Outcome.Status} - {ten}");
            }

            GhiNhanKetQua(ketQua.Outcome.Status, ketQua.Message);
        }
        finally
        {
            // finally: ghi log hay chụp ảnh lỗi KHÔNG được ngăn việc đóng trình duyệt
            driver?.Quit();
            driver?.Dispose();
        }
    }

    // [Lab 8] Gom kết quả của ca test này vào kho chung; cuối lần chạy sẽ xuất ra file Excel
    private void GhiNhanKetQua(TestStatus trangThai, string? thongBao)
    {
        try
        {
            var test = TestContext.CurrentContext.Test;
            var cacNhom = new List<string>();

            // Nhóm gắn trên class (vd [Category("Login")])
            foreach (CategoryAttribute nhom in GetType().GetCustomAttributes(typeof(CategoryAttribute), true))
            {
                cacNhom.Add(nhom.Name);
            }

            // Nhóm gắn trên chính hàm test
            if (test.Properties.ContainsKey("Category"))
            {
                foreach (object? nhom in test.Properties["Category"])
                {
                    cacNhom.Add(nhom?.ToString() ?? "");
                }
            }

            TestResultStore.Them(new TestResultRow
            {
                LopTest   = GetType().Name,
                TenTest   = test.Name,
                TenHam    = test.MethodName ?? test.Name,
                Nhom      = cacNhom,
                ThamSo    = test.Arguments,
                TrangThai = trangThai switch
                {
                    TestStatus.Passed => "PASS",
                    TestStatus.Failed => "FAIL",
                    _                 => "SKIP"
                },
                ThongBao  = thongBao ?? "",
                GiayChay  = dongHo.Elapsed.TotalSeconds,
                BatDau    = thoiDiemBatDau
            });
        }
        catch (Exception ex)
        {
            // Ghi nhận kết quả là cơ chế hỗ trợ: không được làm hỏng ca test
            Log.Warn($"Không ghi nhận được kết quả vào báo cáo Excel: {ex.Message}");
        }
    }

    // Chỉ lấy dòng đầu của thông báo lỗi cho nhật ký gọn
    private static string DongDau(string? thongBao)
    {
        return (thongBao ?? "").Split('\n')[0].Trim();
    }
}
