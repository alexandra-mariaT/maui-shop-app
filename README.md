# 🛒 Shop App 

A cross-platform e-commerce application built with .NET MAUI and Entity Framework Core.

✨ Features
- User Management: Registration, login, and role-based access control.
- Product Catalog: Browse and filter products by categories.
- Admin Panel: Complete management of products, categories, and users.
- Shopping Experience: Inventory management and product browsing.

📁 Project Structure
```
Proiect3MIP/
├── Shop.App/           # MAUI frontend application
├── Shop.Data/          # Business logic and data access layer
└── Proiect3MIP.sln     # Solution file
```

🚀 Start the app
- Clone & Config: Clone repo and set ADMIN_USERNAME, ADMIN_PASSWORD in .env.
- Run the App (Windows):
- 
  $ cd Shop.App dotnet run -f net9.0-windows10.0.19041.0

🏗️ Tech Stack
- Frontend: .NET MAUI (XAML)
- Backend: Entity Framework Core
- Database: SQLite (Local storage)

💡 Future Implementations
- Shopping Cart: Add products to cart and manage quantities.
- Wishlist: Save favorite products for later purchase.
- Cloud Sync: Migration from local SQLite to a cloud SQL Server.

