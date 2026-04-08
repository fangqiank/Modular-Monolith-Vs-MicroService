# Modular Monolith vs Microservice

本项目通过一个订单-库存-物流的业务场景，对比**模块化单体（Modular Monolith）**与**微服务（Microservice）**两种架构的实现差异。目标框架 .NET 10，存储使用 SQLite。

## 架构对比

![Architecture Diagram](architecture.svg)

### 关键差异

| 维度 | 模块化单体 | 微服务 |
|------|-----------|--------|
| **部署** | 1 个进程，1 次部署 | 4 个独立进程 (Gateway + 3 服务) |
| **通信** | 内存中方法调用（`IEventPublisher`） | HTTP 网络调用（`HttpClient`） |
| **事件传递** | `InMemoryEventPublisher` 直接调 Handler | Orders POST 到 Inventory 的 `/events/order-created` 端点 |
| **数据库** | 共享 SQLite 文件（按模块分库） | 每个服务完全独立的数据库 |
| **入口** | 单一 Host 暴露所有 API | YARP API Gateway 路由到各服务 |
| **依赖** | 模块通过 Shared 项目引用耦合 | 服务仅共享 DTOs/Events 契约 |
| **启动** | `dotnet run --project Host` | 需依次启动 4 个服务或用 `docker-compose` |
| **领域代码** | 一份，模块内共享 | 每个服务各有一份副本（代码重复） |
| **故障隔离** | 一个模块崩溃 = 全部崩溃 | 服务独立，互不影响 |

## 目录结构

```
ModularMonolithVsMicroService/
│
├── Host/                          # 模块化单体 - 组合根
├── Orders/                        # 模块化单体 - 订单模块
├── Inventory/                     # 模块化单体 - 库存模块
├── Shipping/                      # 模块化单体 - 物流模块
├── Shared/                        # 模块化单体 - 共享内核
│
├── Microservice/
│   ├── Microservice.slnx
│   ├── docker-compose.yml
│   ├── Shared/                    # 微服务 - 共享契约（DTOs, Events）
│   ├── ApiGateway/                # 微服务 - YARP 反向代理 (:5000)
│   └── Services/
│       ├── Orders.Api/            # 微服务 - 订单服务 (:5001)
│       │   ├── Domain/            #   Order, OrderLine 实体
│       │   ├── Infrastructure/    #   EF Core + SQLite
│       │   ├── Controllers/       #   REST API + HTTP 事件发布
│       │   └── Program.cs         #   独立启动 + 种子数据
│       ├── Inventory.Api/         # 微服务 - 库存服务 (:5002)
│       │   ├── Domain/            #   Product 实体
│       │   ├── Infrastructure/    #   EF Core + SQLite
│       │   ├── Controllers/       #   REST API + 事件接收端点
│       │   └── Program.cs
│       └── Shipping.Api/          # 微服务 - 物流服务 (:5003)
│           ├── Domain/            #   Shipment 实体
│           ├── Controllers/       #   REST API
│           └── Program.cs
```

## 模块化单体

### 架构

每个模块遵循统一的内部分层：

```
Module/
  Domain/           实体 + 仓储接口
  Infrastructure/   EF Core DbContext + 仓储实现
  PublicApi/        模块对外 API（实现 Shared 中的 IXxxModuleApi 接口）
  XxxModuleServiceCollectionExtensions.cs   DI 注册入口
```

模块间通过 Shared 共享内核解耦：

- **接口调用**：通过 `IXxxModuleApi` 接口（定义在 Shared 中），不直接引用彼此的 Domain/Infrastructure
- **事件驱动**：`IEventPublisher`（`InMemoryEventPublisher`）+ `INotificationHandler<TEvent>`
- **事件流**：`OrderCreatedEvent` -> `OrderCreatedHandler`（Inventory 模块）-> 预留库存

### 启动

```bash
dotnet run --project Host
# http://localhost:5245
# Scalar API 文档: http://localhost:5245/scalar/v1
```

### API 端点

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/orders` | 获取所有订单 |
| GET | `/api/orders/{id}` | 获取单个订单 |
| POST | `/api/orders` | 创建订单（触发库存预留） |
| POST | `/api/orders/{id}/cancel` | 取消订单 |
| GET | `/api/inventory/products` | 获取所有产品库存 |
| GET | `/api/inventory/products/{id}` | 获取单个产品库存 |
| POST | `/api/inventory/products/{id}/reserve` | 预留库存 |

## 微服务

### 架构

每个服务是独立的 ASP.NET Core 应用，拥有自己的数据库和领域逻辑。服务间通过 HTTP 通信。

- **Orders.Api** (:5001)：创建订单后通过 `HttpClient` POST `OrderCreatedEvent` 到 Inventory 服务
- **Inventory.Api** (:5002)：暴露 `/api/inventory/events/order-created` 端点接收事件
- **Shipping.Api** (:5003)：独立的物流管理服务
- **ApiGateway** (:5000)：基于 YARP 的反向代理，统一路由入口

### 启动

方式一 - 手动依次启动：

```bash
cd Microservice
dotnet run --project Services/Inventory.Api   # :5002 先启动（被依赖）
dotnet run --project Services/Orders.Api      # :5001
dotnet run --project Services/Shipping.Api    # :5003
dotnet run --project ApiGateway               # :5000 网关
```

方式二 - Docker Compose：

```bash
cd Microservice
docker-compose up --build
```

### API 端点（通过 Gateway :5000 访问）

| 方法 | 路径 | 路由目标 |
|------|------|---------|
| GET/POST | `/api/orders/{**}` | Orders.Api (:5001) |
| GET/POST | `/api/inventory/{**}` | Inventory.Api (:5002) |
| GET/POST | `/api/shipping/{**}` | Shipping.Api (:5003) |

也可直接访问各服务的独立端口进行调试。

## 技术栈

- ASP.NET Core / .NET 10
- EF Core + SQLite
- YARP Reverse Proxy（微服务网关）
- Scalar（OpenAPI 文档 UI）
- Scrutor（模块化单体的程序集扫描）
- Docker Compose（微服务编排）
