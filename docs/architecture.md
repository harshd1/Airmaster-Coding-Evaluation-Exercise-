# Global E-Commerce Order Management Platform

## Overview

This project demonstrates a scalable Azure-ready e-commerce order management platform.
It includes a product catalog frontend, order placement, payment integration, shipping status, admin analytics, and security features.

## Architecture

### Key components

- Angular frontend for product browsing, checkout, and admin dashboards.
- ASP.NET Core backend with:
  - API Gateway / Controllers
  - Order processing service
  - Payment service with retry and circuit breaker patterns
  - Shipping integration service
  - Analytics data capture
- Database layer simulated with in-memory repositories for this sample, intended for SQL/Azure Cosmos DB in production.
- Azure-ready design: App Services, Azure Functions, Cosmos DB, Event Grid, Service Bus, Application Gateway.

### High-level architecture

- Frontend: Angular SPA
- Backend: REST API
- Data stores: catalog, orders, payments, shipping status, analytics
- Messaging: queues for asynchronous order fulfillment and dead-letter handling
- Real-time updates: WebSockets or SignalR
- Authentication: JWT / OAuth
- Payment providers: Stripe/PayPal simulation

## Database schema

### Product
- `ProductId`: GUID
- `Name`: string
- `Description`: string
- `Price`: decimal
- `Stock`: int
- `Category`: string

### Order
- `OrderId`: GUID
- `UserId`: GUID
- `OrderDate`: DateTime
- `Status`: string
- `TotalAmount`: decimal
- `Items`: list of order items
- `PaymentStatus`: string
- `ShippingStatus`: string

### Payment
- `PaymentId`: GUID
- `OrderId`: GUID
- `PaymentProvider`: string
- `Status`: string
- `Amount`: decimal
- `CreatedAt`: DateTime

### ShippingStatus
- `ShippingId`: GUID
- `OrderId`: GUID
- `Carrier`: string
- `TrackingNumber`: string
- `Status`: string
- `EstimatedDelivery`: DateTime

## Microservice boundaries

1. **Catalog Service**
   - Exposes product data
   - Uses cache for static catalog
2. **Order Service**
   - Creates and updates orders
   - Tracks payment and shipping state
3. **Payment Service**
   - Integrates with Stripe/PayPal
   - Implements retries and circuit breaker
4. **Shipping Service**
   - Calls FedEx/UPS APIs
   - Updates shipping tracking status
5. **Analytics Service**
   - Captures clickstream and conversion events
   - Writes to data lake / analytics store

## Scaling strategy

- Use Azure App Service / Azure Kubernetes Service for backend services.
- Use Azure Front Door for global traffic and caching.
- Use Azure Cache for Redis for product catalog and session cache.
- Use Azure SQL Database or Cosmos DB with autoscale for dynamic order data.
- Use Azure Service Bus for async order processing and dead-letter queues.
- Use Azure Functions for serverless event-driven workers.
- Use Application Insights for monitoring and alerting.

## Fault tolerance

- Retry failed payments with exponential backoff.
- Circuit breaker to avoid repeated payment provider failures.
- Dead-letter queue for orders that fail processing after retries.
- Auto-scale database and service tier for write/read spikes.

## Security considerations

- Use HTTPS and TLS for all transport.
- Store sensitive payment tokens encrypted and never persist raw card data.
- Use Azure Key Vault to manage secrets.
- Use JWT/OAuth for user authentication and role-based authorization.
- Implement API rate limiting and throttling.
- Follow PCI DSS by tokenizing payment data and isolating payment flows.
- Comply with GDPR by storing only required user data, supporting user deletion, and using data encryption.

## Bonus considerations

### Cost optimization

- Use serverless Azure Functions for event-driven workloads.
- Use Azure App Service on Linux with auto-scale rules.
- Use managed PaaS data stores and scale based on demand.
- Cache static product catalog and leverage CDN for frontend assets.
- Use reserved instances for predictable baseline traffic.

### Real-time updates

- `WebSockets` / SignalR: ideal for low-latency, user-specific order status updates.
- `Kafka` / event streaming: ideal for scalable analytics and cross-service event distribution.
- Recommended hybrid: SignalR for UI notifications and event streaming for backend processing.

### GDPR

- Use data minimization and user consent.
- Encrypt personal data at rest and in transit.
- Implement data retention policies and support data deletion requests.
- Use region-specific data residency via Azure resource groups.

### A/B testing design

- Serve experiment variants from the frontend.
- Use a feature flag / experiment service to route traffic.
- Collect conversion events into analytics store.
- Compare cohorts and iterate.
