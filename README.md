# FirstTests — Framework kiểm thử tự động cho SauceDemo

[![Chay test tu dong](https://github.com/linhpxtb01945-arch/LAB01_TB01945_Nhom07/actions/workflows/tests.yml/badge.svg)](https://github.com/linhpxtb01945-arch/LAB01_TB01945_Nhom07/actions/workflows/tests.yml)

Framework kiểm thử giao diện tự động (end-to-end) cho website [saucedemo.com](https://www.saucedemo.com/), viết bằng C# / .NET 10 / NUnit / Selenium WebDriver theo mô hình Page Object Model. Mỗi lần chạy test, framework tự xuất một **file Excel** liệt kê test case và kết quả PASS/FAIL.

## Công nghệ sử dụng

- **.NET 10, C#, NUnit 4** — chạy test; dữ liệu nạp qua `[TestCaseSource]`
- **Selenium WebDriver 4** — điều khiển trình duyệt
- **Page Object Model** — `BasePage`, `LoginPage`, `InventoryPage`, `CartPage`, `CheckoutPage`, ...
- **Đa trình duyệt** — Chrome / Firefox / Edge, chọn trong cấu hình
- **Cấu hình tách file** — `appsettings.json` (URL, trình duyệt, timeout, headless, tài khoản demo); ghi đè được bằng biến môi trường `TEST_...`
- **Data-Driven** — dữ liệu test nằm trong `users.json` và `checkout_cases.json`
- **Chạy song song** — theo class (`ParallelScope.Fixtures`, tối đa 4 luồng)
- **Logging và báo cáo** — nhật ký có giờ và số luồng, ảnh chụp tự động khi test rớt, báo cáo `.trx`, file Excel test case (ClosedXML)
- **CI** — GitHub Actions chạy toàn bộ test khi push và khi mở Pull Request vào `main`

## Cấu trúc thư mục

```text
LAB01_TB01945_Nhom07/
├── .github/workflows/tests.yml   # CI: chạy test tự động
├── docs/                         # Tài liệu: hướng dẫn, thẩm định AI
└── FirstTests/
    ├── Config/                   # appsettings.json, ConfigReader, TestConfig
    ├── Core/                     # BaseTest (mở/đóng driver, ghi kết quả), DriverFactory
    ├── Pages/                    # Page Object: BasePage (hàm chờ), LoginPage, ...
    ├── Data/                     # users.json, checkout_cases.json, testcase_info.json
    ├── Utilities/                # Log, ScreenshotHelper, TestCaseExcelExporter
    ├── Tests/                    # Các lớp test (chỉ kế thừa BaseTest)
    ├── Tools/                    # trx-to-html.ps1: đổi .trx thành báo cáo HTML
    ├── AssemblyInfo.cs           # Bật chạy song song
    └── RunReportSetup.cs         # Cuối lần chạy: xuất file Excel test case
```

## Cách chạy

Yêu cầu: **.NET SDK 10** và **Google Chrome** (hoặc Firefox / Edge). Selenium tự tải driver phù hợp.

```powershell
git clone https://github.com/linhpxtb01945-arch/LAB01_TB01945_Nhom07.git
cd LAB01_TB01945_Nhom07/FirstTests
dotnet restore
dotnet test
```

Chạy riêng một nhóm test:

```powershell
dotnet test --filter "Category=Smoke"
dotnet test --filter "Category=Checkout"
```

Xuất báo cáo `.trx` như trên CI:

```powershell
dotnet test --logger "trx;LogFileName=ketqua.trx" --results-directory ./ketqua
```

Đổi trình duyệt hoặc chế độ chạy ẩn mà không sửa file:

```powershell
$env:TEST_Browser = "firefox"
$env:TEST_Headless = "false"
dotnet test
```

## File Excel test case

Sau mỗi lần `dotnet test`, file Excel được tạo trong `FirstTests/reports/`:

- `TestCases_<ngày>_<giờ>.xlsx` — bản lưu theo từng lần chạy
- `TestCases_MoiNhat.xlsx` — luôn là lần chạy gần nhất

File có 2 sheet: **TestCases** (mã TC, nhóm, mô tả, các bước, dữ liệu đầu vào, kết quả mong đợi, kết quả thực tế, PASS/FAIL, thời gian) và **TongHop** (tổng số ca, tỷ lệ đạt, thống kê theo nhóm). Phần mô tả bước và kết quả mong đợi lấy từ `Data/testcase_info.json`; thêm test mới thì thêm một mục vào file này.

Trên CI, thư mục `reports/` được lưu thành artifact `ket-qua-test` của mỗi lần chạy workflow.

## Ảnh minh họa

Báo cáo test:

![Bao cao test](FirstTests/screenshots/Lab08_bao_cao_test.png)

File Excel test case:

![File Excel test case](FirstTests/screenshots/Lab08_bao_cao_excel.png)

CI chạy trên GitHub Actions:

![CI xanh](FirstTests/screenshots/Lab08_ci_xanh.png)

## Phần dùng AI

AI được dùng để sinh bộ test case và code Page Object (Lab 7). Mọi kết quả đều được đối chiếu với trang thật trước khi giữ lại. Xem [README_Lab07.md](FirstTests/README_Lab07.md) và [docs/THAM_DINH_AI.md](docs/THAM_DINH_AI.md).

## Ghi chú

Dự án phục vụ học tập môn SOF3091 — Kiểm thử nâng cao cùng AI (.NET), FPT Polytechnic. Trang saucedemo.com là môi trường demo công khai cho phép kiểm thử. Tài khoản trong cấu hình là tài khoản demo do chính trang này công bố, không phải thông tin bí mật.

Tác giả: Phùng Xuân Linh — Nhóm 07.
