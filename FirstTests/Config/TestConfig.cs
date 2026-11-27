namespace FirstTests.Config;

// Lớp ánh xạ với appsettings.json. Tên thuộc tính PHẢI khớp tên khóa trong JSON.
public class TestConfig
{
    public string BaseUrl        { get; set; } = "";
    public string TheInternetUrl { get; set; } = "";
    public string Browser        { get; set; } = "chrome";
    public int    TimeoutSeconds { get; set; } = 10;
    public bool   Headless       { get; set; }
    public int    WindowWidth    { get; set; } = 1920;
    public int    WindowHeight   { get; set; } = 1080;

    // [Lab 8] Tài khoản demo công khai của saucedemo, tách khỏi code test
    public string TaiKhoan       { get; set; } = "standard_user";
    public string MatKhau        { get; set; } = "secret_sauce";
}
