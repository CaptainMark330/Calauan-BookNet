📚 Calauan BookNet System – Complete Documentation
1. Project Overview
Calauan BookNet is a modern library management web application built with ASP.NET Core MVC (.NET 8). It allows users to register, log in, browse books, borrow/return books, and view dashboard statistics with interactive charts. The system features a white minimalist UI, role‑based access (Admin / User), a RESTful API, and a MySQL database.

Purpose: Learning full‑stack web development using the MVC pattern, Entity Framework Core, authentication, and modern frontend techniques.

2. Technology Stack
Layer	Technologies
Frontend	HTML5, CSS3, Bootstrap 5, JavaScript, Chart.js, AOS (animations), Font Awesome / Bootstrap Icons
Backend	ASP.NET Core MVC (.NET 8), C#, Entity Framework Core, ASP.NET Core Identity
Database	MySQL (via Pomelo.EntityFrameworkCore.MySql)
API	RESTful endpoints documented with Swagger / Swashbuckle
Tools	Visual Studio Code / Visual Studio 2022, Git, MySQL Workbench / phpMyAdmin
3. Project Structure (MVC)
text
CalauanBookNet/
├── Controllers/
│   ├── HomeController.cs          # Landing, Dashboard, About, Blog, Contact
│   ├── AccountController.cs       # Register, Login, Logout
│   ├── BooksController.cs         # CRUD for books (Admin restricted)
│   ├── CategoriesController.cs    # Manage categories (Admin only)
│   ├── BorrowController.cs        # Borrow, Return, MyBorrows
│   └── Api/
│       ├── BooksApiController.cs  # REST endpoints for books
│       └── CategoriesApiController.cs # REST endpoints for categories
├── Models/
│   ├── ApplicationUser.cs         # Extended IdentityUser
│   ├── Book.cs                    # Book entity
│   ├── Category.cs                # Category entity
│   ├── BorrowRecord.cs            # Borrowing transaction
│   └── ViewModels/                # RegisterViewModel, LoginViewModel
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml         # Layout for public pages
│   │   └── _DashboardLayout.cshtml # Sidebar layout for authenticated users
│   ├── Home/
│   │   ├── Landing.cshtml         # Hero, carousel, features, stats
│   │   ├── Dashboard.cshtml       # Stats cards + doughnut/bar charts
│   │   ├── About.cshtml, Blogs.cshtml, Contact.cshtml
│   ├── Books/                     # Index, Details, Create, Edit, Delete
│   ├── Categories/                # Index, Create, Edit, Delete
│   ├── Borrow/MyBorrows.cshtml    # List of borrowed books + return button
│   └── Account/                   # Register.cshtml, Login.cshtml
├── Data/
│   ├── ApplicationDbContext.cs    # DbContext with Fluent API configurations
│   └── SeedData.cs                # Initial roles, admin, users, categories
├── wwwroot/
│   ├── css/
│   │   ├── site.css               # Global & dashboard styles
│   │   └── landing.css            # Landing page specific styles
│   ├── js/
│   │   ├── site.js                # Sidebar toggle, alerts
│   │   └── landing.js             # AOS, smooth scroll, counter animation
│   └── images/                    # (optional) cover images
├── appsettings.json               # Connection string, logging
└── Program.cs                     # Services configuration + middleware
4. Database Design (MySQL)
Tables created by Entity Framework + Identity
Table Name	Description
Books	Stores book details (Title, Author, ISBN, TotalCopies, AvailableCopies, CategoryId, etc.)
Categories	Book categories (Name, Description)
BorrowRecords	Borrowing transactions (BorrowDate, DueDate, ReturnDate, Status, BookId, UserId)
AspNetUsers	Identity users – extended with FirstName, LastName, DateRegistered, IsActive
AspNetRoles	Admin / User roles
AspNetUserRoles	Junction table for user‑role assignments
AspNetUserClaims, AspNetUserLogins, AspNetRoleClaims, AspNetUserTokens – standard Identity tables	
Relationships
Category → Books : One‑to‑many (a category has many books, a book belongs to one category)

Book → BorrowRecord : One‑to‑many (a book can be borrowed many times)

User → BorrowRecord : One‑to‑many (a user can have many borrow records)

Key Columns & Constraints
Books.ISBN – unique index

Categories.Name – unique index

BorrowRecords.DueDate – computed as BorrowDate + 14 days

Books.AvailableCopies – updated automatically on borrow/return (trigger logic in C#)

5. Frontend – Detailed Walkthrough
5.1 Layouts
_Layout.cshtml – Used for unauthenticated visitors (landing page, about, blogs, contact). Contains a transparent navigation bar, footer, and AOS animations.

_DashboardLayout.cshtml – Used after login. Features a collapsible sidebar (white background, minimal shadow), a top bar with user menu, and a main content area. The sidebar shows different menu items based on role (Admin sees “Categories”, “Users”, “Reports”).

5.2 Landing Page (Landing.cshtml)
Hero section – Gradient background with animated stats (books, readers, categories). Call‑to‑action buttons.

Statistics counters – Animated number counters using Intersection Observer.

Featured books carousel – Bootstrap carousel showing up to 8 books (4 per slide). Book cards display title, author, category badge, availability.

Features section – Three cards (Fast & Efficient, Secure & Reliable, Mobile Friendly).

About section – Image + bullet points + “Learn More” link.

Blog preview – Three blog cards with image, category badge, title, excerpt, read‑more link.

Contact section – Contact info cards (address, email, phone, hours) + a contact form (static UI – can be extended).

Newsletter signup – Email input + subscribe button.

Footer – Quick links, resources, contact info, social icons, copyright.

5.3 Dashboard (Dashboard.cshtml)
Statistics cards – Total books, available books, active borrows, overdue count.

Charts (Chart.js)

Admin: Doughnut chart for borrowing status (Active / Overdue / Returned) and another doughnut for books by category.

User: Doughnut chart for personal borrowing status + bar chart for reading summary (total borrowed, active, returned, overdue).

Quick actions – Buttons to browse books, my borrows, add book (admin), manage categories (admin).

Recent books table – Shows latest added books with availability badges.

Admin only – Recent borrowing activities table (user, book, borrow date, due date, status).

5.4 Books Page (Books/Index.cshtml)
Grid of book cards (responsive columns). Each card shows title, author, category badge, availability badge, copy count, and action buttons (Details, Edit/Delete for admin).

“Add New Book” button for admin.

5.5 Book Details (Books/Details.cshtml)
Left column: book cover placeholder / image, availability badge, copies info.

Borrow button – Shown only if user is logged in and book is available. Hidden if not authenticated or unavailable.

Right column: full details (ISBN, category, publisher, year, description).

5.6 My Borrows (Borrow/MyBorrows.cshtml)
List of borrowed books as cards. Each card shows:

Book title, author, status badge (Borrowed, Overdue, Returned)

Borrow date, due date, return date (if returned)

Return button – visible only if not yet returned

Overdue warning (if due date passed)

“Browse Books” button to go back to book list.

5.7 Responsive Design
Sidebar collapses on screens < 1024px; toggle button appears in top bar.

Book cards and stats cards stack vertically on mobile.

Font sizes and padding adjust accordingly.

6. Backend – Detailed Walkthrough
6.1 Authentication & Authorization
ASP.NET Core Identity with custom ApplicationUser (added FirstName, LastName, DateRegistered, IsActive).

Password requirements: minimum 6 characters, at least one digit, one lowercase letter (no uppercase / special char required).

Roles: Admin and User created in SeedData.

Authorization attributes:

[Authorize] on BooksController, BorrowController, CategoriesController.

[Authorize(Roles = "Admin")] on Create/Edit/Delete actions for books and categories.

6.2 Controllers & Key Actions
Controller	Action / Endpoint	Description
HomeController	Index()	Landing page for guests, redirects to Dashboard if logged in
Dashboard()	Dashboard with stats and charts
About(), Blogs(), Contact()	Static informational pages
AccountController	Register() (GET/POST)	User registration, assigns “User” role
Login() (GET/POST)	Signs in user, redirects to returnUrl or Home
Logout()	Signs out
BooksController	Index()	List all books (with category)
Details(id)	Show single book details
Create() (GET/POST) – Admin only	Add new book
Edit() (GET/POST) – Admin only	Update book
Delete() (GET/POST) – Admin only	Remove book
CategoriesController	Index(), Create(), Edit(), Delete() – Admin only	Manage categories
BorrowController	MyBorrows()	List logged‑in user’s borrow records
Borrow(bookId) (POST)	Borrow a book (checks availability, limit 3)
Return(borrowId) (POST)	Return a book, updates available copies
6.3 REST API (Swagger)
Base route: /api/books and /api/categories

Methods implemented:

GET /api/books → returns all books (simplified object with category name)

GET /api/books/{id} → single book

POST /api/books → create a new book (expects JSON)

PUT /api/books/{id} → update book

DELETE /api/books/{id} → delete book

GET /api/categories → all categories with book count

GET /api/categories/{id} → category details + list of books in that category

Swagger UI available at /swagger – allows testing endpoints directly.

6.4 Business Logic in Borrowing
Check if book exists and has AvailableCopies > 0.

Check if user already has an active borrow for the same book.

Check active borrow count < 3 (configurable).

Create BorrowRecord with BorrowDate = DateTime.UtcNow, DueDate = BorrowDate.AddDays(14), Status = "Borrowed".

Decrease Book.AvailableCopies by 1.

On return: set ReturnDate = DateTime.UtcNow, Status = "Returned", increase AvailableCopies by 1.

6.5 Dependency Injection
ApplicationDbContext registered as scoped service.

UserManager<T>, SignInManager<T> injected by Identity.

Controllers receive ApplicationDbContext via constructor injection.

7. Developer Information
7.1 Tools Used
IDE: Visual Studio Code (or Visual Studio 2022)

Version Control: Git (optional)

Database Management: MySQL Workbench, phpMyAdmin (XAMPP)

API Testing: Swagger UI (built‑in)

7.2 Packages / NuGet Libraries
Package Name	Purpose
Microsoft.EntityFrameworkCore	Core EF ORM
Pomelo.EntityFrameworkCore.MySql	MySQL provider for EF Core
Microsoft.EntityFrameworkCore.Tools	Migrations and database commands
Microsoft.AspNetCore.Identity.EntityFrameworkCore	Identity framework with EF
Swashbuckle.AspNetCore	Swagger / OpenAPI documentation for API
Microsoft.AspNetCore.Identity.UI	(optional) pre‑built Identity UI (not used here)
7.3 Environment Setup
.NET SDK: 8.0.x

MySQL Server: 8.0 or higher (or MariaDB 10.5+)

Connection string in appsettings.json:

json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;port=3306;database=CalauanBookNet;user=root;password=yourpassword"
}
7.4 Running the Project (Step by Step)
Clone / download the source code.

Install .NET 8 SDK.

Start MySQL server (XAMPP or standalone).

Update the connection string password.

Open terminal in project folder and run:

bash
dotnet restore
dotnet ef database update
dotnet run
Browse to https://localhost:5001

Default admin: admin@calauanlibrary.com / Admin123!

7.5 Seed Data – Initial Accounts
Role	Email	Password	Name
Admin	admin@calauanlibrary.com	Admin123!	Admin User
User	juan@email.com	User123!	Juan Dela Cruz
User	maria@email.com	User123!	Maria Santos
User	pedro@email.com	User123!	Pedro Garcia
Also seeded: 5 categories (Fiction, Non‑Fiction, Science, History, Technology) and 20 sample books.

8. Key Learning Outcomes
Understanding MVC architecture (Models – Views – Controllers)

CRUD operations using Entity Framework Core

Authentication & Authorization with ASP.NET Core Identity

REST API development and documentation with Swagger

Database relationships (one‑to‑many, foreign keys)

Modern UI design – white minimalist theme, responsive sidebar, carousels, animations

Data visualisation with Chart.js (doughnut and bar charts)

Dependency Injection and configuration in Program.cs

9. Future Enhancements (Optional)
Add search/filter functionality on Books page.

Email reminders for due dates.

User profile page with profile picture upload.

Export borrowing history to PDF/Excel.

Book cover image upload.

Book reviews and rating system.

Real‑time notifications for overdue books.

10. Conclusion
Calauan BookNet is a complete, production‑ready learning project that demonstrates modern web development practices using the .NET ecosystem. It is suitable for beginners to understand how a real‑world application is structured and for intermediate developers to extend with additional features.

Developer: Built as part of a mentorship exercise – all code follows clean, beginner‑friendly conventions.

For any questions or contributions, please refer to the inline comments in the source code.

