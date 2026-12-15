# mousemaster

[English](README.md) · **Tiếng Việt**

- Điều khiển chuột bằng bàn phím và ánh xạ lại các phím.
- Lấy cảm hứng mạnh từ [warpd](https://github.com/rvaiya/warpd), [mouseable](https://github.com/wirekang/mouseable/), [neru](https://github.com/y3owk1n/neru) và [kanata](https://github.com/jtroo/kanata).

<div align="center">
  <a href="https://discord.gg/GSB6MaKb2R">
    <img src="https://img.shields.io/badge/Join%20%20The%20%20Discord%20%20Server-5865F2?style=for-the-badge&logo=discord&logoColor=white" alt="Tham gia máy chủ Discord của mousemaster"/>
  </a>
</div>

<p align="center">
<a href="#demo">Demo</a> •
<a href="#cài-đặt">Cài đặt</a> •
<a href="#cách-dùng">Cách dùng</a> •
<a href="#tính-năng">Tính năng</a> •
<a href="#tự-build-từ-mã-nguồn">Tự build</a> •
<a href="#đóng-góp">Đóng góp</a>
</p>

> mousemaster **chỉ chạy trên Windows**.

## Demo

### Hint
https://github.com/user-attachments/assets/cfba2c70-7edd-44bf-b63e-ded1613368da

### Hint đệ quy
https://github.com/user-attachments/assets/9140b3be-6109-4a90-a842-0a22c7e0e562

### UI hint
https://github.com/user-attachments/assets/91eef554-bf68-44a7-8d16-5e4d5d353fe0

### Lưới đệ quy
https://github.com/user-attachments/assets/b395505e-9a06-4ec8-b361-81323c7b3fb4

### Di chuyển chuột liên tục
https://github.com/petoncle/mousemaster/assets/39304282/2dadbfa0-1270-41ff-9e18-3fb3a28d5b6f

## Cài đặt

1. Tải **mousemaster.exe** (tệp chạy trực tiếp, không cần cài) từ [trang Release](https://github.com/petoncle/mousemaster/releases/latest), hoặc [tự build từ mã nguồn](#tự-build-từ-mã-nguồn).
2. Cũng trong trang Release, chọn và tải một tệp cấu hình có sẵn:
   - **neo-mousekeys-ijkl.properties** (***khuyến nghị***): cấu hình dùng phím IJKL ([xem tài liệu](configuration/neo-mousekeys-ijkl.md))
   - **neru.properties**: cấu hình hint đệ quy ([xem tài liệu](configuration/neru.md))
   - **neo-mousekeys-wasd.properties**: cấu hình dùng phím WASD ([xem tài liệu](configuration/neo-mousekeys-wasd.md))
   - **warpd.properties**: cấu hình dùng phím HJKL ([xem tài liệu](configuration/warpd.md))
   - **mouseable.properties**: một cấu hình HJKL khác ([xem tài liệu](configuration/mouseable.md))
   - **author.properties**: cấu hình IJKL thiết kế để điều khiển mọi thứ chỉ bằng tay phải ([xem tài liệu](configuration/author.md))
3. Đặt tệp thực thi và tệp cấu hình bạn chọn vào **cùng một thư mục**.
4. **Đổi tên** tệp cấu hình thành **mousemaster.properties**.
5. Chạy **mousemaster.exe**. Hãy chạy bằng quyền **Administrator** nếu muốn lớp phủ (overlay) của mousemaster hiển thị phía trên mọi cửa sổ khác.
6. Nếu cần trợ giúp viết cấu hình riêng, bạn có thể mở [GitHub Issue](https://github.com/petoncle/mousemaster/issues) hoặc vào [Discord](https://discord.gg/GSB6MaKb2R). Nếu bạn có cấu hình hay muốn chia sẻ, tác giả rất muốn nghe.

Chương trình chạy ngầm: không có cửa sổ chính và không có biểu tượng khay hệ thống. Để thoát hẳn, hãy kết thúc tiến trình `mousemaster.exe` trong Task Manager. Khi bạn sửa và lưu `mousemaster.properties`, chương trình tự nạp lại cấu hình.

### Trình cấu hình GUI cho Windows (tùy chọn)

Bản fork này kèm một trình cấu hình WinForms do cộng đồng duy trì, dành cho MouseMaster v91. Nó chỉnh được 37 thao tác bàn phím và chuột, các giá trị tốc độ chuột và con lăn, chế độ tập trung (nuốt toàn bộ phím), và tự căn giữa sau Alt-Tab, đồng thời giữ nguyên các thuộc tính và chú thích mà nó không quản lý.

Giao diện có tiếng Trung giản thể, tiếng Anh và tiếng Việt (theo ngôn ngữ hệ thống, đổi được ở thanh bên). Hướng dẫn build và dùng nằm trong [`configurator/README.vi.md`](configurator/README.vi.md). Trình cấu hình là phần bổ sung của bản fork này, không thuộc bản phát hành MouseMaster gốc.

## Cách dùng

### Cấu hình mặc định (neo-mousekeys-ijkl)

Cấu hình khuyến nghị dùng các phím sau:

- **Bật**: nhấn _leftalt + e_ hoặc _leftalt + capslock_
- **Tắt**: nhấn _q_ hoặc _p_
- **Di chuyển chuột**: _i_ (lên), _j_ (trái), _k_ (xuống), _l_ (phải)
- **Nút chuột**: _;_ (trái), _rightshift_ (giữa), _'_ (phải)
- **Chế độ lưới (grid)**: nhấn _g_
- **Chế độ hint**: nhấn _f_
- **Chế độ UI hint**: nhấn _leftalt + f_
- **Chọn màn hình**: nhấn _c_

![Bố cục neo-mousekeys-ijkl](https://github.com/user-attachments/assets/5e0aa96d-96f2-4349-9b2f-26dcca4933c0)

Tham khảo đầy đủ tại [tài liệu neo-mousekeys-ijkl](configuration/neo-mousekeys-ijkl.md).

## Tính năng

1. **Combo và ánh xạ phím**: định nghĩa combo (chuỗi phím, tổ hợp, giữ theo thời gian, chạm, tap-dance, v.v.) để chạy lệnh, đổi chế độ hoặc ánh xạ lại phím. Xem [tham chiếu combo](configuration/combo-reference.md).
2. **Chế độ (mode)**: mỗi chế độ có combo riêng, cùng cài đặt hint, lưới, indicator và zoom riêng, và có thể kế thừa thuộc tính từ chế độ khác.
3. **Di chuyển chuột liên tục**: di chuyển con trỏ, click, cuộn và kéo thả, tất cả từ bàn phím.
4. **Điều hướng bằng hint**: phủ lên màn hình một lưới nhãn, gõ nhãn để nhảy con trỏ tới đó.
5. **Điều hướng bằng UI hint**: gắn nhãn cho nút, liên kết và ô nhập trong cửa sổ đang dùng.
6. **Điều hướng bằng lưới đệ quy**: chia màn hình thành 2x2 vùng, thu nhỏ sau mỗi lần nhấn phím hoặc bám vào mép lưới để tới đúng vị trí cần.
7. **Zoom.**
8. **Hành vi theo ứng dụng**: giới hạn combo cho từng ứng dụng, để cùng một phím hoạt động khác nhau tùy ứng dụng đang dùng.
9. **Indicator con trỏ**: tùy chỉnh hình dạng, màu, viền, bóng, nhãn chữ, và thay đổi theo trạng thái chuột.
10. **Lịch sử vị trí**: lưu vị trí con trỏ, nhảy lại sau.
11. **Cấu hình trực tiếp**: toàn bộ cấu hình nằm trong một tệp và được tự nạp lại khi lưu.

mousemaster cung cấp các thành phần cấp thấp (mode, combo, lệnh, macro, bí danh phím) để bạn ghép thành hành vi mong muốn. Xem [tham chiếu cấu hình](configuration/configuration-reference.md).

## Tự build từ mã nguồn

Cần [GraalVM](https://www.graalvm.org) cho JDK 25. Từ thư mục gốc của kho mã:

```
mvnw clean package                  # tạo target/mousemaster-<phiên bản>-jar-with-dependencies.jar
mvnw -Pnative -Dagent package       # tạo target/mousemaster.exe
```

Bản phát hành chính thức còn nhúng thêm VCRUNTIME140.dll vào tệp chạy, nhờ đó chạy được mà không cần cài Visual C++ Redistributable:

```
ren target\mousemaster.exe mousemaster-without-vcruntime140.exe
pefrmdllembed\pefrmdllembed.exe -impinj target/mousemaster-without-vcruntime140.exe ./pefrmdllembed/VCRUNTIME140.dll target/mousemaster.exe
```

Qt và QtJambi được kéo về dưới dạng thư viện Maven và nhúng vào tệp chạy. Muốn build với phiên bản Qt khác, chỉ cần đổi phiên bản `io.qtjambi` trong **pom.xml**, hoặc cài các artifact QtJambi đã chỉnh sửa vào kho Maven cục bộ.

## Thay đổi của bản fork này so với bản gốc

- **Trình cấu hình**: thêm giao diện tiếng Việt; sửa lỗi đọc sai giá trị khi tệp có khóa trùng và bỏ việc duyệt thuộc tính chậm theo bình phương; thêm nút "Cấu hình mẫu" để chuyển nhanh giữa bố cục IJKL và WASD (có sao lưu tự động).
- **Lõi Java và `mousemaster.exe` không bị thay đổi.** Một thử nghiệm giảm số lần thức dậy của vòng lặp chính (thay `Thread.sleep(1)` bằng `MsgWaitForMultipleObjectsEx`) được giữ riêng dưới dạng bản vá thử nghiệm, chưa biên dịch và chưa đo, nên không đưa vào bản này.

Các thay đổi của trình cấu hình đã được build và chạy 490 khẳng định tự kiểm tra trên Windows 10 (.NET Framework 4.8), cùng kiểm tra tay giao diện tiếng Việt và nút Cấu hình mẫu.

## Đóng góp

Mọi đóng góp cho mousemaster đều được hoan nghênh!

- **Chia sẻ cấu hình**: nếu bạn có ý tưởng cho một cấu hình mới hoặc tốt hơn, hãy mở issue hoặc vào [Discord](https://discord.gg/GSB6MaKb2R).

- **Hỗ trợ đa nền tảng**: hiện mousemaster chỉ hỗ trợ Windows. Tuy vậy, lớp phủ đã được viết lại để chạy đa nền tảng. Phần còn lại là xử lý input từ bàn phím/chuột và gửi input trên macOS và Linux. Nếu bạn muốn giúp mở rộng sang các nền tảng này, rất hoan nghênh; hãy mở issue hoặc vào Discord để tham gia.

Nếu bạn thích mousemaster, hãy cân nhắc [ủng hộ tác giả](https://ko-fi.com/petoncle) hoặc ghé Discord để thể hiện sự ủng hộ!
