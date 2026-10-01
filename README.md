# Quy định Git — Dự án quản lý siêu thị

## 1. Phân chia nhánh

| Nhánh | Mục đích | Người thực hiện |
|---|---|---|
| `main` | Lưu phiên bản đã được review và chấp nhận | Nguyễn Dung phụ trách merge |
| `fe` | Phát triển giao diện | Thành viên Frontend |
| `be` | Phát triển xử lý nghiệp vụ và cơ sở dữ liệu | Thành viên Backend |

- Frontend chỉ commit và push lên `fe`.
- Backend chỉ commit và push lên `be`.
- Không commit hoặc push trực tiếp lên `main`.
- Không tự merge Pull Request. **Nguyễn Dung là người review và merge vào `main`.**

## 2. Quy tắc commit

Cấu trúc commit message:

`<type>(<scope>): <mô tả ngắn gọn>`

**Scope:** `fe` hoặc `be`.

| Type | Sử dụng khi |
|---|---|
| `feat` | Thêm chức năng mới |
| `fix` | Sửa lỗi |
| `refactor` | Cải thiện cấu trúc code, không thay đổi chức năng |
| `style` | Chỉnh định dạng code |
| `test` | Thêm hoặc cập nhật kiểm thử |
| `docs` | Cập nhật tài liệu |
| `chore` | Cập nhật cấu hình, thư viện hoặc công cụ |

Ví dụ:

- `feat(fe): thêm giao diện đăng nhập`
- `feat(be): thêm xử lý tạo hóa đơn`
- `fix(fe): sửa lỗi hiển thị danh sách sản phẩm`
- `fix(be): sửa tính tồn kho sau khi bán hàng`
- `docs(be): cập nhật hướng dẫn khởi tạo database`

Mỗi commit chỉ nên chứa một thay đổi có mục đích rõ ràng. Không dùng nội dung chung chung như `update`, `fix bug`, `done`.

## 3. Trước khi push

- Kiểm tra đang ở đúng nhánh `fe` hoặc `be`.
- Cập nhật thay đổi mới nhất từ nhánh tương ứng trước khi bắt đầu làm việc.
- Kiểm tra các file thay đổi trước khi commit.
- Build và kiểm tra phần chức năng đã sửa.
- Không commit thư mục `.vs/`, `bin/`, `obj/`, mật khẩu hoặc thông tin kết nối bí mật.
- Không force push hoặc ghi đè code của thành viên khác.

## 4. Quy trình review và merge

1. Thành viên commit và push code lên `fe` hoặc `be`.
2. Khi phần việc sẵn sàng, tạo Pull Request:
   - Frontend: `fe` → `main`.
   - Backend: `be` → `main`.
3. Trong Pull Request, ghi rõ:
   - Chức năng hoặc task đã thực hiện.
   - Các thay đổi chính.
   - Cách kiểm tra và kết quả.
   - Ảnh giao diện nếu có thay đổi FE.
   - Thay đổi database, cấu hình hoặc phụ thuộc vào phần việc khác, nếu có.
4. Gửi yêu cầu review cho **Nguyễn Dung**.
5. Nếu có yêu cầu chỉnh sửa, tiếp tục commit lên cùng nhánh để cập nhật Pull Request.
6. Chỉ Nguyễn Dung thực hiện merge sau khi review đạt yêu cầu.

**Lưu ý:** Pull Request chứa toàn bộ thay đổi chênh lệch giữa nhánh nguồn và `main`. Thành viên cùng dùng một nhánh cần phối hợp để tránh đưa phần việc chưa hoàn thành vào PR.

Sau khi merge, giữ lại hai nhánh `fe`, `be` và đồng bộ thay đổi từ `main` vào nhánh làm việc trước đợt phát triển tiếp theo.