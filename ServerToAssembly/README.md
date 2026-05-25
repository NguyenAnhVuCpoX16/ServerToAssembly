# ServerToAssembly

Blazor Web App (.NET 10) chạy **Interactive Server** mặc định, cho phép tải bundle WebAssembly và chuyển sang **Interactive WebAssembly** bằng nút trên trang chủ.

## Chạy

```bash
dotnet run --project ServerToAssembly
```

Mở URL trong `launchSettings.json` (thường `https://localhost:7xxx`).

## Luồng

1. Trang `/` chạy trên **Server** (SignalR).
2. Sau khi render xong, nút **Server to Assembly** được bật.
3. Bấm nút → prefetch toàn bộ file `_framework` (DLL/wasm/JS…) qua `/api/wasm-assets`.
4. Đặt cookie `PreferWebAssembly` → reload trang.
5. App boot lại ở mode **WebAssembly** trên browser.

Nút **Back to Server** xóa cookie và reload về Server mode.

## Cấu trúc

- `ServerToAssembly` — host Blazor Web App
- `ServerToAssembly.Client` — client WebAssembly assemblies
- `Services/RenderModeProvider.cs` — chọn render mode theo cookie
- `Services/WasmAssetManifestService.cs` — đọc manifest static assets
- `wwwroot/js/wasm-migration.js` — prefetch + cookie
