The Personal Finance Manager is a full-featured web application that allows users to track income, expenses, and savings goals, helping them manage their personal finances more effectively.


🚀 Features

User Authentication
Secure registration and login system.
Each user's data is kept private using identity-based filtering.


Income Management
Add, view, and delete income entries.
Fields: Amount, Source, DateReceived, Notes.

Expense Tracking
Categorized expense tracking with date, description, and amount.
Dynamically loaded categories using SelectList.

Savings Goals
Set and monitor personal saving goals.

Dashboard
Personalized dashboard showing the logged-in user’s name.
Summary and quick links to income, expenses, and savings.


Responsive UI
Clean Bootstrap 5-based interface with layout customization.
Sidebar hidden for guest users (login/register page only).



🛠️ Technologies Used

Backend	ASP.NET Core MVC (Model-View-Controller)
Frontend Styling	Bootstrap 5 CDN
Database	Entity Framework Core + SQL Server
Authentication	ASP.NET Core Identity
Data Models	C# POCO Models with Annotations
View Engine	Razor Views (.cshtml)
Validation	Data Annotations + Client-side Scripts
Security	Anti-forgery tokens, Role-based access
Dev Tools	Visual Studio, NuGet, Git



📁 Folder Structure

/Models – C# classes for Income, Expense, Category, SavingsGoal, User
/Controllers – Business logic and database operations
/Views – Razor views for UI (Index, Create, Edit, etc.)
/Views/Shared/_Layout.cshtml – Master page with Bootstrap integration




🧠 Key Learning Outcomes

Building a complete full-stack .NET MVC application from scratch.
Managing user data securely using Identity and Entity Framework.
Creating clean, reusable UIs with Bootstrap and Razor.
Implementing relationships (e.g., Expense ↔ Category) and dropdowns.
Debugging ModelState and handling form validation correctly.
