# 🏦 EWallet System — Ví Điện Tử & Chuyển Tiền Nội Bộ

> ASP.NET Core 8 + Angular 17 + SQL Server + Redis | Docker | Azure DevOps CI/CD

---

## 📋 Yêu cầu cài đặt trước

| Tool | Version | Link tải |
|------|---------|----------|
| VS Code | Latest | https://code.visualstudio.com |
| .NET SDK | 8.0+ | https://dotnet.microsoft.com/download |
| Docker Desktop | Latest | https://www.docker.com/products/docker-desktop |
| Node.js | 20+ | https://nodejs.org |
| Git | Latest | https://git-scm.com |

---

## 🚀 Cách 1: Chạy bằng Docker (Đơn giản nhất — khuyến nghị)

### Bước 1: Clone project
```bash
git clone <your-repo-url>
cd ewallet-system
```

### Bước 2: Khởi động toàn bộ hệ thống
```bash
docker-compose up -d
```

Docker sẽ tự động tải và chạy:
- ✅ SQL Server (port 1433)
- ✅ Redis (port 6379)
- ✅ API (port 8080)

### Bước 3: Kiểm tra API đã chạy chưa
Mở trình duyệt: http://localhost:8080/swagger

### Bước 4: Dừng hệ thống
```bash
docker-compose down
```

> 💡 Lần đầu chạy sẽ mất 2-3 phút để Docker tải images về máy.

---

## 🛠️ Cách 2: Chạy thủ công trên VS Code (Để debug code)

### Bước 1: Cài extension VS Code cần thiết
Mở VS Code → Extensions (Ctrl+Shift+X) → cài các extension sau:
- **C# Dev Kit** (Microsoft)
- **C#** (Microsoft)
- **.NET Install Tool** (Microsoft)

### Bước 2: Chạy SQL Server + Redis bằng Docker
```bash
# Chỉ chạy database, không chạy API
docker-compose up db redis -d
```

Chờ khoảng 30 giây cho SQL Server khởi động.

### Bước 3: Mở project bằng VS Code
```bash
code .
```

### Bước 4: Restore packages
Mở Terminal trong VS Code (Ctrl + `) rồi chạy:
```bash
dotnet restore EWallet.sln
```

### Bước 5: Tạo database (Migration)
```bash
cd src/EWallet.API
dotnet ef database update --project ../EWallet.Infrastructure
```

> ⚠️ Nếu chưa có EF CLI tools, cài trước:
> ```bash
> dotnet tool install --global dotnet-ef
> ```

### Bước 6: Chạy API
```bash
cd src/EWallet.API
dotnet run
```

Hoặc nhấn **F5** trong VS Code để chạy có debug.

API chạy tại: http://localhost:5000/swagger

### Bước 7: Chạy Angular Frontend (khi có)
```bash
cd src/EWallet.Frontend
npm install
ng serve
```

Frontend chạy tại: http://localhost:4200

---

## 🧪 Chạy Tests

```bash
# Chạy toàn bộ tests
dotnet test EWallet.sln

# Chạy với báo cáo chi tiết
dotnet test EWallet.sln --logger "console;verbosity=detailed"

# Chạy với code coverage
dotnet test EWallet.sln --collect:"XPlat Code Coverage"
```

---

## 🔑 Thử API bằng Swagger

### 1. Đăng ký tài khoản
```
POST /api/auth/register
{
  "fullName": "Nguyen Van A",
  "email": "a@example.com",
  "password": "Password@123",
  "dateOfBirth": "1995-01-01"
}
```

### 2. Đăng nhập lấy token
```
POST /api/auth/login
{
  "email": "a@example.com",
  "password": "Password@123"
}
```
→ Copy `accessToken` từ response

### 3. Authorize trong Swagger
Nhấn nút **Authorize** (🔒) góc trên phải → nhập: `Bearer <accessToken>`

### 4. Xem ví
```
GET /api/wallet
```

### 5. Nạp tiền
```
POST /api/wallet/deposit
{
  "amount": 1000000,
  "description": "Nạp tiền test"
}
```

### 6. Chuyển tiền
```
Header: X-Idempotency-Key: <any-uuid>
POST /api/transaction/transfer
{
  "receiverAccountNumber": "EW-20241234567",
  "amount": 200000,
  "description": "Chuyển tiền test"
}
```

### 7. Xem lịch sử giao dịch
```
GET /api/transaction/history?page=1&pageSize=10
```

---

## 🗂️ Cấu trúc project

```
ewallet-system/
├── src/
│   ├── EWallet.Domain/         ← Entities, Enums (không phụ thuộc gì)
│   ├── EWallet.Application/    ← CQRS Commands/Queries, Interfaces
│   ├── EWallet.Infrastructure/ ← EF Core, Redis, JWT Services
│   └── EWallet.API/            ← Controllers, Middleware, Program.cs
├── tests/
│   └── EWallet.UnitTests/      ← xUnit + Moq tests
├── docker/
│   └── Dockerfile.api
├── docker-compose.yml           ← Chạy toàn bộ hệ thống
├── azure-pipelines.yml          ← CI/CD pipeline
└── EWallet.sln
```

---

## 🔥 Kỹ thuật nổi bật trong project

| Kỹ thuật | Vị trí | Mục đích |
|----------|--------|----------|
| **ACID Transaction** | `TransferCommand.cs` | Đảm bảo không mất tiền khi lỗi |
| **Idempotency Key** | `RedisIdempotencyService.cs` | Chống double-click trừ tiền 2 lần |
| **Audit Log bất biến** | `AuditLog entity` | Ghi lại mọi giao dịch, không sửa được |
| **Rate Limiting** | `Program.cs` | Giới hạn 5 lần chuyển tiền/phút |
| **Clean Architecture** | Toàn project | Tách biệt 4 tầng rõ ràng |
| **CQRS + MediatR** | Application layer | Command/Query tách biệt |
| **Redis Cache** | OTP + Idempotency | Tốc độ cao, tự hết hạn |

---

## 🌿 Git Flow

```
main     ← Production (cần approval để merge)
develop  ← Staging (auto deploy)
feature/ ← Tính năng mới
hotfix/  ← Sửa lỗi khẩn cấp
```

---

## 🐛 Lỗi thường gặp

**Lỗi: "Cannot connect to SQL Server"**
```bash
# Chờ thêm 30s rồi thử lại, SQL Server khởi động chậm
docker-compose logs db
```

**Lỗi: "dotnet-ef not found"**
```bash
dotnet tool install --global dotnet-ef
```

**Lỗi port 1433 bị chiếm**
```bash
# Đổi port trong docker-compose.yml: "1434:1433"
```
