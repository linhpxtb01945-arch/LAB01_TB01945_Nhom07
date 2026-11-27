using FirstTests.Config;
using FirstTests.Utilities;

namespace FirstTests;

// [SetUpFixture] đặt ở namespace GỐC (FirstTests) nên bao trùm MỌI class test bên trong.
// [OneTimeTearDown] chạy MỘT LẦN, sau khi tất cả ca test (kể cả chạy song song) đã xong.
// Lúc đó mới xuất file Excel, nhờ vậy file chứa kết quả của cả lần chạy.
[SetUpFixture]
public class RunReportSetup
{
    [OneTimeTearDown]
    public void XuatFileExcelTestCase()
    {
        try
        {
            var ketQua = TestResultStore.LayTatCa();

            if (ketQua.Count == 0)
            {
                return;
            }

            // bin/Debug/netX.0 -> lên 3 cấp là thư mục project, giống ScreenshotHelper
            string thuMuc = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "reports"));

            string duongDan = TestCaseExcelExporter.Xuat(ketQua, ConfigReader.Load(), thuMuc);

            Log.Info($"Đã xuất file Excel test case ({ketQua.Count} ca): {duongDan}");
        }
        catch (Exception ex)
        {
            // Báo cáo là cơ chế hỗ trợ: lỗi xuất file KHÔNG được làm hỏng kết quả test
            Log.Warn($"Không xuất được file Excel: {ex.Message}");
        }
    }
}
