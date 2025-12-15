# Test Cases Documentation

Tài liệu này mô tả các test cases cho cả 2 project: LabAuth và LabService.

## 📋 Mục lục
1. [LabAuth Test Cases](#labauth-test-cases)
2. [LabService Test Cases](#labservice-test-cases)
3. [Integration Test Cases](#integration-test-cases)
4. [Test Data](#test-data)

---

## 🔐 LabAuth Test Cases

### 1. Registration Test Cases

#### 1.1. Register Student
- **Endpoint:** `POST /Auth/register/user`
- **Success Case:**
  ```json
  {
    "fullName": "Test Student",
    "email": "teststudent@example.com",
    "password": "Test123!"
  }
  ```
- **Expected:** 200 OK với AccessToken và RefreshToken

#### 1.2. Register Student - Validation Failures
- **Invalid Email:** `invalid-email` → 400 Bad Request
- **Weak Password:** `Test1` (less than 6 chars) → 400 Bad Request
- **Password without uppercase:** `test123!` → 400 Bad Request
- **Password without number:** `TestPassword!` → 400 Bad Request
- **Duplicate Email:** Email đã tồn tại → 400 Bad Request

#### 1.3. Register Lanlord
- **Endpoint:** `POST /Auth/register/lanlord`
- **Success Case:**
  ```json
  {
    "fullName": "Test Lanlord",
    "email": "testlanlord@example.com",
    "password": "Test123!",
    "phoneNumber": "0987654321"
  }
  ```
- **Missing Phone Number:** → 400 Bad Request
- **Invalid Phone Format:** `abc123` → 400 Bad Request

### 2. Login Test Cases

#### 2.1. Login Student
- **Endpoint:** `POST /Auth/login`
- **Success Case:**
  ```json
  {
    "email": "student1@example.com",
    "password": "Student123!",
    "typeRole": "Student"
  }
  ```
- **Expected:** 200 OK với AccessToken, RefreshToken, UserType

#### 2.2. Login Failures
- **Wrong Password:** → 401 Unauthorized
- **Non-existent Email:** → 401 Unauthorized
- **Missing TypeRole:** → 400 Bad Request
- **Invalid TypeRole:** `InvalidRole` → 400 Bad Request
- **Invalid Email Format:** → 400 Bad Request

#### 2.3. Login Lanlord
- **Success:** `lanlord1@example.com` / `Lanlord123!` / `Lanlord`
- **Failures:** Tương tự như Student

#### 2.4. Login Admin
- **Success:** `admin@example.com` / `Admin123!` / `Admin`
- **Failures:** Tương tự như Student

---

## 🏠 LabService Test Cases

### 1. Houses - CRUD Test Cases

#### 1.1. Create House
- **Endpoint:** `POST /api/Houses`
- **Authorization:** Required (Lanlord only)
- **Success Case:**
  ```json
  {
    "address": "999 Đường Test, Quận 1",
    "city": "Hồ Chí Minh",
    "price": 5500000,
    "area": 30,
    "description": "Phòng trọ test mới tạo"
  }
  ```
- **Expected:** 201 Created với House object
- **Note:** LanlordID được lấy tự động từ JWT token

#### 1.2. Create House - Failures
- **Without Authorization:** → 401 Unauthorized
- **As Student:** → 401 Unauthorized (chỉ Lanlord mới tạo được)
- **Missing Required Fields:** → 400 Bad Request
- **Invalid Price (negative):** → 400 Bad Request
- **Invalid Area (negative):** → 400 Bad Request
- **Address Too Long (>255 chars):** → 400 Bad Request

#### 1.3. Get House By ID
- **Endpoint:** `GET /api/Houses/{id}`
- **Authorization:** Not required (Public)
- **Success:** 200 OK với HouseDetailDto (bao gồm Comments và AverageRating)
- **Not Found:** 404 Not Found

#### 1.4. Update House
- **Endpoint:** `PUT /api/Houses/{id}`
- **Authorization:** Required (Owner only)
- **Success Case:**
  ```json
  {
    "address": "Updated Address",
    "price": 6000000,
    "status": "Rented"
  }
  ```
- **Expected:** 200 OK với updated House
- **Failures:**
  - **Not Owner:** → 403 Forbidden
  - **Without Authorization:** → 401 Unauthorized
  - **Not Found:** → 404 Not Found
  - **Invalid Status:** → 400 Bad Request

#### 1.5. Delete House
- **Endpoint:** `DELETE /api/Houses/{id}`
- **Authorization:** Required (Owner only)
- **Success:** 200 OK với message
- **Failures:**
  - **Not Owner:** → 403 Forbidden
  - **Without Authorization:** → 401 Unauthorized
  - **Not Found:** → 404 Not Found

### 2. Comments - CRUD Test Cases

#### 2.1. Create Comment
- **Endpoint:** `POST /api/Comments`
- **Authorization:** Required (Any authenticated user)
- **Success Case:**
  ```json
  {
    "houseID": 1,
    "rating": 5,
    "content": "Phòng trọ rất đẹp, tôi rất hài lòng!"
  }
  ```
- **Expected:** 201 Created với Comment object
- **Note:** UserID được lấy tự động từ JWT token

#### 2.2. Create Comment - Failures
- **Without Authorization:** → 401 Unauthorized
- **Invalid Rating (too high >5):** → 400 Bad Request
- **Invalid Rating (too low <1):** → 400 Bad Request
- **House Not Found:** → 400 Bad Request
- **Empty Content:** → 400 Bad Request
- **Content Too Long (>500 chars):** → 400 Bad Request

#### 2.3. Get Comment By ID
- **Endpoint:** `GET /api/Comments/{id}`
- **Authorization:** Not required (Public)
- **Success:** 200 OK với Comment object
- **Not Found:** 404 Not Found

#### 2.4. Get Comments By House ID
- **Endpoint:** `GET /api/Comments/house/{houseId}`
- **Authorization:** Not required (Public)
- **Success:** 200 OK với list of CommentDto
- **No Comments:** 200 OK với empty list

#### 2.5. Update Comment
- **Endpoint:** `PUT /api/Comments/{id}`
- **Authorization:** Required (Owner only)
- **Success Case:**
  ```json
  {
    "rating": 4,
    "content": "Updated content"
  }
  ```
- **Expected:** 200 OK với updated Comment
- **Failures:**
  - **Not Owner:** → 403 Forbidden
  - **Without Authorization:** → 401 Unauthorized
  - **Not Found:** → 404 Not Found
  - **Invalid Rating:** → 400 Bad Request

#### 2.6. Delete Comment
- **Endpoint:** `DELETE /api/Comments/{id}`
- **Authorization:** Required (Owner only)
- **Success:** 200 OK với message
- **Failures:**
  - **Not Owner:** → 403 Forbidden
  - **Without Authorization:** → 401 Unauthorized
  - **Not Found:** → 404 Not Found

---

## 🔗 Integration Test Cases

### 1. End-to-End Flow
1. **Register User** → Get Token
2. **Login** → Get Token
3. **Create House** (as Lanlord) → Get HouseID
4. **Create Comment** (as Student) → Get CommentID
5. **Get House Details** → Verify Comment appears and AverageRating is calculated
6. **Update Comment** → Verify update
7. **Delete Comment** → Verify deletion

### 2. Cross-Service Communication
- **Get House Details** → Should fetch LanlordName from Auth Service
- **Get Comments** → Should fetch UserName from Auth Service
- **Calculate AverageRating** → Should calculate from all Comments

---

## 📊 Test Data

### Seeded Users (LabAuth)
| Email | Password | Role | UserID |
|-------|----------|------|--------|
| student1@example.com | Student123! | Student | 1 |
| student2@example.com | Student123! | Student | 2 |
| student3@example.com | Student123! | Student | 3 |
| student4@example.com | Student123! | Student | 4 |
| student5@example.com | Student123! | Student | 5 |

### Seeded Lanlords (LabAuth)
| Email | Password | LanlordID | Status |
|-------|----------|-----------|--------|
| lanlord1@example.com | Lanlord123! | 1 | Verified |
| lanlord2@example.com | Lanlord123! | 2 | Verified |
| lanlord3@example.com | Lanlord123! | 3 | Pending |
| lanlord4@example.com | Lanlord123! | 4 | Verified |
| lanlord5@example.com | Lanlord123! | 5 | Pending |

### Seeded Admins (LabAuth)
| Email | Password | AdminID |
|-------|----------|---------|
| admin@example.com | Admin123! | 1 |
| admin2@example.com | Admin123! | 2 |

### Seeded Houses (LabService)
- **8 houses** với IDs 1-8
- Belonging to LanlordIDs 1-5
- Mix of Available và Rented status

### Seeded Comments (LabService)
- **8 comments** với IDs 1-8
- From UserIDs 1-5
- For HouseIDs 1-8
- Ratings từ 3-5 sao

---

## 🚀 How to Run Tests

### Using HTTP Files (VS Code REST Client)
1. Mở file `LabAuth.http` hoặc `LabService.http`
2. Click vào "Send Request" phía trên mỗi request
3. Xem kết quả trong Response panel

### Using Postman
1. Import các requests từ HTTP files
2. Set up environment variables:
   - `LabAuth_HostAddress`: http://localhost:5221
   - `LabService_HostAddress`: http://localhost:5126
   - `StudentToken`: Token từ login student
   - `LanlordToken`: Token từ login lanlord
   - `AdminToken`: Token từ login admin

### Using cURL
```bash
# Login Student
curl -X POST http://localhost:5221/Auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"student1@example.com","password":"Student123!","typeRole":"Student"}'

# Create House (replace TOKEN with actual token)
curl -X POST http://localhost:5126/api/Houses \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer TOKEN" \
  -d '{"address":"123 Test St","city":"HCM","price":5000000,"area":30,"description":"Test house"}'
```

---

## ✅ Test Checklist

### LabAuth
- [ ] Register Student - Success
- [ ] Register Student - Validation Failures
- [ ] Register Lanlord - Success
- [ ] Register Lanlord - Missing Phone
- [ ] Login Student - Success
- [ ] Login Student - Wrong Password
- [ ] Login Lanlord - Success
- [ ] Login Admin - Success
- [ ] Login - Invalid TypeRole

### LabService
- [ ] Create House - Success (as Lanlord)
- [ ] Create House - Without Auth
- [ ] Create House - As Student (should fail)
- [ ] Get House - Success
- [ ] Get House - Not Found
- [ ] Update House - Success (Owner)
- [ ] Update House - Not Owner (should fail)
- [ ] Delete House - Success (Owner)
- [ ] Create Comment - Success (as Student)
- [ ] Create Comment - Without Auth
- [ ] Get Comments - Success
- [ ] Update Comment - Success (Owner)
- [ ] Update Comment - Not Owner (should fail)
- [ ] Delete Comment - Success (Owner)
- [ ] Integration - Get House Details with Comments

---

## 📝 Notes

1. **Token Management:** Sau khi login, lưu token vào biến để dùng cho các requests sau
2. **Authorization:** Một số endpoints yêu cầu Bearer token trong header
3. **Validation:** FluentValidation sẽ tự động validate và trả về lỗi chi tiết
4. **Ownership:** Chỉ owner mới được update/delete resource của mình
5. **Cross-Service:** LabService cần LabAuth chạy để lấy user/lanlord names

