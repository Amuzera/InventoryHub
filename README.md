
# InventoryHub

## Overview
This project integrates a Blazor WebAssembly front end with a Minimal API back end to serve a standardized product list with nested category data. I used Microsoft Copilot throughout to speed up code generation, guide debugging, and suggest optimizations.

## 1) Generating and refining integration code
- **Client bootstrap & DI**: Copilot completed the `Program.cs` pattern for Blazor WASM, wiring `HttpClient` and reading a base URL from `wwwroot/appsettings.json`. This made it trivial to switch ports/hosts without code changes.
- **Service-first data access**: Copilot suggested introducing a `ProductService` so all data access happens in one place. This made route updates and error handling consistent and reduced duplication.

## 2) Debugging integration issues
- **Route mismatch**: Copilot spotted the discrepancy between `/api/products` and `/api/productlist` and updated the front end to call the new route from a single service method.
- **CORS**: Copilot provided the minimal CORS policy for development to unblock cross-origin requests during local testing.
- **Malformed JSON handling**: Copilot recommended wrapping deserialization in try/catch and using strong typing to surface schema issues early.

## 3) Structuring JSON responses
- **Schema alignment**: Copilot proposed a typed `Product`/`Category` model (using `decimal` for `Price`) and mirrored it in the server’s response. Keeping a single source of truth eliminated subtle schema drift.
- **Standardization**: The server returns a stable, nested JSON object that the client can reliably render.

## 4) Performance optimization
- **Front-end caching**: Copilot authored a small in-memory cache (5-minute TTL) in `ProductService`, preventing redundant calls when navigating in the SPA.
- **Server-side caching**: Copilot suggested enabling Response Caching and setting `Cache-Control` headers so that repeat requests are often satisfied by the browser/edge cache.
- **Refactoring**: Copilot consolidated repeated fetch/try-catch code into `ProductService`, decreasing duplication and improving maintainability.

## ▶️ How to Run

- Start the API (ServerApp)
- dotnet run (or via IDE)
- Ensure it’s reachable at the URL in ClientApp/wwwroot/appsettings.json
- Endpoint: GET /api/productlist
- Start the Client (ClientApp)
- dotnet run (or via dap/IDE)
- Open the app in your browser and navigate to:
/fetchproducts (e.g., http://localhost:xxxx/fetchproducts)
- You should see the product list with category names.
- Use browser DevTools → Network to confirm the single API call and caching behavior.

## ⚠️ Important Notice
Testers must update **ClientApp/wwwroot/appsettings.json** to match their API host/port:

```json
{
  "ApiBase": "http://localhost:5005/"
}
```
