# gRPC Microservices Demo with .NET Aspire

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![gRPC](https://img.shields.io/badge/Protocol-gRPC-333333?logo=google)
![Aspire](https://img.shields.io/badge/Orchestrator-.NET%20Aspire-512BD4)

A practical implementation of **gRPC** communication between microservices, orchestrated by **.NET Aspire**. This project goes beyond basic theory to demonstrate a working "proto-first" architecture where a generic client utilizes a gRPC server for Service-to-Service communication.

## 🚀 Key Features

*   **gRPC Implementation**: Full CRUD operations using Protocol Buffers (`.proto`) for high-performance communication.
*   **Proto-First Architecture**: Shared `ProtoFiles` library ensuring contract consistency between calling services.
*   **.NET Aspire Orchestration**: Seamless orchestration of Client and Server microservices with built-in dashboard for logs, traces, and metrics.
*   **Scalar & OpenAPI**: Modern API capabilities on the client-side for easy testing and interaction.
*   **Clean Microservices Pattern**: Distinct separation of concerns with a dedicated Client API and a backend gRPC Server.

## 🏗️ Architecture

The solution consists of three main components:

1.  **ProductGrpcServer**: A dedicated backend service that implements the `ProductRpc` definitions. It handles the core business logic and direct data operations via gRPC.
2.  **ProductGripcClient**: A lightweight Web API Gateway that acts as a client. It exposes HTTP endpoints (via Controllers) which internally communicate with the backend server using gRPC calls.
3.  **AspireHost**: The orchestrator that manages the startup, environment variables, and lifespan of both services, providing a unified developer dashboard.

```mermaid
graph TD
    User[User / External] -->|HTTP POST /api/products| Client[Product Client API]
    Client -->|gRPC :5225| Server[Product Server]
    
    subgraph "Shared Library"
        Proto[ProtoFiles (.proto)]
    end
    
    Server -.-> Proto
    Client -.-> Proto
```

## 🛠️ Components

### 1. ProtoFiles
Located in `/ProtoFiles`, this project contains the **Single Source of Truth** for the API contracts.
*   `products.proto`: Defines the `ProductRpc` service and messages (Create, Read, Update, Delete).

### 2. Product Server (`ProductGrpcServer`)
*   Hosts the gRPC service implementation `ProductService`.
*   Mapped strictly to gRPC endpoints (no REST frontend).
*   Built on .NET 10.

### 3. Product Client (`ProductGripcClient`)
*   Exposes a standard RESTful API (documented with Scalar/OpenAPI).
*   Uses `Grpc.Net.Client` to channel requests to the server.
*   Demonstrates how to bridge HTTP requests to backend gRPC services.

## 🏁 Getting Started

### Prerequisites
*   [.NET 10 SDK](https://dotnet.microsoft.com/download) (LTS)
*   Visual Studio 2026 or VS Code

### Running the Application

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/amaechijude/GrpcServerClientDemo.git
    cd GrpcServerClientDemo
    ```

2.  **Run via Aspire Orchestrator:**
    Run the `AspireHost` project. This will start both the Client and Server simultaneously.
    ```bash
    dotnet run --project AspireHost/apphost.csproj
    ```

3.  **Access the Dashboard:**
    The console output will provide a link to the **Aspire Dashboard** (aka the "AppHost" URL). Open this link to see both services running.

4.  **Test the API:**
    *   From the Aspire Dashboard, click on the **Endpoint** for the `client` project.
    *   Navigate to the Scalar UI (e.g., `/scalar/v1`) to execute `POST /products` requests.
    *   The client will internally call the gRPC server and return the response.

## 📝 Usage Example

**Creating a Product (HTTP Request to Client):**

```http
POST /api/products
Content-Type: application/json

{
  "name": "Super Widget",
  "price": 899.99
}
```

**Internal Flow:**
1.  **Client** receives JSON.
2.  **Client** creates a `CreateProductGrpcRequest` protobuf message.
3.  **Client** sends gRPC message to **Server**.
4.  **Server** processes and returns `ProductGrpcResponse`.
5.  **Client** maps response back to JSON (`200 OK`).
