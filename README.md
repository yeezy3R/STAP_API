<div align="center">

# STAP API

**The REST API behind the STAP marketplace: ads, categories, users, favourites and image uploads.**

[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core%209-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet)
[![MongoDB](https://img.shields.io/badge/MongoDB-47A248?style=for-the-badge&logo=mongodb&logoColor=white)](https://www.mongodb.com/)
[![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)](https://jwt.io/)

[![Status](https://img.shields.io/badge/status-in%20development-f2c14e?style=for-the-badge&labelColor=0d1117)]()

</div>

---

> [!NOTE]
> This API is part of the [STAP](https://github.com/yeezy3R/STAP) ecosystem. It collects and serves the data that the marketplace's features depend on.

## Table of contents

- [About](#about)
- [Tech stack](#tech-stack)
- [Endpoints](#endpoints)
- [Getting started](#getting-started)
- [Project structure](#project-structure)
- [Roadmap](#roadmap)
- [Known limitations](#known-limitations)
- [What I learned](#what-i-learned)

---

## About

STAP API is an **ASP.NET Core 9** Web API that stores everything in **MongoDB**. It handles marketplace ads with search, filtering, sorting and pagination, product categories, user registration and login with **JWT tokens**, favourites, and image uploads.

## Tech stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 9 (controllers) |
| Database | MongoDB with `MongoDB.Driver` 3.9 |
| Auth | JWT Bearer tokens (`System.IdentityModel.Tokens.Jwt`), valid for 12 hours |
| Docs | OpenAPI document in development (`/openapi/v1.json`) |
| Storage | Uploaded images saved to `wwwroot/images` and served as static files |

## Endpoints

Base URL in development: `http://localhost:5123` (or `https://localhost:7225`).

### Ads — `/api/ads`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/ads` | All ads |
| `GET` | `/api/ads/{id}` | One ad |
| `GET` | `/api/ads/user/{userId}` | Ads from one user |
| `GET` | `/api/ads/filter` | Filter by `title`, `category`, `location`, `minPrice`, `maxPrice` |
| `GET` | `/api/ads/filter-multi` | Same filters with several `categories` |
| `GET` | `/api/ads/paged` | Filters plus `page` and `pageSize` |
| `GET` | `/api/ads/filter-multi-paged` | Several categories, paginated |
| `GET` | `/api/ads/filter-multi-paged-sorted` | Several categories, paginated and sorted (`sort` = `newest`, `oldest`, `price_asc`, `price_desc`) |
| `POST` | `/api/ads` | Create an ad |
| `PUT` | `/api/ads/{id}` | Update an ad |
| `DELETE` | `/api/ads/{id}` | Delete an ad |

### Categories — `/api/categories`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/categories` | All categories |
| `GET` | `/api/categories/{id}` | One category |
| `POST` | `/api/categories` | Create |
| `PUT` | `/api/categories/{id}` | Update |
| `DELETE` | `/api/categories/{id}` | Delete |

### Users — `/api/users`

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/users/register` | Create an account |
| `POST` | `/api/users/login` | Log in and receive a JWT |

### Favourites — `/api/favorites`

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/favorites` | Add a favourite |
| `GET` | `/api/favorites/{userId}` | A user's favourites |
| `DELETE` | `/api/favorites/{userId}/{adId}` | Remove a favourite |

### Uploads — `/api/upload`

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/upload/image` | Upload an image (`multipart/form-data`, field `file`). Returns `{ "imageUrl": "..." }` |

Example:

```http
GET http://localhost:5123/api/ads/filter-multi-paged-sorted?categories=Tech&categories=Books&maxPrice=50&sort=price_asc&page=1&pageSize=10
```

## Getting started

### Requirements

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or Visual Studio 2022 17.12+
- A MongoDB database (a free [MongoDB Atlas](https://www.mongodb.com/atlas) cluster works)

### Configuration

Secrets are **not** stored in `appsettings.json`. The API reads them from `appsettings.Local.json` (ignored by Git) or from environment variables.

1. Copy `STAP_API/appsettings.example.json` to `STAP_API/appsettings.Local.json`.
2. Fill in a random key of at least 32 characters and your connection string:

   ```json
   {
     "Jwt": { "Key": "A-RANDOM-KEY-WITH-AT-LEAST-32-CHARACTERS" },
     "MongoDB": { "ConnectionString": "mongodb+srv://USER:PASSWORD@server.mongodb.net/?retryWrites=true&w=majority" }
   }
   ```

   Or use environment variables: `Jwt__Key` and `MongoDB__ConnectionString`.

If either value is missing, the API stops at startup with a message telling you what to fill in.

### Run

```bash
cd STAP_API
dotnet run
```

Then try the requests in `STAP_API/STAP_API.http` from Visual Studio or VS Code.

## Project structure

```
STAP_API/
├── Program.cs                  # Configuration, JWT auth, controllers, static files
├── Controllers/
│   ├── AdsController.cs        # Ads CRUD, filters, pagination, sorting
│   ├── CategoriesController.cs # Categories CRUD
│   ├── UserCrontroller.cs      # Register and login
│   └── UploadController.cs     # Image upload
├── Models/
│   ├── Ad.cs, Category.cs, User.cs, Favorite.cs
│   └── FavoritesCrontroller.cs # Favourites endpoints
├── Services/
│   ├── MongoService.cs         # MongoDB connection and collections
│   └── JwtService.cs           # Token generation
├── Helpers/
│   └── PasswordHasher.cs       # Password hashing
├── appsettings.json            # Non-secret settings
├── appsettings.example.json    # Template for appsettings.Local.json
└── STAP_API.http               # Sample requests
```

## Roadmap

- [x] Ads, categories, users, favourites and uploads
- [x] Filters, pagination and sorting
- [x] Secrets moved out of `appsettings.json`
- [ ] Protect write endpoints with `[Authorize]`
- [ ] Switch password hashing to PBKDF2 with salt (same as the STAP app)
- [ ] Messages, trade offers and ratings endpoints
- [ ] Swagger UI and deployment

## Known limitations

- The JWT is generated at login, but no endpoint requires it yet.
- Passwords are hashed with plain SHA-256 without a salt.
- Uploaded images are stored on the server's disk, not in cloud storage.
- `FavoritesCrontroller.cs` lives in the `Models` folder and some file names have typos (`Crontroller`).

## What I learned

- Building a REST API with ASP.NET Core controllers and dependency injection.
- Querying MongoDB with filter builders, regex search, pagination and sorting.
- Issuing JWT tokens and configuring JWT Bearer authentication.
- Keeping secrets out of Git with local config files and environment variables.
- Handling `multipart/form-data` uploads and serving static files.

---

<div align="center">

Made by **[Diogo Ferreira](https://github.com/yeezy3R)** · [Portfolio](https://yeezy3R.github.io) · [LinkedIn](https://www.linkedin.com/in/diogo-ferreira-24b298446/)

</div>
