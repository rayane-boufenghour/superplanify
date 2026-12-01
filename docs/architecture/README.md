# High-level architecture

SuperPlanify currently consists of a Next.js frontend deployed on Cloudflare, Clerk for authentication, and an ASP.NET Core API backed by PostgreSQL.

```mermaid
flowchart LR
    user[User]
    browser[Browser]

    subgraph Frontend
        frontend[Next.js - Cloudflare]
    end

    subgraph Authentication
        clerk[Clerk]
    end

    subgraph Backend
        api[ASP.NET Core API]
        db[(PostgreSQL)]
    end

    user --> browser
    browser --> frontend
    frontend <-->|Authentication| clerk
    frontend -->|Authenticated requests| api
    api -.->|Retrieve signing keys| clerk
    api <-->|Read / Write| db
```
