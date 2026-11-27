namespace FirstTests.Data;

// Ánh xạ với checkout_cases.json. Tên thuộc tính PHẢI khớp khóa JSON.
public class CheckoutCase
{
    public string TenCa       { get; set; } = "";   // tên hiển thị của ca test (phải DUY NHẤT)
    public string Nhom        { get; set; } = "";   // "bien" hoặc "loi"
    public string Ten         { get; set; } = "";
    public string Ho          { get; set; } = "";
    public string MaBuuChinh  { get; set; } = "";
    public string ThongBaoLoi { get; set; } = "";   // chỉ dùng cho nhóm "loi"
}
