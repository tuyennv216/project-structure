
Dự án gồm phần **Core** là những thành phần cốt lõi, và **Pack** với mỗi nghiệp vụ riêng.  
**Api** giao tiếp với từng đối tượng người dùng cuối.

### Trong Api
- Cấu hình Active User, Global Exception Handling,...
- Validate và chuyển tiếp dữ liệu đến nơi xử lý.

### Trong Core
- Định danh và phân quyền.
- Lưu trạng thái luồng request đang chạy, debug gỡ lỗi.

### Trong Pack
- **Cases** tương ứng với mỗi chức năng.
- **Configs** để đăng ký những thành phần sử dụng.
- **Lifecycles** quản lý, thể hiện những trạng thái và mối quan hệ của chúng của 1 đối tượng. Có thể là Step, Level, State,...

Thêm tại Blog: [Project Structure](https://rualaptrinh.blogspot.com/2026/11/cau-truc-du-an.html)
