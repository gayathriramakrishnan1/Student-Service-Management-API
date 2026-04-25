# 🎓 Student Service Management API

A **RESTful Web API** built using **ASP.NET Core** for managing student-related services such as **Aadhar details, School details, and Hotel details** with proper database relationships.

---

## 🚀 Features

* 🔐 Clean layered architecture (Controller, BL, Repository)
* 📦 Entity Framework Core with SQL Server
* 🔄 Full CRUD operations
* 🔗 Relationship handling:

  * One-to-One (User ↔ Aadhar)
  * One-to-Many (User → School)
  * Many-to-Many (User ↔ Hotel)
* ⚡ Scalable and maintainable code structure

---

## 🛠️ Tech Stack

* **Backend**: ASP.NET Core Web API
* **Database**: SQL Server
* **ORM**: Entity Framework Core
* **Language**: C#

---

## 🗂️ Project Structure

```
Controllers/          → API endpoints
BusinessLogic/        → Business logic layer
BusinessRepository/   → Data access layer
DatabaseContext/      → DB connection
Entity/Model/         → Database entities
Request/Response/     → DTOs
```

---

## 🧩 Database Relationships

### 🔹 1. One-to-One (User ↔ Aadhar)

* Each **User has exactly one Aadhar**
* Each **Aadhar belongs to one User**

```
User ---- 1 : 1 ---- Aadhar
```

---

### 🔹 2. One-to-Many (User → School)

* One **User can have multiple School records**
* Each **School belongs to one User**

```
User ---- 1 : N ---- School
```

---

### 🔹 3. Many-to-Many (User ↔ Hotel)

* One **User can book multiple Hotels**
* One **Hotel can be used by multiple Users**

```
User ---- N : M ---- Hotel
```

---

## 📌 API Endpoints (Sample)

### 👤 User

* `POST /api/user` → Create user
* `GET /api/user` → Get all users
* `DELETE /api/user/{id}` → Delete user

### 🪪 Aadhar

* `POST /api/aadhar` → Add Aadhar
* `GET /api/aadhar/{id}` → Get Aadhar

### 🏫 School

* `POST /api/school` → Add school details
* `GET /api/school` → Get schools

### 🏨 Hotel

* `POST /api/hotel` → Add hotel
* `GET /api/hotel` → Get hotels

---

## ⚙️ How to Run the Project

1. Clone the repository:

```
git clone https://github.com/your-username/Student-Service-Management-API.git
```

2. Open in Visual Studio

3. Configure **SQL Server connection string** in:

```
appsettings.json
```

4. Run migrations:

```
Add-Migration InitialCreate
Update-Database
```

5. Run the project:

```
Ctrl + F5
```

---

## 📊 Key Concepts Used

* Dependency Injection
* Repository Pattern
* DTO (Request/Response Models)
* Async/Await
* Entity Relationships

---

## 🎯 Learning Outcome

This project demonstrates:

* How to design real-world APIs
* Handling complex database relationships
* Clean architecture in ASP.NET Core

---

## 📌 Future Improvements

* JWT Authentication
* Role-based Authorization
* Swagger Documentation
* Logging & Exception Handling

---

## 🙌 Author

**Gayathri Ramakrishnan**
