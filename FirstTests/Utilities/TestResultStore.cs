using System.Collections.Concurrent;

namespace FirstTests.Utilities;

// Một dòng kết quả của một ca test (một dòng trong file Excel)
public class TestResultRow
{
    public string LopTest          { get; set; } = "";
    public string TenTest          { get; set; } = "";
    public string TenHam           { get; set; } = "";
    public List<string> Nhom       { get; set; } = new();
    public object?[] ThamSo        { get; set; } = Array.Empty<object?>();
    public string TrangThai        { get; set; } = "";   // PASS / FAIL / SKIP
    public string ThongBao         { get; set; } = "";
    public double GiayChay         { get; set; }
    public DateTime BatDau         { get; set; }
}

// Kho gom kết quả của TẤT CẢ ca test trong một lần chạy.
// ConcurrentBag an toàn khi nhiều class test chạy song song (Bài 6).
public static class TestResultStore
{
    private static readonly ConcurrentBag<TestResultRow> cacDong = new();

    public static void Them(TestResultRow dong) => cacDong.Add(dong);

    public static List<TestResultRow> LayTatCa() => cacDong.ToList();
}
