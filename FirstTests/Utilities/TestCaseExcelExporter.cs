using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using FirstTests.Config;
using FirstTests.Data;

namespace FirstTests.Utilities;

// Xuất kết quả chạy test ra file Excel (.xlsx) gồm 2 sheet:
//   - TestCases: danh sách test case + kết quả (PASS/FAIL/SKIP)
//   - TongHop  : tổng hợp số ca, tỷ lệ đạt, thống kê theo nhóm
public static class TestCaseExcelExporter
{
    private static readonly string[] TieuDeCot =
    {
        "STT", "Mã TC", "Nhóm", "Tên test case", "Mô tả", "Các bước thực hiện",
        "Dữ liệu đầu vào", "Kết quả mong đợi", "Kết quả thực tế", "Trạng thái",
        "Thời gian (giây)", "Thời điểm chạy", "Trình duyệt"
    };

    private static readonly double[] DoRongCot =
    {
        6, 9, 16, 38, 40, 55, 34, 45, 45, 12, 12, 20, 12
    };

    private const int CotTrangThai = 10;

    // Trả về đường dẫn file đã tạo
    public static string Xuat(IReadOnlyList<TestResultRow> ketQua, TestConfig cfg, string thuMucDich)
    {
        var thongTin = DocThongTinCaTest();

        // Sắp theo class rồi theo tên để mã TC01, TC02... ổn định giữa các lần chạy
        var cacDong = ketQua
            .OrderBy(d => d.LopTest, StringComparer.Ordinal)
            .ThenBy(d => d.TenTest, StringComparer.Ordinal)
            .ToList();

        Directory.CreateDirectory(thuMucDich);
        string duongDan = Path.Combine(thuMucDich, $"TestCases_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

        using (var sach = new XLWorkbook())
        {
            VietSheetTestCases(sach, cacDong, thongTin, cfg);
            VietSheetTongHop(sach, cacDong, cfg);
            sach.SaveAs(duongDan);
        }

        // Bản "mới nhất" có tên cố định để luôn mở được đúng file vừa chạy
        try
        {
            File.Copy(duongDan, Path.Combine(thuMucDich, "TestCases_MoiNhat.xlsx"), overwrite: true);
        }
        catch (IOException)
        {
            // File mới nhất đang mở trong Excel thì bỏ qua, file có dấu thời gian vẫn đủ
        }

        return duongDan;
    }

    private static void VietSheetTestCases(
        XLWorkbook sach,
        List<TestResultRow> cacDong,
        Dictionary<string, TestCaseInfo> thongTin,
        TestConfig cfg)
    {
        var ws = sach.Worksheets.Add("TestCases");

        for (int c = 0; c < TieuDeCot.Length; c++)
        {
            ws.Cell(1, c + 1).Value = TieuDeCot[c];
            ws.Column(c + 1).Width = DoRongCot[c];
        }

        var tieuDe = ws.Range(1, 1, 1, TieuDeCot.Length);
        tieuDe.Style.Font.Bold = true;
        tieuDe.Style.Font.FontColor = XLColor.White;
        tieuDe.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F3864");
        tieuDe.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        tieuDe.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(1).Height = 30;

        int hang = 2;
        int stt = 1;

        foreach (TestResultRow d in cacDong)
        {
            thongTin.TryGetValue(d.TenHam, out TestCaseInfo? tt);

            ws.Cell(hang, 1).Value = stt;
            Ghi(ws.Cell(hang, 2), $"TC{stt:00}");
            Ghi(ws.Cell(hang, 3), string.Join(", ", d.Nhom.Where(n => n.Length > 0).Distinct()));
            Ghi(ws.Cell(hang, 4), d.TenTest);
            Ghi(ws.Cell(hang, 5), tt != null ? DienMau(tt.MoTa, d.ThamSo) : d.TenTest);
            Ghi(ws.Cell(hang, 6), tt != null ? DienMau(tt.Buoc, d.ThamSo) : "(chưa mô tả trong testcase_info.json)");
            Ghi(ws.Cell(hang, 7), GhepDuLieuVao(d.ThamSo));
            Ghi(ws.Cell(hang, 8), tt != null ? DienMau(tt.KetQuaMongDoi, d.ThamSo) : "Xem các Assert trong code test");
            Ghi(ws.Cell(hang, 9), KetQuaThucTe(d));
            Ghi(ws.Cell(hang, CotTrangThai), d.TrangThai);
            ws.Cell(hang, 11).Value = Math.Round(d.GiayChay, 1);
            Ghi(ws.Cell(hang, 12), d.BatDau.ToString("dd/MM/yyyy HH:mm:ss"));
            Ghi(ws.Cell(hang, 13), cfg.Browser);

            var oTrangThai = ws.Cell(hang, CotTrangThai);
            oTrangThai.Style.Font.Bold = true;
            oTrangThai.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            oTrangThai.Style.Fill.BackgroundColor = XLColor.FromHtml(MauTrangThai(d.TrangThai));

            hang++;
            stt++;
        }

        if (hang > 2)
        {
            var thanBang = ws.Range(2, 1, hang - 1, TieuDeCot.Length);
            thanBang.Style.Alignment.WrapText = true;
            thanBang.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
            thanBang.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            thanBang.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        }

        ws.SheetView.FreezeRows(1);
        ws.Range(1, 1, Math.Max(hang - 1, 1), TieuDeCot.Length).SetAutoFilter();
    }

    private static void VietSheetTongHop(XLWorkbook sach, List<TestResultRow> cacDong, TestConfig cfg)
    {
        var ws = sach.Worksheets.Add("TongHop");
        ws.Column(1).Width = 34;
        ws.Column(2).Width = 22;
        ws.Column(3).Width = 12;
        ws.Column(4).Width = 12;

        int tong = cacDong.Count;
        int dat = cacDong.Count(d => d.TrangThai == "PASS");
        int rot = cacDong.Count(d => d.TrangThai == "FAIL");
        int boQua = tong - dat - rot;

        DateTime batDau = cacDong.Count > 0 ? cacDong.Min(d => d.BatDau) : DateTime.Now;
        DateTime ketThuc = cacDong.Count > 0
            ? cacDong.Max(d => d.BatDau.AddSeconds(d.GiayChay))
            : DateTime.Now;

        bool trenCi = Environment.GetEnvironmentVariable("GITHUB_ACTIONS") == "true";

        ws.Cell(1, 1).Value = "BÁO CÁO KẾT QUẢ CHẠY TEST";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;

        int hang = 3;

        DongChu(ws, ref hang, "Dự án", "FirstTests (Selenium + NUnit, SauceDemo)");
        DongChu(ws, ref hang, "Ngày giờ xuất báo cáo", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
        DongChu(ws, ref hang, "Môi trường chạy", trenCi ? "GitHub Actions" : "Máy cá nhân");
        DongChu(ws, ref hang, "Website kiểm thử", cfg.BaseUrl);
        DongChu(ws, ref hang, "Trình duyệt", cfg.Browser + (cfg.Headless ? " (headless)" : ""));
        DongSo(ws, ref hang, "Tổng số ca", tong);
        DongSo(ws, ref hang, "PASS", dat);
        DongSo(ws, ref hang, "FAIL", rot);
        DongSo(ws, ref hang, "SKIP", boQua);
        DongSo(ws, ref hang, "Thời gian chạy thực tế (giây)", Math.Round((ketThuc - batDau).TotalSeconds, 1));
        DongSo(ws, ref hang, "Tổng thời gian các ca (giây)", Math.Round(cacDong.Sum(d => d.GiayChay), 1));

        ws.Cell(hang, 1).Value = "Tỷ lệ đạt";
        ws.Cell(hang, 1).Style.Font.Bold = true;
        ws.Cell(hang, 2).Value = tong == 0 ? 0 : (double)dat / tong;
        ws.Cell(hang, 2).Style.NumberFormat.Format = "0.0%";
        ws.Cell(hang, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        hang += 2;

        ws.Cell(hang, 1).Value = "Thống kê theo nhóm (một ca có thể thuộc nhiều nhóm)";
        ws.Cell(hang, 1).Style.Font.Bold = true;
        hang++;

        string[] tieuDeNhom = { "Nhóm", "Tổng", "PASS", "FAIL" };
        for (int c = 0; c < tieuDeNhom.Length; c++)
        {
            var o = ws.Cell(hang, c + 1);
            o.Value = tieuDeNhom[c];
            o.Style.Font.Bold = true;
            o.Style.Font.FontColor = XLColor.White;
            o.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F3864");
        }
        hang++;

        var theoNhom = cacDong
            .SelectMany(d => d.Nhom.Where(n => n.Length > 0).Distinct().Select(n => (Nhom: n, Dong: d)))
            .GroupBy(x => x.Nhom)
            .OrderBy(g => g.Key, StringComparer.Ordinal);

        foreach (var g in theoNhom)
        {
            Ghi(ws.Cell(hang, 1), g.Key);
            ws.Cell(hang, 2).Value = g.Count();
            ws.Cell(hang, 3).Value = g.Count(x => x.Dong.TrangThai == "PASS");
            ws.Cell(hang, 4).Value = g.Count(x => x.Dong.TrangThai == "FAIL");
            hang++;
        }
    }

    // ---------- Hàm phụ ----------

    // Một dòng "tên mục - giá trị chữ" của sheet tổng hợp
    private static void DongChu(IXLWorksheet ws, ref int hang, string ten, string giaTri)
    {
        ws.Cell(hang, 1).Value = ten;
        ws.Cell(hang, 1).Style.Font.Bold = true;
        Ghi(ws.Cell(hang, 2), giaTri);
        ws.Cell(hang, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        hang++;
    }

    // Một dòng "tên mục - giá trị số" của sheet tổng hợp (giữ kiểu số để Excel tính được)
    private static void DongSo(IXLWorksheet ws, ref int hang, string ten, double giaTri)
    {
        ws.Cell(hang, 1).Value = ten;
        ws.Cell(hang, 1).Style.Font.Bold = true;
        ws.Cell(hang, 2).Value = giaTri;
        ws.Cell(hang, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        hang++;
    }

    // Đọc Data/testcase_info.json; không đọc được thì trả về rỗng (file Excel vẫn được tạo)
    private static Dictionary<string, TestCaseInfo> DocThongTinCaTest()
    {
        try
        {
            string duongDan = Path.Combine(AppContext.BaseDirectory, "Data", "testcase_info.json");
            var tuyChon = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var duLieu = JsonSerializer.Deserialize<Dictionary<string, TestCaseInfo>>(
                File.ReadAllText(duongDan), tuyChon);

            return duLieu ?? new Dictionary<string, TestCaseInfo>();
        }
        catch (Exception ex)
        {
            Log.Warn($"Không đọc được testcase_info.json: {ex.Message}");

            return new Dictionary<string, TestCaseInfo>();
        }
    }

    // Thay {0}, {1}... bằng giá trị tham số; {i?A|B} chọn A hoặc B theo tham số bool thứ i
    private static string DienMau(string mau, object?[] thamSo)
    {
        if (string.IsNullOrEmpty(mau)) return "";

        string ketQua = Regex.Replace(mau, @"\{(\d+)\?([^|}]*)\|([^}]*)\}", m =>
        {
            int i = int.Parse(m.Groups[1].Value);

            if (i < thamSo.Length && thamSo[i] is bool giaTri)
            {
                return giaTri ? m.Groups[2].Value : m.Groups[3].Value;
            }

            return m.Value;
        });

        return Regex.Replace(ketQua, @"\{(\d+)\}", m =>
        {
            int i = int.Parse(m.Groups[1].Value);

            return i < thamSo.Length ? RutGon(thamSo[i]?.ToString() ?? "") : m.Value;
        });
    }

    private static string GhepDuLieuVao(object?[] thamSo)
    {
        if (thamSo.Length == 0) return "(không có)";

        return string.Join(" | ", thamSo.Select(x =>
        {
            string chu = x?.ToString() ?? "";

            return chu.Length == 0 ? "(trống)" : RutGon(chu);
        }));
    }

    private static string RutGon(string chu)
    {
        return chu.Length > 60 ? chu.Substring(0, 60) + $"… ({chu.Length} ký tự)" : chu;
    }

    private static string KetQuaThucTe(TestResultRow d)
    {
        return d.TrangThai switch
        {
            "PASS" => "Đúng như mong đợi",
            "FAIL" => string.IsNullOrWhiteSpace(d.ThongBao) ? "Không đạt" : d.ThongBao,
            _      => string.IsNullOrWhiteSpace(d.ThongBao) ? "Bỏ qua" : d.ThongBao
        };
    }

    private static string MauTrangThai(string trangThai)
    {
        return trangThai switch
        {
            "PASS" => "#C6EFCE",
            "FAIL" => "#FFC7CE",
            _      => "#D9D9D9"
        };
    }

    // Ghi chuỗi vào ô: bỏ ký tự điều khiển (làm hỏng file xlsx), cắt bớt chuỗi quá dài,
    // và chặn "Excel injection" (chuỗi bắt đầu bằng = + - @ sẽ bị Excel coi là công thức)
    private static void Ghi(IXLCell o, string? chu)
    {
        o.Value = LamSach(chu);
    }

    private static string LamSach(string? chu)
    {
        if (string.IsNullOrEmpty(chu)) return "";

        var sb = new StringBuilder(chu.Length);
        foreach (char ky in chu)
        {
            if (ky >= ' ' || ky == '\n' || ky == '\r' || ky == '\t')
            {
                sb.Append(ky);
            }
        }

        string ketQua = sb.ToString();

        if (ketQua.Length > 2000)
        {
            ketQua = ketQua.Substring(0, 2000) + "…";
        }

        if (ketQua.Length > 0 && "=+-@".IndexOf(ketQua[0]) >= 0)
        {
            ketQua = " " + ketQua;
        }

        return ketQua;
    }
}
