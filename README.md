# Modular E-Commerce (Microservices, .NET 8, Saga Orchestration)

## Architecture

- API Gateway: YARP reverse proxy with centralized JWT validation
- Services:
  - AuthService: user registration/login + JWT issuance
  - OrderService: saga orchestrator (Create Order → Reserve Stock → Process Payment → Release Stock on failure → Complete Order)
  - InventoryService: stock reservation/release via RabbitMQ events
  - PaymentService: payment processing via RabbitMQ events
- Infrastructure:
  - SQL Server (database per service)
  - RabbitMQ (async messaging + DLQ)
  - Redis (caching)
- Cross-cutting:
  - Correlation ID middleware (`X-Correlation-ID`)
  - Serilog structured logging
  - CQRS + MediatR
  - Idempotent message handling (Inbox table per service)

## Run (Docker)

Make sure Docker Desktop is running (Linux containers).

```bash
docker compose up --build
```

- API Gateway: http://localhost:5000
- Health via gateway: `/auth/health`, `/orders/health`, `/inventory/health`, `/payment/health`
- RabbitMQ Management: http://localhost:15672 (guest/guest)
- SQL Server: localhost,1433 (sa / as)

## Quickstart

1) Register and login (no auth required)

```bash
curl -X POST http://localhost:5000/auth/register -H "Content-Type: application/json" -d "{\"userName\":\"alice\",\"password\":\"Passw0rd!\"}"

TOKEN=$(curl -s -X POST http://localhost:5000/auth/login -H "Content-Type: application/json" -d "{\"userName\":\"alice\",\"password\":\"Passw0rd!\"}" | python -c "import sys,json; print(json.load(sys.stdin)['accessToken'])")
```

2) Seed inventory (requires auth)

```bash
curl -X POST http://localhost:5000/inventory/seed \\
  -H "Authorization: Bearer $TOKEN" \\
  -H "Content-Type: application/json" \\
  -d "[{\"productId\":\"11111111-1111-1111-1111-111111111111\",\"availableQuantity\":10}]"
```

3) Create order (requires auth)

```bash
curl -X POST http://localhost:5000/orders \\
  -H "Authorization: Bearer $TOKEN" \\
  -H "Content-Type: application/json" \\
  -d "{\"customerId\":\"00000000-0000-0000-0000-000000000000\",\"items\":[{\"productId\":\"11111111-1111-1111-1111-111111111111\",\"quantity\":1,\"unitPrice\":25.00}]}"
```

The gateway injects `X-User-Id` from the validated JWT into downstream requests. OrderService uses that customer id for the order.

## Notes

- DLQ: queues are configured with `x-dead-letter-exchange=dlx` and `x-dead-letter-routing-key=dead-letter`; the RabbitMQ container loads the `dlx` exchange and `dead-letter` queue via `rabbitmq/definitions.json`.
- Payment rule: `Amount <= 1000` succeeds; otherwise fails and triggers stock release.
