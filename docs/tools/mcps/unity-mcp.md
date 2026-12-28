# Unity MCP (MCP for Unity)

Tài liệu này giới thiệu MCP `unity-mcp` (CoplayDev) để người dùng trong project biết đây là gì, cần gì và cách kết nối với các AI agent/client khác nhau.

## 1. Giới thiệu

- Tên: MCP for Unity (`com.coplaydev.unity-mcp`)
- Repo: <https://github.com/CoplayDev/unity-mcp>
- Mục đích: kết nối trợ lý AI (MCP client) với Unity Editor thông qua Model Context Protocol (MCP).
- MCP này giúp AI đọc trạng thái Unity project và thực hiện thao tác trong Unity Editor (ví dụ: scene, GameObject, component, asset/prefab, test, console...) tùy tool/client đang dùng.

Lưu ý: đây là công cụ mã nguồn mở (MIT) của CoplayDev, không thuộc Unity Technologies.

## 2. Yêu cầu

- Unity `2021.3 LTS` trở lên (bao gồm Unity 6.x).
- Python `3.10+` và `uv` (theo hướng dẫn chính thức của MCP for Unity).
- Một MCP client hỗ trợ MCP (ví dụ OpenCode, Claude Code/Desktop, Cursor, VS Code, Windsurf...).
- Đã cài package MCP for Unity vào Unity project và mở Unity Editor với project đó.
- Máy có thể chạy được MCP server của Unity MCP (local) và client có thể kết nối tới server đó.

## 3. Cách dùng

### 3.1. Nguyên tắc kết nối

MCP for Unity có 2 phần cần khớp với nhau:

1. **Phía Unity**: package MCP for Unity đang chạy trong Unity Editor của project.
2. **Phía AI client/agent**: client MCP (OpenCode, Claude, Cursor, ...) được cấu hình để kết nối tới MCP server của Unity MCP.

Khi cấu hình xong, client sẽ thấy server MCP (thường tên `unityMCP`) và có thể gọi tool/resource của Unity.

Mở cái này.

![alt text](image-1.png)

Chọn loại agent đang dùng (hoặc nhấn vào configure all nó tự tìm tất cả agent đang có trên máy).

![alt text](image-2.png)

Cuối cùng bật server lên và hỏi ai agent (mỗi lần mỡ máy đều phải tự bật lên xong thì nhớ tắt do nó chạy 1 port 8080 mặc định trên máy).

![alt text](image.png)

### 3.2. Cấu hình trong Unity

Trong Unity Editor:

1. Mở `Window > MCP for Unity`.
2. Kiểm tra trạng thái kết nối/server.
3. Nếu client của bạn được hỗ trợ, dùng chức năng cấu hình tự động (ví dụ `Configure All Detected Clients`).
4. Nếu client chưa được hỗ trợ tự động, lấy thông tin cấu hình MCP (command/URL/mode) từ cửa sổ MCP for Unity hoặc tài liệu chính thức để cấu hình thủ công.

### 3.3. Cấu hình cho từng loại agent/client

#### OpenCode

OpenCode dùng cấu hình MCP trong file `opencode.json` (hoặc `opencode.jsonc`).

- Config global: `~/.config/opencode/opencode.json` (hoặc `$XDG_CONFIG_HOME/opencode/opencode.json`)
- Config theo project: `opencode.json` / `opencode.jsonc` ở project

MCP server được khai báo trong `mcp.servers`. Ví dụ cấu trúc (điền command/url theo thông tin từ MCP for Unity):

```jsonc
{
  "$schema": "https://opencode.ai/config.json",
  "mcp": {
    "servers": {
      "unityMCP": {
        // Dùng cấu hình local command hoặc remote URL theo hướng dẫn của MCP for Unity
        // Ví dụ dạng local:
        // "type": "local",
        // "command": ["<command>", "<arg1>", "<arg2>"]

        // Ví dụ dạng remote:
        // "type": "remote",
        // "url": "http://localhost:<port>/..."
      }
    }
  }
}
```

Gợi ý cho OpenCode:

- Ưu tiên dùng CLI để thêm MCP server: `opencode mcp add ...` (xem `opencode mcp --help`).
- Sau khi cấu hình, kiểm tra bằng `opencode mcp list`.
- Nếu server cần xác thực OAuth, dùng `/mcps` trong OpenCode để đăng nhập (không dán token thủ công nếu không cần).
- Xem tài liệu OpenCode MCP: <https://opencode.ai/docs/mcp-servers>

#### Claude Desktop / Claude Code

- Có thể dùng tính năng auto-config từ `Window > MCP for Unity` (nếu được hỗ trợ).
- Nếu cấu hình thủ công, thêm server `unityMCP` vào file MCP config của Claude theo đúng command/url mà MCP for Unity cung cấp.

#### Cursor / VS Code / Windsurf / client MCP khác

- Nguyên tắc giống nhau: khai báo một MCP server trỏ tới Unity MCP.
- Tên server nên đặt rõ ràng, ví dụ `unityMCP`.
- Nếu client hỗ trợ auto-config từ Unity MCP thì dùng auto-config.
- Nếu không, cấu hình thủ công theo format MCP config của client đó và dùng thông tin kết nối từ `Window > MCP for Unity`.

### 3.4. Kiểm tra sau khi kết nối

Sau khi client nhận server `unityMCP`:

1. Kiểm tra client thấy server `unityMCP` ở trạng thái đã kết nối.
2. Kiểm tra có đúng Unity instance/project đang mở.
3. Thử một lệnh đọc đơn giản trước, ví dụ:
   - đọc trạng thái editor
   - đọc console
   - liệt kê instance Unity

### 3.5. Cách dùng hiệu quả

- Mở đúng Unity project trước khi yêu cầu AI thao tác.
- Nói rõ bạn muốn AI đọc thông tin hay thay đổi project.
- Với thay đổi có rủi ro (xóa/sửa hàng loạt), yêu cầu AI liệt kê bước sẽ làm trước.
- Sau khi sửa script, yêu cầu AI kiểm tra Console/compile.
- Sau khi sửa scene/prefab, kiểm tra lại trong Unity Editor.

Ví dụ prompt:

```text
Kiểm tra Unity MCP đã kết nối đúng project chưa và liệt kê instance đang mở.
```

```text
Đọc Console Unity và tóm tắt lỗi mới nhất.
```

```text
Tìm GameObject tên Player trong scene hiện tại và cho biết các component đang có.
```

## 4. Tham khảo

- MCP for Unity (repo): <https://github.com/CoplayDev/unity-mcp>
- Tài liệu MCP for Unity: <https://coplaydev.github.io/unity-mcp/>
- OpenCode MCP docs: <https://opencode.ai/docs/mcp-servers>
