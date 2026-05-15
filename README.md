# Airmaster Global E-Commerce Order Management Demo

This repository contains a sample solution for the Airmaster Coding Evaluation Exercise. It includes:

- `backend`: ASP.NET Core Web API for order management, payments, shipping status, analytics, authentication, and retry/fault handling.
- `frontend`: Angular application for browsing products, placing orders, real-time order status updates, and admin analytics.
- `docs/architecture.md`: System design documentation with architecture, schema, microservices, security, and scaling strategy.

## Technologies

- Backend: C#, ASP.NET Core 7.0
- Frontend: Angular, TypeScript, HTML, CSS

## How to run

### Backend
1. Open a terminal in `backend`
2. Run: `dotnet run`
3. The API will start on `https://localhost:7123` or `http://localhost:5123`

### Frontend
1. Open a terminal in `frontend`
2. Install dependencies: `npm install`
3. Run: `npm start`
4. Open `http://localhost:4200`

## Project structure

- `backend/`: ASP.NET Core API project
- `frontend/`: Angular frontend application
- `docs/architecture.md`: Detailed system design document
