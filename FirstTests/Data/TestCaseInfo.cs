namespace FirstTests.Data;

// Mô tả một test case để đưa vào file Excel. Ánh xạ với testcase_info.json.
// Khóa của JSON là TÊN HÀM test; chuỗi có thể chứa {0}, {1}... (giá trị tham số của ca test)
// hoặc {2?A|B} (nếu tham số số 2 là bool thì lấy A khi true, B khi false).
public class TestCaseInfo
{
    public string MoTa          { get; set; } = "";
    public string Buoc          { get; set; } = "";
    public string KetQuaMongDoi { get; set; } = "";
}
