# 🛍️ Madely — Handmade Marketplace API

Madely is a **multi-vendor handmade marketplace RESTful API** built with **ASP.NET Core** and **Clean Architecture**.

The platform allows sellers to create their own stores and manage handmade products, while customers can browse products, manage their cart and wishlist, place orders, and leave reviews. Administrators have dedicated permissions for managing and monitoring the platform.

---

## 🚀 Features

### 🔐 Authentication & Authorization

* User registration and login
* JWT-based authentication
* Role-based authorization
* Support for:

  * 👑 Admin
  * 🏪 Seller
  * 🛒 Customer

### 🏪 Store Management

* Sellers can create and manage their stores
* Stores are associated with their sellers
* Products belong to stores

### 📦 Product Management

* Create and manage products
* Products are associated with:

  * Store
  * Category
* Retrieve available products

### 🗂️ Category Management

* Create categories
* Retrieve categories
* Associate products with categories

### 🛒 Shopping Cart

Customers can:

* Add products to their cart
* View their cart
* Update cart items
* Remove products from the cart

### ❤️ Wishlist

Customers can:

* Add products to their wishlist
* View their wishlist
* Remove products from their wishlist

### 📋 Orders

Customers can:

* Create orders through the shopping flow
* View their orders

Sellers can:

* View orders related to their products
* Manage order status

Administrators can:

* View platform orders
* Manage order statuses

### ⭐ Reviews

Customers can:

* Add reviews to products
* Add ratings and comments
* View product reviews
* Update their reviews
* Delete their reviews

---

## 🔄 Main User Flows

### 👑 Admin Flow


Register / Login
       ↓
JWT Authentication
       ↓
Authorize
       ↓
Admin Orders
       ↓
View / Manage Orders


### 🏪 Seller Flow


Register / Login
       ↓
JWT Authentication
       ↓
Create Store
       ↓
Create Products
       ↓
Manage Products
       ↓
View Seller Orders
       ↓
Update Order Status
```

### 🛒 Customer Flow


Register / Login
       ↓
JWT Authentication
       ↓
Browse Products
       ↓
      ┌───────────────┐
      ↓               ↓
  Wishlist          Cart
                      ↓
                  Checkout
                      ↓
                    Order
                      ↓
                   Review


---

## 🏗️ Architecture

The project follows **Clean Architecture** principles to keep the application maintainable, scalable, and separated into clear responsibilities.


Madely
│
├── Domain
│   ├── Entities
│   ├── Enums
│   └── Interfaces
│
├── Application
│   ├── DTOs
│   ├── Services
│   └── Interfaces
│
├── Infrastructure
│   ├── DbContext
│   ├── Repositories
│   ├── UnitOfWork
│   ├── Configurations
│   └── Migrations
│
└── API
    ├── Controllers
    ├── Program.cs
    └── Configuration
```

### Domain

Contains the core business entities, enums, and abstractions.

### Application

Contains application logic, DTOs, service interfaces, and business operations.

### Infrastructure

Responsible for data access and external infrastructure concerns, including:

* Entity Framework Core
* SQL Server
* Repositories
* Unit of Work
* Entity configurations
* Database migrations

### API

The presentation layer responsible for:

* RESTful API endpoints
* Controllers
* Authentication configuration
* Authorization
* Dependency Injection

---

## 🧩 Design Patterns & Principles

The project applies several software engineering practices and patterns:

* **Clean Architecture**
* **Repository Pattern**
* **Unit of Work Pattern**
* **Dependency Injection**
* **DTO Pattern**
* **Service Layer**
* **Entity Framework Core**
* **JWT Authentication**
* **Role-Based Authorization**

---

## 🛠️ Technologies

| Technology            | Usage                       |
| --------------------- | --------------------------- |
| C#                    | Programming Language        |
| ASP.NET Core Web API  | Backend Framework           |
| Entity Framework Core | ORM                         |
| SQL Server            | Database                    |
| ASP.NET Identity      | User Management             |
| JWT                   | Authentication              |
| AutoMapper            | Object Mapping              |
| Swagger / OpenAPI     | API Documentation & Testing |
| Git & GitHub          | Version Control             |

---

## 🔑 Authorization

Madely uses JWT authentication and role-based authorization.

After logging in, the generated JWT token is used to authorize requests through Swagger or another API client.

Login
  ↓
JWT Token
  ↓
Swagger Authorize
  ↓
Authenticated Request
  ↓
Role-Based Access


Different roles have different responsibilities within the system.

---

## 🧪 API Testing

The API endpoints were tested through **Swagger / OpenAPI**.

Testing covers the main application flows, including:

* Authentication
* Admin authorization
* Seller authorization
* Customer authorization
* Store management
* Product management
* Categories
* Cart
* Wishlist
* Orders
* Reviews

The testing approach focuses on validating the complete flow between modules rather than testing each endpoint independently.

For example:
User
 ↓
Authentication
 ↓
Product
 ↓
Cart / Wishlist
 ↓
Order
 ↓
Review
```

---

## 📚 API Documentation

Swagger is available when running the project locally.

After starting the API, open the Swagger UI from the project's configured Swagger endpoint.

Swagger can be used to:

* Explore available endpoints
* View request/response models
* Authenticate using JWT
* Test API endpoints
* Verify authorization rules

---

## ⚙️ Getting Started

### 1. Clone the Repository


git clone <your-repository-url>


### 2. Navigate to the Project
cd Madely

### 3. Configure the Database

Update the connection string in the API project's configuration:
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_CONNECTION_STRING"
  }
}

### 4. Apply Migrations

Run:
dotnet ef database update

If Entity Framework tools are not installed:

dotnet tool install --global dotnet-ef

### 5. Run the API

dotnet run


### 6. Open Swagger

Use the Swagger URL displayed by the application after running the API.

---

## 📁 Main Modules

```text
Authentication
     │
     ├── Admin
     ├── Seller
     └── Customer
     
Store
     │
     └── Products
     
Category
     │
     └── Products
     
Customer
     ├── Cart
     ├── Wishlist
     ├── Orders
     └── Reviews
     
Seller
     ├── Store
     ├── Products
     └── Orders
     
Admin
     └── Orders
```

---

## 🎯 Project Goals

The main goals of Madely are to demonstrate how to build a real-world marketplace backend using:

* Clean Architecture
* Secure authentication and authorization
* Role-based access control
* Entity relationships
* RESTful API design
* Separation of concerns
* Repository and Unit of Work patterns
* Database-driven business logic

---

## 👩‍💻 Author

**Yara Mohamed**

Full Stack .NET Developer
