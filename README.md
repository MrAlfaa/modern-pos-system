# Modern POS System - Dashboard Branch

This branch is a core-operations variant of the Modern POS System. It keeps the daily retail workflow focused on login, dashboard, POS billing, products, inventory, customers, suppliers, and sales history.

## Included Features

- Modern login and logout flow
- Role-based sidebar access for the retained screens
- Dashboard overview
- POS billing with loyalty-aware checkout
- Product management with Cloudinary image upload or manual image URL fallback
- Inventory overview and stock adjustments
- Customer and supplier management
- Sales history and invoice viewing

## Removed From This Branch

- Forecasting module and automatic forecast scheduler
- Python FastAPI forecasting service
- ML model assets
- In-app Reports module
- Purchases / GRN screen
- Users, Role Permissions, and Settings screens
- Thesis, proposal, and report-generation documents

## Tech Stack

- Frontend: ASP.NET Core MVC, Razor, Bootstrap 5, JavaScript
- Backend: ASP.NET Core 8
- Database: MongoDB Atlas
- Media: Cloudinary

## How To Run

Open a terminal in the project root:

```powershell
cd "e:\PROJECTS\Out Source Project\Modern Pos System"
```

If your machine only has .NET 10 installed, set:

```powershell
$env:DOTNET_ROLL_FORWARD="Major"
```

Then restore, build, and run:

```powershell
dotnet restore
dotnet build
dotnet run --no-launch-profile --urls http://localhost:5099
```

Open the app in the browser:

```text
http://localhost:5099
```

## Seeded Login Accounts

- `admin / Admin@123`
- `cashier / Cashier@123`
- `manager / Manager@123`

## Cloudinary Setup

Configure Cloudinary locally with user secrets:

```powershell
dotnet user-secrets set "Cloudinary:CloudName" "your-cloud-name"
dotnet user-secrets set "Cloudinary:ApiKey" "your-api-key"
dotnet user-secrets set "Cloudinary:ApiSecret" "your-api-secret"
dotnet user-secrets set "Cloudinary:Folder" "modern-pos-system/products"
```

If no file is uploaded, the product form still supports a direct `ImageUrl`.

## Port In Use

If `dotnet run` says the address is already in use, another instance of the app is already running on that port. Either open the running app, stop the old process, or use another port:

```powershell
dotnet run --no-launch-profile --urls http://localhost:5100
```
