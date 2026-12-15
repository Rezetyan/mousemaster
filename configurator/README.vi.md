# Trình cấu hình MouseMaster cho Windows

Đây là GUI cộng đồng do bản fork `Rezetyan/mousemaster` cung cấp, **không** phải thành phần chính thức của MouseMaster gốc. Trình cấu hình dành cho tệp properties của MouseMaster v91, viết bằng .NET Framework WinForms và không dùng gói NuGet bên thứ ba. Giao diện có tiếng Trung giản thể, tiếng Anh và tiếng Việt; mặc định theo ngôn ngữ hệ thống và đổi được bất cứ lúc nào ở cuối thanh bên. Lựa chọn được lưu tại `HKCU\Software\MouseMasterConfigurator`.

Thư mục này chứa toàn bộ mã nguồn, script build và bài test hồi quy. Tệp EXE, PDB, log và dữ liệu chạy test sinh ra khi build không được đưa vào Git.

## Phạm vi chức năng

- Chỉnh phím cho 37 thao tác thuộc bảy nhóm.
- Chỉnh tốc độ tối đa và gia tốc của chuột, tốc độ tối đa và gia tốc của con lăn.
- Tùy khả năng của từng thao tác: hỗ trợ phím đơn, tổ hợp phím, phím thay thế và xóa trống.
- Nếu trong cùng một phạm vi chế độ có hai phím tắt giống hệt nhau, thiết lập mới được giữ, ràng buộc cũ bị xóa và có thông báo.
- Khi lưu, các thuộc tính và chú thích thường mà GUI không quản lý được giữ nguyên.
- Trạng thái GUI được đọc lại chính xác nhờ siêu dữ liệu `mmcfg` dạng chú thích.
- Trước mỗi lần ghi, tạo một bản sao lưu xoay vòng duy nhất: `mousemaster.properties.gui-backup`.
- Khôi phục được cấu hình mặc định nhúng sẵn lúc build.
- Chế độ tập trung sinh quy tắc nuốt phím dự phòng cho từng trong tám chế độ bàn phím/chuột, đồng thời giữ các combo không nuốt phím vốn có của chế độ đó.
- Tự căn giữa sau Alt-Tab có thể bật tắt độc lập và đổi tổ hợp kích hoạt.
- Nút **Cấu hình mẫu** ở thanh dưới chuyển nhanh sang bố cục IJKL hoặc WASD có sẵn (tự sao lưu thành `.gui-backup` trước khi chuyển). warpd, mouseable, neru và author có cấu trúc thuộc tính khác nên không có trong danh sách này.
- Trang cài đặt nâng cao v91 chỉnh theo từng chế độ: vùng và kích thước lưới hint đệ quy, decoration / subdecoration / subsubdecoration, phạm vi quét UI hint, zoom ô được chọn, indicator dùng như con trỏ hệ thống, biến, phím ảo, và các biểu thức phức tạp `set-variable` / `unset-variable` / `reset-variables`.

Bốn ô nhập tốc độ chỉ thay nhánh mức thường của thuộc tính động, giữ nguyên tốc độ ban đầu và các nhánh chậm, nhanh, siêu chậm. Tốc độ tối đa nằm trong khoảng `1..100000`, gia tốc nằm trong `0..100000`; đặt gia tốc bằng 0 để tắt gia tốc. GUI không chỉnh tốc độ ban đầu, các nhánh theo phím bổ trợ và các tham số nội bộ không có trong trang nâng cao v91.

## Cấu trúc thư mục

```text
configurator/
  app.manifest
  build.ps1
  LICENSE
  README.md
  README.vi.md
  src/
    BindingCatalog.cs
    ConfigDocument.cs
    ConfiguratorEngine.cs
    DpiHelper.cs
    KeyCaptureDialog.cs
    Localization.cs
    MainForm.cs
    Models.cs
    Program.cs
    SelfTests.cs
    ThemeAndControls.cs
  tests/
    FocusModeIntegrationTest.cs
```

Vai trò chính:

| Tệp | Vai trò |
|---|---|
| `BindingCatalog.cs` | Bảy nhóm, 37 thao tác, 4 thiết lập số, giá trị mặc định và phạm vi xung đột |
| `Models.cs` | Mô hình phím tắt, thiết lập số, mô hình trạng thái và xử lý xung đột |
| `ConfigDocument.cs` | Sửa properties có bảo toàn nội dung, siêu dữ liệu, ghi nguyên tử, cấu hình mặc định và cấu hình mẫu nhúng sẵn |
| `ConfiguratorEngine.cs` | Chuyển trạng thái GUI thành thuộc tính MouseMaster thực và quy tắc dự phòng của chế độ tập trung theo từng chế độ |
| `DpiHelper.cs` | Đổi kích thước thiết kế 96 DPI sang pixel theo DPI màn hình hiện tại |
| `Localization.cs` | Từ điển chuỗi ba ngôn ngữ, ngôn ngữ hiện tại, lưu lựa chọn ngôn ngữ trong registry |
| `KeyCaptureDialog.cs` | Bắt phím trên Windows và đổi sang tên phím v91 |
| `MainForm.cs` | Giao diện chính, nhập phím và số, lưu, tải lại, báo xung đột, khôi phục, chọn cấu hình mẫu |
| `SelfTests.cs` | Bài test hồi quy tích hợp sẵn, không phụ thuộc framework test |
| `FocusModeIntegrationTest.cs` | Test đầu cuối v91, tiêm phím vào cửa sổ đang ở phía trước thật |

## Yêu cầu môi trường

- Windows 10 hoặc Windows 11.
- .NET Framework 4.x; hiện đã build và kiểm chứng trên .NET Framework 4.8.
- Trình biên dịch C# của .NET Framework 64 bit: `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`.
- Trong kho phải có `configuration/neo-mousekeys-ijkl.properties` và `configuration/neo-mousekeys-wasd.properties`; khi build chúng được nhúng làm cấu hình mặc định và cấu hình mẫu.
- Chỉ khi chạy test đầu cuối: đặt `mousemaster.exe` bản v91 ở thư mục gốc của kho.

`app.manifest` dùng `asInvoker`, nên trình cấu hình không tự xin quyền Administrator, và khai báo nhận biết DPI kiểu Per-Monitor V2. Mọi kích thước pixel của giao diện được thiết kế theo 96 DPI rồi đổi qua `DpiHelper` sang DPI của màn hình hiện tại. Phông chữ tính bằng point nên tự phóng to theo DPI, vì vậy ở mức thu phóng 125% / 150% chữ không bị cắt. Khi kéo cửa sổ sang màn hình khác DPI, giao diện được dựng lại theo DPI mới.

## Build

Mở PowerShell tại thư mục gốc:

```powershell
Set-Location C:\path\to\mousemaster
.\configurator\build.ps1
```

Script build sẽ:

1. Biên dịch `configurator/src/*.cs`, xếp theo tên tệp.
2. Tham chiếu các assembly System, Drawing và WinForms có sẵn của .NET Framework.
3. Nhúng `configuration/neo-mousekeys-ijkl.properties` làm tài nguyên `MouseMasterConfigurator.DefaultProperties`, và nhúng hai cấu hình mẫu (`ijkl`, `wasd`) làm tài nguyên `MouseMasterConfigurator.Preset.<id>`.
4. Tạo ở thư mục gốc:

```text
MouseMasterConfigurator.exe
MouseMasterConfigurator.pdb
```

Build không sửa bất kỳ tệp properties nào. Hai sản phẩm build đã bị `.gitignore` ở thư mục gốc bỏ qua.

## Chạy

Mặc định mở `mousemaster.properties` nằm cùng thư mục với EXE. Khi phát triển, hãy sao chép một bản cấu hình ra trước để không sửa trực tiếp tệp mẫu đang được Git theo dõi:

```powershell
Copy-Item .\configuration\neo-mousekeys-ijkl.properties .\mousemaster.properties
.\MouseMasterConfigurator.exe
```

Mở một cấu hình chỉ định:

```powershell
.\MouseMasterConfigurator.exe --config "D:\path\to\mousemaster.properties"
```

Tệp đích phải tồn tại sẵn. Trình cấu hình chỉ ghi vào đúng tệp properties đó và không khởi động MouseMaster. Bản `mousemaster.properties` dùng khi phát triển ở thư mục gốc và `.gui-backup` của nó đã bị Git bỏ qua.

## Tự kiểm tra tích hợp sẵn

Tệp thực thi WinForms có lối vào tự kiểm tra không giao diện:

```powershell
.\MouseMasterConfigurator.exe --self-test `
  .\configurator\build\self-test.log `
  .\configurator\build\acceptance.properties
```

Các tham số theo thứ tự:

1. Cờ bắt buộc `--self-test`.
2. Tùy chọn: đường dẫn báo cáo test; nếu bỏ qua thì ghi vào thư mục của tệp thực thi.
3. Tùy chọn: đường dẫn cấu hình nghiệm thu; chỉ được ghi khi mọi khẳng định đều qua.

Vì chương trình chính là WinForms `winexe`, script tự động phải chờ tiến trình kết thúc rồi mới kiểm tra mã thoát và log. Phần tự kiểm tra hiện bao gồm:

- Phím di chuyển kiểu Vim tùy biến, kích hoạt `Ctrl+M` và đầu ra cuộn bốn hướng.
- Phân tích tổ hợp phím, phím bổ trợ trái/phải, chữ hiển thị cho công nghệ hỗ trợ và quy tắc dành riêng F24.
- Báo cáo xung đột đầy đủ và hành vi "thiết lập mới được ưu tiên".
- Cả 37 thao tác trong danh mục đều làm thay đổi nội dung cấu hình thật.
- Nhập, kiểm tra phạm vi, giữ nhánh động, đọc lại siêu dữ liệu và bảo vệ tốc độ ban đầu của bốn thiết lập tốc độ.
- Tên phím đặc biệt v91 và phím bàn phím số không có bí danh theo bố cục.
- Tám bí danh dự phòng theo từng chế độ của chế độ tập trung, loại trừ combo không nuốt phím, dọn dẹp khi tắt và khôi phục macro.
- Đọc lại siêu dữ liệu, tính duy nhất của thuộc tính và kiểm tra không rỗng.
- Khôi phục nguyên tử, tính nhất quán của nội dung mặc định và nội dung `.gui-backup`.
- Khoảng cách giữa tiêu đề và mô tả, giữa mô tả chế độ tập trung và công tắc, công tắc vẽ không trong suốt, và bố cục của bốn ô số.
- Chuyển nhanh ngôn ngữ giao diện (Trung, Anh, Việt), chuỗi tiêu đề và điều hướng sau khi chuyển, và kiểm tra mọi nhãn kích thước cố định đều đủ chỗ cho chữ ở cả ba ngôn ngữ (tránh bị cắt ở DPI cao hoặc chuỗi dài).
- Cấu hình mẫu nhúng sẵn nạp được, đi qua được một vòng nạp–áp dụng và có tên hiển thị; các bộ chuỗi tiếng Trung và tiếng Việt không thiếu khóa nào so với tiếng Anh; khóa trùng trong properties mang đúng giá trị của riêng nó.

Khi thành công, dòng cuối của log có dạng:

```text
PASS: <số> assertions
```

## Test tích hợp chế độ tập trung v91

`FocusModeIntegrationTest.cs` khởi động `mousemaster.exe` thật, tạo một cửa sổ nhận input và kiểm tra:

1. `X` ở chế độ nghỉ tới được ứng dụng đang dùng.
2. `Ctrl+M` vào chế độ chuột bàn phím.
3. `F2` vẫn tới được ứng dụng và đồng thời làm combo thoát có truyền phím để quay về chế độ nghỉ.
4. `B` sau `F2` tới được ứng dụng, chứng tỏ việc đổi chế độ đã diễn ra.
5. Khi vào lại, chữ cái, chữ số và `Ctrl+S` đều bị nuốt.
6. Sau khi thoát bằng `Q`, `B` lại tới được ứng dụng.

`Ctrl+M` ở đây là phím kích hoạt trong cấu hình nghiệm thu cô lập do phần tự kiểm tra sinh ra, không phải phím kích hoạt mặc định của cấu hình chính thức `neo-mousekeys-ijkl`.

Biên dịch test:

```powershell
$compiler = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $compiler /nologo /target:exe /platform:anycpu /optimize+ `
  /out:.\configurator\build\FocusModeIntegrationTest.exe `
  /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
  .\configurator\tests\FocusModeIntegrationTest.cs
```

Test phải dùng một thư mục cô lập, trong đó tên tệp cấu hình bắt buộc là `mousemaster.properties`. Đừng ghi đè cấu hình nghiệm thu tự động lên cấu hình chính thức ở thư mục gốc:

```powershell
$runtime = '.\configurator\build\v91-runtime'
New-Item -ItemType Directory -Path $runtime -Force | Out-Null
Copy-Item .\mousemaster.exe "$runtime\mousemaster.exe" -Force
Copy-Item .\configurator\build\acceptance.properties `
  "$runtime\mousemaster.properties" -Force

.\configurator\build\FocusModeIntegrationTest.exe `
  "$runtime\mousemaster.exe" `
  "$runtime\mousemaster.properties"
```

Test sẽ tạm thời đưa cửa sổ nhận input của chính nó lên phía trước và tiêm sự kiện bàn phím; dù thành công hay thất bại, nó đều kết thúc tiến trình MouseMaster con mà nó đã khởi động. Trong lúc chạy, đừng khởi động thêm một MouseMaster khác.

Kết quả khi thành công:

```text
OK: idle-mode input reaches the active application
OK: focus mode preserves a configured pass-through combo
OK: the configured pass-through combo still performs its mode switch
OK: focus mode eats ordinary typing
OK: focus mode eats application shortcuts
OK: input resumes after leaving keyboard-mouse mode
PASS: focus mode preserved configured combos, swallowed unhandled input, and restored input after Q.
```

## Định dạng lưu và tương thích

Trạng thái do GUI quản lý được ghi ở cuối tệp, trong một khối siêu dữ liệu `mmcfg` được bao quanh bằng chú thích. MouseMaster bỏ qua khối này. Trước khi lưu lại, trình cấu hình xóa siêu dữ liệu cũ và dựng lại dựa trên nội dung mới nhất trên đĩa; thuộc tính lạ và chú thích thường được giữ nguyên.

Bí danh MouseMaster đã bị xóa trống dùng `F24` làm chỗ giữ nội bộ mà v91 phân tích được; vì vậy bộ bắt phím cấm người dùng gán F24. Phím bàn phím số không tham gia được vào việc chuyển đổi chéo bố cục `.us-qwerty` của v91, nên bộ sinh tự chuyển các bí danh chứa `numpad*` hoặc `numlock` sang dạng không có hậu tố bố cục.

Chế độ tập trung sinh cho mỗi trong tám chế độ một bí danh nuốt phím đầy đủ, và loại khỏi mỗi bí danh những phím cùng điều kiện phím đang nhấn mà các combo không nuốt phím `#` sẵn có của chế độ đó dùng. Bí danh không có hậu tố bố cục, nếu không v91 sẽ thử chuyển đổi phím bàn phím số và có thể từ chối cả cấu hình khi bố cục đang dùng không phải `us-qwerty`.

Các combo vào của chế độ thường (đổi chế độ, thoát, truyền phím, macro điều hướng, bắt đầu cuộn) được sinh theo nguyên tắc "cùng phím chính thì loại trừ nhau": ràng buộc không có phím bổ trợ (`+key` trần cũng khớp khi đang giữ phím bổ trợ) tự loại trừ các phím bổ trợ của ràng buộc cùng phím chính. Ví dụ hint màn hình là `Ctrl+F` còn UI hint là `F` thì sinh `_{leftctrl} +f` và `^{leftctrl} +f`, hai combo không còn cùng khớp một lúc. Ràng buộc có phím bổ trợ đã được ngữ nghĩa nghiêm ngặt `_{...}` bảo vệ (nhấn thêm một phím là không khớp), nên không cần loại trừ thêm.

Khi bật chế độ tập trung, các ánh xạ trong chế độ thường vốn gửi phím tới hệ điều hành (lùi / tiến trong ứng dụng, ánh xạ phím mũi tên) và bộ theo dõi Alt-Tab sẽ bị chú thích hóa. Khi tắt chế độ tập trung, hai loại thuộc tính đầu được khôi phục, còn bộ theo dõi Alt-Tab tiếp tục tuân theo công tắc tự căn giữa độc lập. Khi tắt tự căn giữa sau Alt-Tab, cả chuỗi thuộc tính từ lối vào đến quy tắc quay về `center-on-active-window-mode` đều được chú thích hóa, để tránh tạo ra chế độ mồ côi mà v91 không cho phép.

## Kiểm tra trước khi phát hành

Ít nhất hãy thực hiện:

1. Chạy lại `configurator/build.ps1`, xác nhận mã thoát của trình biên dịch bằng 0.
2. Chạy đầy đủ `--self-test`, xác nhận báo cáo không có `FAIL`.
3. Khởi động v91 trên máy với cấu hình nghiệm thu chưa chỉnh tay, xác nhận có dòng `Loaded configuration file mousemaster.properties`.
4. Chạy test tích hợp chế độ tập trung, xác nhận đủ sáu dòng `OK`.
5. Xác nhận sau khi test xong không còn sót tiến trình MouseMaster, trình cấu hình hay test tích hợp.
6. Xác nhận `git status` không có EXE, PDB, properties cá nhân, bản sao lưu, log hay dữ liệu chạy test.

## Giấy phép

Mã nguồn trình cấu hình mới trong thư mục `configurator/` theo [giấy phép MIT](LICENSE). Giấy phép này chỉ áp dụng cho nội dung mới trong thư mục này và không thay đổi tình trạng cấp phép của các tệp gốc khác trong kho.
