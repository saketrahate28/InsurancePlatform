# Insurance Platform

A comprehensive insurance management system built with Clean Architecture, .NET 10, and Entity Framework Core.

## 🏗️ Architecture

- **Clean Architecture** (Domain, Application, Persistence, API)
- **.NET 10** with C# 12
- **Entity Framework Core 10.0**
- **Database:** PostgreSQL / Oracle 21c

## 📊 Modules

1. **Configuration** - Master data (Countries, Currencies, FOB, etc.)
2. **Product** - Insurance products and pricing
3. **Member** - Member management and enrollment
4. **Contract** - Contract and endorsement management
5. **Billing** - Billing, invoicing, and payments

## 🗄️ Database

- **Total Tables:** 31
- **Total Entities:** 31
- **Total Enums:** 20

## 🚀 Getting Started

### Prerequisites
- .NET 10 SDK
- PostgreSQL 14+ or Oracle 21c
- Visual Studio 2022 / VS Code

### Setup
1. Clone the repository
```bash
git clone https://github.com/saketrahate28/InsurancePlatform.git
cd InsurancePlatform
```

2. Update connection string in `src/Presentation/InsurancePlatform.API/appsettings.json`

3. Run migrations
```bash
dotnet ef database update --project src/Infrastructure/InsurancePlatform.Persistence --startup-project src/Presentation/InsurancePlatform.API
```

4. Run the API
```bash
dotnet run --project src/Presentation/InsurancePlatform.API
```

5. Open Swagger UI: `https://localhost:5001/swagger`

## 📁 Project Structure

```
InsurancePlatform/
├── src/
│   ├── Core/
│   │   ├── InsurancePlatform.Domain/
│   │   └── InsurancePlatform.Application/
│   ├── Infrastructure/
│   │   └── InsurancePlatform.Persistence/
│   └── Presentation/
│       └── InsurancePlatform.API/
└── InsurancePlatform.sln
```

## 🎯 Features

- ✅ Clean Architecture
- ✅ CQRS Pattern Ready
- ✅ Repository Pattern
- ✅ Entity Framework Core
- ✅ Soft Delete Support
- ✅ Audit Fields
- ✅ Self-Referencing Relationships
- ✅ Cross-Module Relationships

## 📝 License

MIT License

## 👤 Author

**Saket Rahate**
- GitHub: [@saketrahate28](https://github.com/saketrahate28)
