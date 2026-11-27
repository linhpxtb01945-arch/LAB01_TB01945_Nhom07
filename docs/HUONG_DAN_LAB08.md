# Hướng dẫn làm Lab 8 (Git, CI, README, profile)

Thư mục repo gốc: `D:\SOF3091\LAB01_TB01945_Nhom07`. Các lệnh chạy trong PowerShell tại thư mục đó.

## 0. Trước khi làm: chạy thử trên máy

```powershell
cd FirstTests
dotnet build
dotnet test
```

- Có 0 lỗi build và các ca xanh thì mở `FirstTests\reports\TestCases_MoiNhat.xlsx` để xem file Excel.
- Chạy 3 lần liên tiếp đều xanh (Phần B):

```powershell
1..3 | ForEach-Object { dotnet test }
```

## 1. Phần C: nhánh tính năng và Pull Request thật

```powershell
cd D:\SOF3091\LAB01_TB01945_Nhom07
git checkout main
git pull
git checkout -b test/xuat-excel-va-ci
# chép các file Lab 8 vào repo, sau đó:
git add .
git commit -m "feat: xuat file Excel test case va them CI GitHub Actions"
git push -u origin test/xuat-excel-va-ci
```

Trên GitHub: bấm **Compare & pull request**, viết mô tả, **Create pull request**, chờ CI xanh rồi **Merge pull request**. Chụp trang PR (phần so sánh thay đổi và nút Merge) lưu `FirstTests\screenshots\Lab08_pull_request.png`.

Sau khi merge:

```powershell
git checkout main
git pull
```

## 2. Phần D: chứng minh CI hoạt động (đỏ rồi xanh)

Workflow chỉ chạy khi push vào `main` hoặc khi có Pull Request vào `main`, nên làm bằng một PR thứ hai:

```powershell
git checkout -b test/ci-do-co-y
# sửa cố ý SAI một chuỗi mong đợi, ví dụ trong SauceDemoPageTests.cs đổi "Swag Labs" thành "Swag Labs SAI"
git add .
git commit -m "test: co y lam sai de chung minh CI do"
git push -u origin test/ci-do-co-y
```

1. Mở Pull Request, vào tab **Checks / Actions**, chờ workflow **ĐỎ**. Chụp workflow đỏ và log lỗi → `Lab08_ci_do.png`.
2. Sửa lại cho đúng, commit, push cùng nhánh:

```powershell
git add .
git commit -m "fix: sua lai ca test cho dung"
git push
```

3. Chờ workflow **XANH**, chụp → `Lab08_ci_xanh.png`, rồi merge PR.
4. Vào tab **Actions** của repo và kiểm tra lần chạy gần nhất trên `main` đang xanh.

## 3. Badge trên README

Badge nằm sẵn ở đầu `README.md`. Nó hiện **passing** sau khi workflow chạy xong ít nhất một lần trên nhánh `main`.

## 4. Phần E: README và profile

1. Chép `README.md`, tạo ba ảnh vào `FirstTests\screenshots\` đúng tên: `Lab08_bao_cao_test.png`, `Lab08_bao_cao_excel.png`, `Lab08_ci_xanh.png`.
2. **Tự làm theo đúng hướng dẫn trong README trên một thư mục trống:**

```powershell
cd $env:TEMP
git clone https://github.com/linhpxtb01945-arch/LAB01_TB01945_Nhom07.git thu-readme
cd thu-readme\FirstTests
dotnet restore
dotnet test
```

3. Rà soát không lộ mật khẩu, token, khóa API:

```powershell
git grep -n -i -E "token|api[_-]?key|ghp_|password"
```

Kết quả chỉ nên có mật khẩu demo `secret_sauce` của saucedemo (do trang công bố), không có gì khác.
4. Profile GitHub: ghim repo (**Customize your pins**), đặt ảnh đại diện và phần giới thiệu ngắn. Mở profile ở cửa sổ ẩn danh để xem như nhà tuyển dụng. Chụp → `Lab08_profile.png`.

## 5. Nếu gặp xung đột (conflict)

Mở file bị báo conflict, chọn phần giữ lại, **xóa sạch** các dấu `<<<<<<<`, `=======`, `>>>>>>>`, chạy lại toàn bộ test rồi mới commit.
