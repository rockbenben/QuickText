<img align="right" src="../../assets/branding/quicktext-256.png" width="64" alt="QuickText">

# QuickText

<em>trình quản lý đoạn văn bản kiêm mở rộng văn bản thường trú ở khay Windows.</em>

[⬇ Tải bản mới nhất (Releases)](https://github.com/rockbenben/QuickText/releases/latest) · Windows · x64 bộ cài · x64/ARM64 Bản di động

<details>
<summary>Ngôn ngữ</summary>

[English](../../README.md) · [简体中文](../../README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Português](README.pt.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · **Tiếng Việt** · [ไทย](README.th.md) · [Bahasa Indonesia](README.id.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [العربية](README.ar.md) · [Türkçe](README.tr.md)

</details>

![Gọi bảng tìm kiếm trên bất kỳ cửa sổ nào, gõ vài chữ, đoạn văn bản rơi đúng vị trí con trỏ](../images/quicktext-demo.webp)

**Đừng gõ đi gõ lại cùng một thứ.** QuickText nằm trong khay hệ thống của Windows: hãy lưu một lần những đoạn văn bản bạn dùng đi dùng lại — email, địa chỉ, chữ ký, mẫu văn bản, câu trả lời soạn sẵn, hình ảnh — rồi trong **bất kỳ ô nhập liệu nào**, chỉ cần gõ vài phím hoặc một từ viết tắt là nó xuất hiện ngay tại con trỏ của bạn. Nhiều dòng, ký tự đặc biệt và emoji được giữ nguyên vẹn từng ký tự.

- WPF / .NET 10, exe di động dạng đơn tệp, **không cần tài khoản, ngoại tuyến theo mặc định** — chỉ việc kiểm tra cập nhật tùy chọn mới kết nối GitHub.
- Dữ liệu là **JSON cục bộ** trong thư mục của riêng bạn — đặt nó vào Dropbox / OneDrive / một NAS để đồng bộ.
- Giao diện tối và sáng (hoặc theo Windows), **18 ngôn ngữ giao diện** (có phản chiếu phải-sang-trái cho tiếng Ả Rập), thiết lập áp dụng tức thì.

## Xem trong 30 giây

Ở **bất kỳ nơi nào bạn có thể gõ** — chẳng hạn bạn cần email của mình trong một ô chat:

1. **Gọi ra** — nhấn `Ctrl+Shift+8`; bảng điều khiển hiện lên trên cửa sổ đang hoạt động. Thả phím rồi nhấn lại tổ hợp này để ẩn bảng.
2. **Tìm kiếm** — gõ vài chữ cái; các kết quả khớp được tô sáng. Nó khớp với tên, bính âm (đầy đủ + chữ cái đầu), từ viết tắt, và nội dung. Khi chỉ nội dung khớp, dòng kết quả sẽ hiển thị dòng đã khớp.
3. **Enter** — email được dán **ngay tại nơi con trỏ của bạn vừa ở**. Xong.

- Không gõ gì để duyệt theo danh mục, với `Gần đây` / `Yêu thích` được ghim lên đầu; những mục bạn dùng nhiều nhất **tự động nổi lên trên cùng**. Danh mục trống hiển thị thông báo trạng thái trống và nút «Thêm mẫu văn bản» để đặt đoạn mới vào đó; các gợi ý dòng ở chân trang không còn hiển thị.
- `↑↓` di chuyển · `←→` chuyển danh mục · `Alt+1–9` chọn nhanh · nhấp đúp vào đoạn văn bản để gửi · `Esc` để đóng.
- Nhấn `Ctrl+F` để chọn từ khóa và `Alt+↓` để mở danh sách danh mục. Chỉ danh mục đã chọn được tìm kiếm, kể cả khi tên có dấu cách. Nếu không có kết quả, hãy tìm cùng từ khóa trong mọi danh mục hoặc nhấn `Enter` để tạo đoạn mới trong danh mục đã chọn.
- Khi duyệt danh mục, nhấn `Ctrl+1` để xem 9 đoạn dùng nhiều nhất hoặc `Ctrl+2` để xem tất cả mục yêu thích. Bấm vào ngôi sao bên cạnh đoạn văn bản hoặc nhấn `Ctrl+D` để thêm vào hoặc bỏ khỏi mục yêu thích.
- Kết quả trong nội dung hiển thị từ khóa kèm ngữ cảnh. Nhấn `Ctrl+Space` để mở rộng bản xem trước, dùng `Page Up` / `Page Down` để đọc văn bản dài hoặc mở ảnh gốc từ thanh xem trước.
- Mỗi dòng cho biết thao tác sao chép, dán hoặc dán rồi nhấn Enter. Chân bảng hiển thị thao tác của dòng đang chọn. Nếu không có đích dán, QuickText chỉ sao chép. Bảng đã ghim hiển thị nhanh kết quả.
- Khi đang soạn chữ, bộ gõ IME xử lý phím `Enter`. Sau khi xác nhận văn bản, nhấn `Enter` để gửi kết quả tìm kiếm đã chọn.

## Tải xuống

[↓ QuickText](https://github.com/rockbenben/QuickText/releases/latest) · Windows x64 / ARM64

| Gói | Môi trường |
| --- | --- |
| `QuickText-<tag>-setup.exe` — Trình cài đặt (x64) | đã kèm |
| `QuickText-<tag>-win-x64.zip` — Di động | đã kèm |
| `QuickText-<tag>-win-arm64.zip` — Di động | đã kèm |
| `QuickText-<tag>-win-x64-needs-dotnet10.zip` — Gọn nhẹ | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64) |
| `QuickText-<tag>-win-arm64-needs-dotnet10.zip` — Gọn nhẹ | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (ARM64) |

Cài đặt mới mặc định dành cho người dùng hiện tại. Khi nâng cấp, phạm vi cài đặt cho người dùng hiện tại hoặc tất cả người dùng được giữ nguyên. [Cách gỡ bản cũ khi máy đã cài cả 1.5.0 và 1.5.1 (tiếng Anh)](../duplicate-install.md#english)

Khi gỡ cài đặt, dữ liệu của bạn được giữ lại và các mục khởi động QuickText trỏ đến bản này sẽ được xóa. Có thể cần xóa thủ công các mục trong hồ sơ của người dùng đã đăng xuất.

`SHA256SUMS.txt` · `certutil -hashfile <file> SHA256` · `gh attestation verify <file> -R rockbenben/QuickText`

Tệp exe chưa có chữ ký số nên lần chạy đầu tiên Windows SmartScreen sẽ cảnh báo: nhấp **More info → Run anyway**.


## Bạn sẽ dùng nó ở đâu

Bất cứ nơi nào bạn **gõ đi gõ lại cùng một thứ trên Windows**. Nó nằm trong khay hệ thống và hoạt động trong mọi ô nhập liệu (cửa sổ chat, biểu mẫu trình duyệt, trình soạn thảo, ứng dụng email — không bị bó buộc vào một ứng dụng nào). Đây là **trình quản lý đoạn văn bản và bộ mở rộng văn bản gộp làm một**, cộng thêm tìm kiếm bằng bính âm, mẫu biến, và hình ảnh.

| Ai                                 | Họ lưu gì                                                                                                    |
| ---------------------------------- | ------------------------------------------------------------------------------------------------------------ |
| **Hỗ trợ / thương mại điện tử**    | Câu trả lời soạn sẵn, câu trả lời chuẩn, đoạn quảng cáo, mã QR hoặc ảnh sản phẩm                             |
| **Kinh doanh / doanh nghiệp**      | Mẫu email, câu mở đầu, báo giá, câu kết thư                                                                  |
| **Lập trình viên / vận hành**      | Câu lệnh, cấu hình, JSON, mã khung (`{...}` phát nguyên văn, không bao giờ bị phân tích)                     |
| **Văn phòng / điền biểu mẫu**      | Email, địa chỉ, số điện thoại, số CMND, mẫu ghi chú cuộc họp (nhắc bạn nhập, ghi nhớ giá trị lần trước)      |
| **Nhân sự / hành chính / pháp lý** | Thông báo nhập việc, thông báo chuẩn, tuyên bố miễn trừ — cục bộ, ngoại tuyến, phù hợp cho nội dung nhạy cảm |

> **Trước khi lưu thứ gì nhạy cảm.** Các đoạn văn bản được lưu dưới dạng **JSON văn bản thuần**, cố ý không mã hoá — để bạn có thể tự đọc, tự so sánh và tự sửa tệp. Dùng cho mẫu và câu chữ soạn sẵn trên máy chỉ mình bạn dùng thì hoàn toàn ổn. Nhưng cũng có nghĩa là số giấy tờ hay mật khẩu để trong đó đều đọc được bởi bất cứ thứ gì đọc được tệp — kể cả chương trình khác chạy dưới tài khoản của bạn, và dịch vụ đồng bộ nếu bạn đặt thư mục vào Dropbox / OneDrive. Bí mật thật sự hãy giao cho trình quản lý mật khẩu, còn QuickText dành cho phần văn bản mà bạn không ngại để lộ.

## Ba cách để dùng nó — chọn cái phù hợp

Cùng một thư viện, ba cách để lấy ra; hãy kết hợp chúng thoải mái:

| Cách                        | Cách kích hoạt                                               | Phù hợp nhất cho                                         |
| --------------------------- | ------------------------------------------------------------ | -------------------------------------------------------- |
| 🔍 **Tìm kiếm trên bảng**   | `Ctrl+Shift+8` → gõ → Enter                                  | Nhiều đoạn văn bản, dùng thỉnh thoảng, duyệt để chọn     |
| ⌨️ **Từ viết tắt nội dòng** | Chỉ cần gõ `;sig` rồi Space / Tab / Enter                    | Câu cố định dùng tần suất cao, không cần bảng điều khiển |
| 🧩 **Mẫu biến**             | Lấy một đoạn văn bản có `{biến}` qua một trong hai cách trên | Email / biểu mẫu: một mẫu, thay đổi vài từ               |

- **Cả hình ảnh nữa**: thêm từ clipboard hoặc tệp, được dán dưới dạng hình ảnh khi gửi; hình ảnh có thể có từ viết tắt, nên gõ từ viết tắt là được hình (mã QR, chữ ký logo).
- **Đầu ra theo từng đoạn**: câu chat tự động gửi sau khi dán, đoạn mã thì không bao giờ — chúng không gây cản trở.

Chi tiết đầy đủ về từ viết tắt và biến nằm trong phần **Chi tiết** bên dưới — các mục **Trình giữ chỗ** và **Từ viết tắt**.

---

**Chi tiết**

## Dùng được ngay

Nhấp đúp **`QuickText.exe`**; nó nằm trong **khay hệ thống** (không có nút trên thanh tác vụ). Ở **lần chạy đầu tiên** nó:

- đưa vào một **thư viện khởi đầu** nhỏ (hai danh mục; nội dung khởi đầu bằng tiếng Anh, tiếng Nhật hoặc tiếng Trung, các ngôn ngữ giao diện khác dùng tiếng Anh) để bạn có thể thử ngay;
- hiển thị một bong bóng với phím tắt gọi ra — mặc định **`Ctrl+Shift+8`**.

- Các biểu tượng góc trên bên phải của bảng: **＋ Mới** · **Trình quản lý** (mở trình soạn thảo) · **Cài đặt** · **📌 Ghim** (giữ bảng mở sau khi gửi, để phát liên tiếp nhiều đoạn). Nhảy thẳng đến Trình quản lý / Cài đặt mà không phải quay lại khay hệ thống.
- Nhấn `Ctrl+P` để ghim hoặc bỏ ghim bảng. Khi bảng được ghim, sau khi dùng một đoạn, kết quả vẫn hiển thị và từ khóa được chọn sẵn. Bạn có thể chọn kết quả khác hoặc nhập từ khóa mới. Nhấn `F1` để hiện hoặc ẩn các phím tắt khả dụng.

## Thêm / chỉnh sửa văn bản của bạn

Trong thùng rác, nhấn `Ctrl+F` để tìm theo tên, nội dung, từ viết tắt hoặc danh mục gốc. Chọn để xem trước văn bản hoặc ảnh. Dùng `Ctrl` hoặc `Shift` để khôi phục nhiều mục về danh mục gốc. Nút dọn thùng rác ẩn khi lọc. `Esc` xóa tìm kiếm.

> Thay hoặc xóa ảnh cũng cần lưu. Ảnh cũ chỉ được dọn sau khi lưu thành công; bỏ thay đổi sẽ giữ ảnh gốc.

![Trình quản lý: danh mục và đoạn văn bản bên trái, trình soạn thảo bên phải](../images/quicktext-manager.webp)

> Nếu lưu thất bại, trình quản lý giữ bản nháp và ở lại đoạn hiện tại. Tìm kiếm tiếp tục dùng nội dung đã lưu thành công gần nhất. Hãy thử lưu lại khi có thể ghi vào tệp. Khi hoàn tác xóa, đoạn được ghi lại trước khi xóa bản sao trong thùng rác. Nếu thất bại, hãy thử Ctrl+Z lại khi có thể ghi vào tệp.

- **Khay → Mở Trình quản lý** — trình soạn thảo đầy đủ: danh mục và đoạn văn bản bên trái, trình soạn thảo bên phải. Thêm/đổi tên/xóa danh mục (với thẻ màu: 6 màu hoặc không màu), chỉnh sửa đoạn văn bản (tên, từ viết tắt, nội dung, hình ảnh). Kéo để sắp xếp lại hoặc chuyển giữa các danh mục; `Ctrl+Z` hoàn tác một thao tác xóa. Đổi tên giữ nguyên vị trí danh mục. Dùng ↑ / ↓ để sắp xếp danh mục hoặc từng đoạn văn bản. Dùng Ctrl hoặc Shift để chọn nhiều đoạn, rồi chọn hoặc tạo danh mục trong menu di chuyển.
- **Khay → Tạo mới từ clipboard** — tạo một đoạn văn bản mới từ clipboard hiện tại và mở nó trong Trình quản lý để hoàn thiện (nhấn **Lưu** để ghi vào ổ đĩa; đóng Trình quản lý sẽ hỏi bạn muốn lưu hay hủy).
- **Tạo trong bảng** — gõ nội dung vào ô tìm kiếm và nhấn `Ctrl+N` để lưu thành đoạn mới (văn bản đó trở thành nội dung; `@Inbox …` xếp nó vào danh mục Inbox, kể cả khi danh mục còn trống) và nhảy đến Trình quản lý để hoàn thiện (`Ctrl+E` chỉnh sửa mục đang chọn).

> **Văn bản dài / mã**: nút `⤢` phía trên nội dung sẽ mở nó trong một trình soạn thảo gần như toàn màn hình (hoặc nhấn `Ctrl+Shift+Enter` trong nội dung); `Esc` hoặc "Xong" kết thúc phiên chỉnh sửa; nếu có thay đổi, nó sẽ hỏi lưu hay bỏ trước. Khi đánh dấu "Bật trình giữ chỗ {biến}", các token được **tô màu theo loại** — biến màu xanh lơ, token tự động như `{date}` màu hổ phách, `{snippet:x}` màu tím, `{cursor}` màu xanh lơ nét đứt — trong khi tên đoạn văn bản gõ sai, định dạng ngày không hợp lệ hoặc dấu ngoặc nhọn chưa đóng sẽ nhận một **đường gạch chân sóng màu đỏ** mà bạn có thể di chuột qua để xem lý do. Tất cả những thứ đó được dán **nguyên văn** khi gửi, điều mà trước đây chỉ có thể phát hiện được sau khi đã dán nhầm. Di chuột qua một token ngày cũng hiển thị bản xem trước giá trị đã được giải quyết của nó. Với mã, hãy để hộp kiểm chưa đánh dấu: việc tô màu bị tắt hoàn toàn, nên một nội dung đầy `{}` vẫn im lặng, và thanh trạng thái chỉ ghi chú có bao nhiêu token sẽ được xuất nguyên trạng. Cũng có thêm: **Enter giữ nguyên thụt lề** và **`Tab` thụt lề cả một vùng chọn nhiều dòng**.
>
> Nhấn `Ctrl+Shift+F` trong nội dung của trình quản lý hoặc `Ctrl+F` trong trình soạn thảo mở rộng để tìm. Dùng `Enter` và `Shift+Enter` để chuyển giữa các kết quả. `Esc` đóng thanh tìm kiếm trước. Khi bật biến, bạn có thể chèn hoặc chuyển đến chỗ giữ chỗ tiếp theo từ thanh dưới cùng.
>
> Thả ảnh vào trình soạn thảo hoặc dùng tệp hay bảng tạm để thêm hoặc thay ảnh. Nhấp vào ảnh để xem vừa cửa sổ hoặc ở mức 100%. Xóa ảnh vẫn giữ văn bản.
>
> Cửa sổ phóng to **luôn hiển thị số dòng**, và phần chân của nó cung cấp bộ chọn **định dạng mã** — JSON, YAML, XML, HTML, Markdown, SQL, Python, JavaScript/TypeScript, C#, Java, PowerShell, Shell và INI, tổng cộng 13 loại — giúp tô sáng cú pháp cho nội dung và được ghi nhớ theo từng đoạn văn bản. **Văn bản được lưu trữ vẫn giữ nguyên dạng thuần và những gì được dán không thay đổi.** Việc tô màu trình giữ chỗ tô nền, còn tô sáng cú pháp tô màu ký tự, nên hai thứ này không bao giờ xung đột: một nội dung JSON có chứa `{variables}` sẽ hiển thị đồng thời cả cấu trúc lẫn các biến của nó.

## Trình giữ chỗ (một mẫu, nhiều tình huống) · bật tùy chọn theo từng đoạn

Bắt đầu từ ô trống đầu tiên. Dùng `Tab` để chuyển ô hoặc nhảy đến ô trống tiếp theo. Giá trị lần trước được ưu tiên. Nhấp mũi tên hoặc nhấn `Ctrl+D` để khôi phục mặc định. Có thể tự nhập trong danh sách hoặc để trống.

Nhấn `Ctrl+K` để tìm danh mục trong trình quản lý. Chọn bằng ↑ / ↓, chuyển bằng `Enter` và xóa tìm kiếm bằng `Esc`. Bản nháp và lựa chọn được giữ khi tìm. **Chuyển đến đây** di chuyển các đoạn đã chọn vào danh mục đó. Dùng **…** hoặc nhấp chuột phải để đổi tên, màu, thứ tự hoặc xóa danh mục.

Trong trình quản lý, nhấn `Ctrl+3` để tìm trong mọi danh mục theo tên, chữ viết tắt, nội dung hoặc tên danh mục. Bạn có thể kết hợp bộ lọc nâng cao. Nhấp vào kết quả hoặc nhấn `Enter` để mở trong danh mục gốc. Dùng các nút trên dòng để thêm riêng đoạn đó vào mục yêu thích hoặc di chuyển nó. `Ctrl+3` khôi phục từ khóa gần nhất.

Trong tất cả danh mục, nhóm kết quả theo danh mục để duyệt theo thứ tự thư viện. Chọn tất cả cạnh tiêu đề nhóm chỉ đánh dấu kết quả của nhóm đó. Nhấp vào số lần dùng hoặc thời gian sửa để xem trước các đoạn thường dùng hoặc mới sửa. Nhấp lại để đảo thứ tự. Tắt nhóm để sắp xếp chung mọi kết quả mà không thay đổi thứ tự đã lưu.

Nhấp tiêu đề để thu gọn hoặc mở rộng nhóm, hoặc dùng nút trên cùng cho mọi nhóm. Thu gọn sẽ bỏ chọn các mục trong nhóm. Chọn tất cả chỉ áp dụng cho các nhóm đang mở. Nhấn `Ctrl+G`, nhập một phần tên danh mục rồi chọn bằng ↑ / ↓. `Enter` mở nhóm và chuyển đến kết quả đầu tiên. `Esc` quay lại mà không thay đổi tìm kiếm hay thứ tự.

Nhấp chuột phải vào một kết quả để xem trước, sửa, định vị, đổi trạng thái yêu thích hoặc di chuyển riêng đoạn đó dù đã chọn nhiều đoạn. Bút chì dưới ngôi sao mở trình sửa nhanh.

Kéo tiêu đề hoặc nội dung vào danh mục đích. Kéo một kết quả đã chọn sẽ di chuyển tất cả kết quả đã chọn, nếu không chỉ kết quả đó được di chuyển. Danh mục được tô sáng hiển thị số lượng trước và sau. Nhấn `Esc` để hủy.

Thanh di chuyển chỉ đếm các đoạn thực sự được chuyển. Mở rộng để xem danh mục và vị trí ban đầu. Dùng **Hoàn tác di chuyển** hoặc `Ctrl+Z` trong danh sách kết quả trước khi đóng thanh, chuyển lần nữa, xóa, tải lại hoặc đóng trình quản lý. Danh mục mới vẫn được giữ.

Nhấn `F1` trong ô tìm kiếm hoặc danh sách kết quả để xem phím tắt. `Ctrl+Shift+G` bật tắt nhóm, `Ctrl+↑ / ↓` mở nhóm liền kề và `Ctrl+Enter` bật tắt dấu chọn. `Ctrl+Shift+A` chọn mọi kết quả đang mở, `Ctrl+Shift+D` đổi trạng thái yêu thích và `Ctrl+M` di chuyển mục đã chọn. `F6` chuyển giữa ô tìm kiếm và danh sách. Trong danh sách dùng `Space` để chọn, `Ctrl+A` để chọn tất cả và `Delete` để xác nhận xóa. Trong danh sách, `Shift+↑ / ↓` mở rộng hoặc thu hẹp vùng chọn.

Nhấp vào biểu tượng xem trước hoặc nhấn `Ctrl+Space` trong ô tìm kiếm để xem toàn bộ văn bản hoặc ảnh. Dùng `F2` để chỉnh sửa, `Ctrl+PageUp` / `Ctrl+PageDown` để chuyển kết quả, `Ctrl+S` để lưu và `Esc` để quay lại. Các đoạn không còn khớp sau khi sửa sẽ biến mất khỏi kết quả.

Đánh dấu từng kết quả hoặc chọn tất cả kết quả hiện tại. Di chuột lên số mục đã chọn để xem danh mục gốc. Dùng thanh dưới để di chuyển, thêm vào yêu thích hoặc bỏ yêu thích nếu tất cả đều đã được đánh dấu sao. Các mục bị bộ lọc ẩn sẽ được bỏ chọn. Khi di chuyển, các mục đã ở đích sẽ được bỏ qua.

Kiểm tra tên và số lượng theo danh mục trước khi xóa. Hoàn tác xóa sẽ đưa cả nhóm về đúng vị trí trong danh mục gốc. Khôi phục… chỉ hiển thị nhóm vừa xóa để bạn đưa các đoạn đã chọn về danh mục gốc. Các đoạn khác vẫn ở trong thùng rác.

Nhấn sao trong trình quản lý để bật hoặc tắt yêu thích. Nhấp chuột phải để thêm các mục đã chọn hoặc bỏ nếu tất cả đã được đánh dấu. `Ctrl+1` hiển thị chín đoạn dùng nhiều nhất và `Ctrl+2` hiển thị mọi mục yêu thích. Tìm theo danh mục, tên, từ viết tắt hoặc nội dung rồi nhấn kết quả để mở danh mục gốc. `Esc` xóa tìm kiếm, nhấn lần nữa để về danh mục.

Mở bộ lọc nâng cao bằng `Ctrl+Shift+L` để kết hợp từ khóa với loại, trạng thái yêu thích và mức sử dụng. Kiểm tra số lượng rồi nhấn `Enter` để xem kết quả hoặc `Esc` để hủy. Dấu × xóa bộ lọc và giữ từ khóa. Danh mục, mục gần đây và yêu thích có bộ lọc riêng trong cửa sổ này. Bộ lọc không dùng trong 30 ngày loại trừ các đoạn chưa từng dùng.

Trong trình quản lý, **Sắp xếp** áp dụng cho danh mục, mục gần đây và yêu thích. Chọn số lần dùng, lần dùng cuối hoặc thời gian sửa đổi để hiện giá trị trên mỗi dòng. Mở lại menu để đổi chiều. Chỉ thứ tự hiển thị trong cửa sổ này thay đổi. Bạn vẫn có thể di chuyển giữa các danh mục. Để sắp xếp thủ công, hãy về thứ tự mặc định và xóa bộ lọc.

Trong trình quản lý, nhấn `Ctrl+N` để tạo, `Ctrl+D` để nhân bản và `F2` để đổi tên. Bản sao nằm ngay sau bản gốc, giữ nội dung và cài đặt đầu ra nhưng để trống từ viết tắt. Nếu trùng tên, bạn có thể chọn tên gợi ý hoặc giữ tên đã nhập.

Đánh dấu nhiều đoạn. Nhấp vào số mục đã chọn để xem danh sách và bỏ chọn từng mục. Chọn danh mục đích để di chuyển hoặc kiểm tra danh mục nguồn, số lượng và tên trước khi đưa vào thùng rác. Nút × trên thanh chỉ giữ lại đoạn đang chỉnh sửa trong vùng chọn.

Sau khi xóa, danh mục và tên xuất hiện dưới trình soạn thảo. Nhấp **Hoàn tác** hoặc nhấn `Ctrl+Z` bên ngoài ô văn bản để khôi phục toàn bộ nhóm vừa xóa. Dùng biểu tượng thùng rác bên cạnh để tìm các mục cũ hơn. Khi đóng thùng rác, đoạn đầu tiên của nhóm vừa khôi phục sẽ được chọn.

Kéo tay nắm sáu chấm vào nửa trên hoặc dưới của hàng để chèn trước hoặc sau. Đường kẻ và tiêu đề cho biết vị trí. Thả hàng đã chọn vào danh mục được tô sáng hoặc kết quả tìm danh mục để di chuyển các mục theo thứ tự danh sách. Xóa bộ lọc đoạn để sắp xếp.

Trong trình quản lý, Ctrl+S lưu và Ctrl+F chọn văn bản bộ lọc. Bộ lọc chỉ tìm trong danh mục hiện tại; xóa bộ lọc vẫn giữ nhiều mục đã chọn và bản nháp. Chỉ báo chưa lưu còn hiển thị đến khi lưu hoặc bỏ thay đổi, kể cả khi lưu thất bại.

Phần đầu hiển thị danh mục, tên và vị trí. Dùng nút mũi tên hoặc `Ctrl+PageUp` và `Ctrl+PageDown` để duyệt kết quả đã lọc. Xem các trường đã sửa bên cạnh nút lưu. Khi chuyển mục, bạn có thể lưu, bỏ thay đổi hoặc hủy chuyển.

Danh sách trong trình quản lý hiển thị dòng đầu của nội dung và cụm viết tắt kèm tiền tố nếu có. Dùng × để xóa tìm kiếm trong bảng hoặc bộ lọc của trình quản lý; xóa bộ lọc vẫn giữ bản nháp đang sửa. Danh mục và các đoạn văn bản chia sẻ chiều cao có sẵn, các nút ảnh tự xuống dòng trong cửa sổ hẹp.

Giới hạn tìm kiếm theo tên, nội dung hoặc chữ viết tắt. Bản xem trước hiển thị đoạn khớp trong nội dung. Bạn có thể chọn tất cả kết quả hiện tại hoặc chỉ giữ một mục. Nhấn `Esc` trong ô tìm kiếm để xóa từ khóa.

Trình giữ chỗ là một **công tắc theo từng đoạn**: đánh dấu "**Bật trình giữ chỗ {biến}**" trong trình soạn thảo của Trình quản lý và các token bên dưới sẽ được giải quyết khi gửi; **để không đánh dấu (mặc định), nội dung được gửi nguyên văn** — mã, script và JSON đầy `{...}` nguyên văn không bao giờ bị phân tích sai hoặc bị hỏi.

> Nâng cấp: trình giữ chỗ trước đây luôn bật. Lần khởi động đầu tiên sau khi nâng cấp tự động đánh dấu công tắc cho **các đoạn văn bản hiện có** có nội dung chứa `{...}`, nên không có gì thay đổi về hành vi; bỏ đánh dấu nó trong Trình quản lý cho những đoạn thực sự là mã.

Khi được bật, các trình giữ chỗ này được giải quyết khi gửi:

| Trình giữ chỗ                  | Nó làm gì                                                                                                                                                                                                                                                      |
| ------------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `{name}` (nhãn bất kỳ)         | **Nhắc bạn điền vào** trước khi dán; **ghi nhớ giá trị lần trước** để lần sau không hỏi lại                                                                                                                                                                    |
| `{name:John}`                  | Biến với **giá trị mặc định**, được điền sẵn trong lời nhắc                                                                                                                                                                                                    |
| `{env\|dev\|test\|prod}`       | Biến với **các lựa chọn** — lời nhắc hiển thị một danh sách thả xuống (lựa chọn đầu tiên cũng là mặc định; vẫn cho phép tự gõ)                                                                                                                                 |
| `{clipboard}`                  | Chèn nội dung clipboard hiện tại                                                                                                                                                                                                                               |
| `{cursor}`                     | Để con trỏ ở vị trí này sau khi dán (cũng ngăn tự động Enter)                                                                                                                                                                                                  |
| `{date}` `{time}` `{datetime}` | Chèn ngày/giờ hiện tại; hỗ trợ độ lệch như `{date+7}` (7 ngày sau) và định dạng tùy chỉnh như `{date=yyyy-MM-dd}` / `{time=HH:mm:ss}`, có thể kết hợp với độ lệch: `{date+7=MM-dd}`. Các bí danh tiếng Trung `{日期}` / `{时间}` / `{日期时间}` cũng hoạt động |
| `{uuid}` `{random}`            | Giá trị ngẫu nhiên: một UUID / 6 chữ số, mới mỗi lần xuất hiện                                                                                                                                                                                                 |
| `{snippet:name}`               | **Chèn nội dung của một đoạn văn bản khác** (sâu 3 cấp, an toàn với vòng lặp) — giữ chữ ký dùng chung ở một nơi                                                                                                                                                |

Ví dụ: một chữ ký `Best regards,\n{name}` (với trình giữ chỗ được bật) → hỏi tên khi gửi → dán chữ ký đã hoàn chỉnh.

## Từ viết tắt (mở rộng khi bạn gõ, không cần bảng) · tùy chọn

Gán cho một đoạn văn bản một **từ viết tắt** để mở rộng nó trực tiếp trong bất kỳ ô nhập liệu nào. **Tiền tố kích hoạt** được đặt một lần trong Cài đặt (mặc định `;`):

1. Trong Trình quản lý, chỉ gõ **bản thân từ viết tắt** — ví dụ `sig` cho chữ ký của bạn. Tiền tố được thêm tự động (đừng gõ lại nó); trường hiển thị tiền tố hiện tại `;` ở phía trước. Xem trước tiền tố trong cài đặt. Nhấp vào số xung đột bên cạnh bộ lọc để tìm từ viết tắt trùng lặp trong mọi danh mục. Lưu sau khi áp dụng gợi ý.
2. Trong bất kỳ ô nhập liệu nào gõ **`;sig`** (= tiền tố + từ viết tắt) rồi **Space / Tab / Enter** → nó xóa `;sig` và mở rộng nội dung (một `{placeholder}` sẽ hỏi trước nếu đoạn đó có trình giữ chỗ được bật).
3. **Gõ nhầm?** Nhấn **Backspace ngay sau** khi mở rộng để hoàn nguyên nó về `;sig` (cùng cửa sổ, trong vòng 5 giây).

Chi tiết: việc khớp là **không phân biệt hoa thường** (`;SIG` vẫn kích hoạt khi CapsLock bật); một lỗi gõ được sửa bằng Backspace vẫn mở rộng; hai đoạn văn bản dùng chung một từ viết tắt sẽ nhận **cảnh báo nội dòng** trong Trình quản lý; và menu khay hệ thống có một công tắc **"Tạm dừng mở rộng"** một cú nhấp (cho việc trình diễn/chơi game).

> **Về tiền tố:** tiền tố (mặc định `;`) giúp việc gõ thông thường / bính âm không vô tình kích hoạt một từ viết tắt trần. Thay đổi nó ở **Cài đặt → Từ viết tắt → Tiền tố kích hoạt** (thành `,`, `:`, …) hoặc **để trống**. Một từ viết tắt có tiền tố tự phân định và kích hoạt ngay cả khi dính liền với văn bản phía trước (ví dụ `thx;sig`); không có tiền tố thì nó chỉ kích hoạt như một từ riêng (không bao giờ như phần đuôi của một từ dài hơn như `graf`). Bạn cũng có thể tắt từ viết tắt theo từng ứng dụng (một danh sách đen, ví dụ `cmd.exe; putty.exe`) hoặc tắt hoàn toàn.

Khi bật từ viết tắt, bạn vẫn có thể gõ bình thường các ký tự có dấu bằng phím chết, như Š, Č và Ř trong tiếng Séc.

## Đầu ra & cài đặt thông dụng (Khay → Cài đặt)

Thanh bên liệt kê các cài đặt thường dùng dưới mỗi danh mục. Nếu cửa sổ không đủ cao, hãy di chuột lên danh mục để xem. Các thay đổi chưa lưu được giữ lại khi chuyển danh mục. Có thể đổi kích thước cửa sổ; trên màn hình thấp, nội dung cuộn còn nút Lưu luôn hiển thị. Dùng phím mũi tên trong thanh bên hoặc Ctrl+Tab để chuyển danh mục.

> Chỉ sao chép vào bảng nhớ tạm cũng áp dụng cho viết tắt. Chuyển cửa sổ khi xuất sẽ hủy các phím còn chờ. Tự khởi động nâng quyền yêu cầu tài khoản quản trị viên. Khi bật có thể cần xác nhận UAC từ cùng tài khoản. Tác vụ vẫn được lưu trên máy này trong chế độ di động.

- **Đầu ra** Chọn dán trực tiếp (mặc định), chỉ sao chép (dán bằng `Ctrl+V`) hoặc dán rồi nhấn Enter. Enter chung chỉ áp dụng cho bảng tìm kiếm. Nếu đặt riêng cho một đoạn trong trình quản lý, Enter cũng áp dụng cho từ viết tắt. Dấu vị trí con trỏ đang hoạt động sẽ chặn Enter. Nhấp một lần và khôi phục bảng tạm là hai tùy chọn độc lập.
- **Vị trí bảng** — theo cửa sổ đang hoạt động (mặc định) / theo con trỏ văn bản / ghi nhớ vị trí lần trước.
- **Phương thức gọi ra (chọn một)** — ① **tổ hợp phím**: nhấp vào ô và nhấn một tổ hợp mới (phím thông thường cần `Ctrl`/`Alt`/`Shift`/`Win`; phím chức năng **`F1`–`F24` dùng độc lập được**); hoặc ② **gõ nhẹ một phím bổ trợ**: **gõ một hoặc hai lần một phím bổ trợ** (ví dụ `Ctrl` phải, `Shift` phải) để gọi ra (một phím bổ trợ đơn lẻ không thể là phím tắt thông thường, nên nó được phát hiện qua thao tác gõ nhẹ). Chọn gõ nhẹ sẽ tắt tổ hợp — hai cái loại trừ lẫn nhau, nên luôn rõ cái nào đang hoạt động.
  Nhấp vào ô phím tắt để ghi, nhấn `Esc` để hủy. Bạn có thể khôi phục phím gọi mặc định hoặc xóa phím thu thập nhanh. Khi xung đột, hãy thử phím khác hoặc sửa phím đã gán rồi lưu.
- **Phím tắt thu thập** — tổ hợp thứ hai tùy chọn giúp **lặng lẽ lưu clipboard thành một đoạn văn bản mới** (phản hồi bằng bong bóng, không có cửa sổ). Trong menu khay hệ thống, chọn **Lưu ngay văn bản từ bộ nhớ tạm** để lưu trực tiếp hoặc **Tạo từ bộ nhớ tạm…** để chỉnh sửa trước.
- **Thư mục dữ liệu** — trỏ nó vào một ổ đĩa đồng bộ; **xuất / nhập bản sao lưu** (zip, được kiểm tra với xác nhận ghi đè); **tự động sao lưu** hàng ngày về máy này (giữ 10 bản mới nhất, truy cập thư mục bằng một cú nhấp).
- **Ngôn ngữ** — **18 ngôn ngữ**: English · 简体中文 · 繁體中文 · 日本語 · 한국어 · Español · Português · Français · Deutsch · Italiano · Русский · Tiếng Việt · ไทย · Bahasa Indonesia · हिन्दी · বাংলা · العربية (RTL) · Türkçe, chuyển đổi tức thì. **Khởi động cùng Windows** tùy chọn, kể cả **khởi động với quyền quản trị khi đăng nhập** (phê duyệt UAC một lần khi bật, sau đó không hỏi lại).
- **Giao diện** — tối (mặc định) / sáng / theo Windows, áp dụng ngay khi chọn, không cần khởi động lại.
- **Kiểm tra cập nhật** — tắt theo mặc định; khi bật, ứng dụng kết nối GitHub lúc khởi động để kiểm tra và tải bản mới về ổ đĩa cục bộ (không thay thế chương trình đang chạy; lần duy nhất truy cập mạng). «Kiểm tra ngay» chạy khi cần.

## Bảng tra cứu nhanh phím tắt

Menu khay hệ thống hiển thị phím tắt đã đặt. Nhấp chuột phải vào kết quả để sao chép, thêm vào yêu thích, sửa hoặc tạo đoạn văn bản. Trong trình quản lý, nhấp chuột phải để nhân bản một mục hoặc di chuyển hay xóa các mục đã chọn.

| Hành động                           | Phím                                                         |
| ----------------------------------- | ------------------------------------------------------------ |
| Gọi ra / đóng bảng                  | `Ctrl+Shift+8` (có thể cấu hình) / `Esc`                     |
| Chọn / chuyển danh mục / chọn nhanh | `↑↓` / `←→` / `Alt+1–9`                                      |
| Gửi                                 | `Enter` hoặc nhấp đúp vào đoạn văn bản (nhấp một lần tùy chọn)                |
| Yêu thích / bỏ yêu thích            | `Ctrl+D`                                                     |
| Tạo / chỉnh sửa trong bảng          | `Ctrl+N` / `Ctrl+E`                                          |
| Xem trước: mở rộng / thu gọn        | `Ctrl+Space` (khi có xem trước)                              |
| Hoàn tác xóa (Trình quản lý)        | `Ctrl+Z`                                                     |
| Từ viết tắt: kích hoạt / hoàn tác   | gõ từ viết tắt + Space·Tab·Enter / Backspace sau khi mở rộng |

---

## Tính năng tổng quan

- **Gọi ra**: phím tắt toàn cục — một **tổ hợp phím** (phím chức năng dùng như phím đơn) hoặc **gõ nhẹ một/hai lần một phím bổ trợ** (ví dụ Ctrl phải), **chọn một**; bảng theo cửa sổ đang hoạt động / con trỏ văn bản / vị trí đã ghi nhớ; các nút hàng trên nhảy đến **Mới / Trình quản lý / Cài đặt**; ghim nó để gửi liên tiếp nhiều đoạn; kéo & đổi cỡ với kích thước được ghi nhớ.
- **Tìm kiếm**: tên / bính âm / chữ cái đầu / từ viết tắt / nội dung, được tô sáng; **phá vỡ đồng hạng bằng tần suất sử dụng (frecency)**; `@category keywords` giới hạn tìm kiếm vào một danh mục (chỉ `@category` để duyệt nó).
- **Nội dung**: văn bản thuần (nhiều dòng, ký tự đặc biệt, emoji không mất mát), trình giữ chỗ (giá trị mặc định / danh sách lựa chọn / lồng đoạn văn bản / định dạng ngày tùy chỉnh / uuid / random — **bật tùy chọn theo từng đoạn**), **hình ảnh** (từ clipboard hoặc tệp, được dán dưới dạng hình ảnh khi gửi; **hình ảnh cũng có thể có từ viết tắt** — gõ từ viết tắt, được hình ảnh).
- **Từ viết tắt**: kích hoạt bằng dấu kết thúc, hỏi biến, hoàn tác một cú nhấn, sửa lỗi gõ bằng Backspace, không phân biệt hoa thường, giữ dấu phím chết, nhấp phá vỡ token, cảnh báo trùng lặp, danh sách đen theo ứng dụng, **tạm dừng bằng một cú nhấp trên khay hệ thống**.
- **Đầu ra**: dán trực tiếp / chỉ sao chép; tùy chọn tự động Enter, khôi phục clipboard, nhấp một lần để gửi; **ghi đè đầu ra theo từng đoạn**; phím tắt thu thập (clipboard → đoạn văn bản trong một cú nhấn).
- **Trình quản lý**: **trình soạn thảo nội dung rộng rãi** (`⤢ Phóng to` mở nó trong cửa sổ riêng; thay đổi chưa lưu luôn được hỏi lại — khi đóng cửa sổ và khi chuyển sang mục khác), **tô màu trình giữ chỗ** (tô theo loại; tham chiếu đoạn văn bản không tồn tại / định dạng ngày không hợp lệ / dấu ngoặc nhọn chưa đóng được gạch chân sóng đỏ kèm lý do khi di chuột qua; không có gì được tô màu khi trình giữ chỗ tắt — thay vào đó thanh trạng thái sẽ thông báo), **thân thiện với mã** (cửa sổ phóng to luôn hiển thị số dòng và cung cấp 13 định dạng mã để tô sáng cú pháp; Enter giữ nguyên thụt lề, `Tab` thụt lề một vùng chọn nhiều dòng, chế độ không ngắt dòng), màu danh mục (6 màu hoặc không màu), kéo sắp xếp lại / chuyển, **chọn nhiều để chuyển / xóa hàng loạt** (chọn bằng Ctrl / Shift, rồi nhấp chuột phải), hoàn tác xóa, **thùng rác (khôi phục trong 30 ngày, có xem trước nội dung)**, cảnh báo trùng từ viết tắt, thống kê sử dụng, phản hồi khi lưu.
- **Dữ liệu**: JSON cục bộ, tải lại nóng (tự động hợp nhất chỉnh sửa từ bên ngoài / đồng bộ), thông báo xung đột đồng bộ, xuất / nhập bản sao lưu, **tự động sao lưu hàng ngày (giữ 10 bản)**, khởi động cùng Windows (tùy chọn với quyền quản trị).
- **Bản địa hóa**: **18 ngôn ngữ giao diện** (Tiếng Trung Giản thể / Phồn thể, English, 日本語, 한국어, Español, Français, Deutsch, Русский, العربية …) với **phản chiếu phải-sang-trái cho tiếng Ả Rập**, chuyển đổi trực tiếp trong Cài đặt. Giao diện tối và sáng (hoặc theo Windows), cũng đổi ngay.
- **Độ bền bỉ**: một phiên bản duy nhất (lần khởi động thứ hai sẽ gọi bảng tìm kiếm ra thay vì cài đặt hook trùng lặp); CI chạy các bài kiểm thử cộng với kiểm tra nhanh cửa sổ ở mỗi lần push và xuất bản bộ cài x64 và bốn ZIP di động (x64/ARM64, có hoặc không kèm môi trường chạy) trên các thẻ `v*`.

## Dữ liệu & đồng bộ

Trong Cài đặt → Dữ liệu, chọn bản sao theo ngày và kích thước. Để di chuyển, xuất ZIP ra ngoài thư viện, lưu thư mục mới rồi nhập. Kiểm tra nội dung và đích trước khi ghi đè.

> Không ghi khi chỉ mục không đọc được. Nhập sẽ kiểm tra danh mục và ảnh; xuất thất bại giữ bản sao lưu cũ. Đổi thư mục thất bại giữ đường dẫn cũ.

Thư mục dữ liệu (mặc định `Documents\QuickText`, có thể thay đổi trong Cài đặt, có thể trỏ vào một ổ đĩa đồng bộ):

```text
<data folder>/
  ├─ index.json        # category order + each category's file name and color
  ├─ <category>.json   # the snippets in that category (Snippet[])
  ├─ trash.json        # soft-deleted snippets (auto-purged after 30 days)
  └─ images/           # image files for image snippets
```

- `Snippet`: `{ Id, Name, Abbr, Body, UseVariables, OutputMode, ImagePath, CodeFormat?, UpdatedAt }` (`IsImage` được suy ra từ `ImagePath` và cũng được ghi; khóa được đọc không phân biệt hoa thường).
- **Ghi nguyên tử** (`*.tmp` → `File.Replace`) để việc đồng bộ không bao giờ đọc một tệp ghi dở; tải lại nóng bằng `FileSystemWatcher` (được gộp lại), với một cơ chế bảo vệ chống tự-ghi.
- Trạng thái cục bộ của máy nằm **ngoài thư mục đồng bộ**: cài đặt trong `%APPDATA%\QuickText\settings.json`, số lượt dùng / mục yêu thích trong `%APPDATA%\QuickText\usage.stats` (chúng thay đổi mỗi lần gửi và sẽ xung đột giữa các máy), tự động sao lưu hàng ngày trong `%APPDATA%\QuickText\backups\`.
- **Lưu dữ liệu cạnh ứng dụng** — **Cài đặt → Lưu dữ liệu cạnh ứng dụng** — nó đặt một tệp đánh dấu `QuickText.portable` cạnh `QuickText.exe` và **áp dụng ở lần khởi động lại tiếp theo** (lần khởi động di động đầu tiên mang theo cài đặt và số lượt dùng của bạn, nên bạn không phải cấu hình lại). Cài đặt, số lượt dùng, bản sao lưu và thư viện mặc định khi đó nằm dưới `<exe folder>\Data\`. Bản cài đặt dùng mục Run của người dùng hiện tại, còn ZIP di động dùng lối tắt trong thư mục Startup. Khởi động với quyền quản trị dùng tác vụ đăng nhập cục bộ của cùng tài khoản. Sau khi di chuyển ứng dụng, hãy sửa khởi động tự động trong cài đặt.

## Thương hiệu

Tài nguyên nằm trong `assets/branding/`: `quicktext-mark.svg` (chính), `quicktext-mark-mono.svg` (đơn sắc), `quicktext.ico` (16–256, biểu tượng ứng dụng / khay), `quicktext-256.png`, `quicktext-social.png` (1200×630 og:image), `quicktext-social-2x.png` (2400×1260 @2x), `brand.html` (bảng thương hiệu). Biểu tượng là một **con trỏ chèn văn bản hình chữ I** trên một ô màu xanh bạc hà bên cạnh một khối văn bản màu hổ phách vừa đáp xuống — "text▮", tức là đặt văn bản của bạn tại con trỏ. Bảng màu "terminal dusk": xanh bạc hà (màu nhấn của ứng dụng `#3DC2A0`) + hổ phách `#F2B457` trên nền mực ngả xanh mòng két; một wordmark sans kết hợp với mono Cascadia Code.

## Kiến trúc

Core thuần (không Win32, kiểm thử đơn vị được) được tách biệt khỏi Win32/UI.

| Dự án                        | Nội dung                                                                                                                                                                                                                |
| ---------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `src/QuickText.Core`         | `Models`, `Persistence` (`Store`, `UsageStore`, `JsonConfig`), `Search` (`SearchIndex`), `Abbr` (`AbbrMatcher`), `Snippets` (`Placeholders`), `Pinyin`, `Settings`, `Localization` (.resx, 18 ngôn ngữ)                 |
| `src/QuickText.App`          | WPF UI (`SearchPanel` / `ManagerWindow` / `SettingsWindow` / `AppDialog` / `VariablesDialog`), `Ui/Theme.xaml` (giao diện tối), `Interop` (`GlobalHotkey`, `KeyboardHook`, `PasteEngine`, `Autostart`, `NativeMethods`) |
| `tests/QuickText.Core.Tests` | Kiểm thử đơn vị Core (xUnit)                                                                                                                                                                                            |

**`tests/QuickText.App.Tests`** — Kiểm thử hồi quy Windows/WPF biệt lập cho lưu, khôi phục, đổi thư viện, bố cục, dịch phím bàn phím và chính sách tương tác hệ thống.

## Xây dựng & chạy

```bash
dotnet build QuickText.sln -c Debug
dotnet test --project tests/QuickText.Core.Tests -c Release
dotnet test --project tests/QuickText.App.Tests -c Release
dotnet run  --project src/QuickText.App        # or run QuickText.exe under bin
```

Xuất bản một bản dựng di động đơn tệp (win-x64 / win-arm64):

```bash
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64-needs-dotnet10
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64-needs-dotnet10
```

Yêu cầu .NET 10 SDK. Chỉ dành cho Windows (phím tắt toàn cục Win32 / keyboard hook / clipboard).

## Giới thiệu về 365 Open Source Plan

Dự án **#023** của [365 Open Source Plan](https://github.com/rockbenben/365opensource) — một người + AI, hơn 300 dự án mã nguồn mở trong một năm.

[Gửi ý tưởng của bạn →](https://365.aishort.top/) · [Discord](https://discord.gg/PZTQfJ4GjX) · [Telegram](https://t.me/aishort_top)
