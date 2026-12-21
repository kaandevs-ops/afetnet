# Mağaza Kontrol Sistemi

**Store operations, inventory management and AI-assisted decision support in a single C# console application.**

![C# 7.3](https://img.shields.io/badge/C%23-7.3-512BD4?logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?logo=dotnet)
![Windows](https://img.shields.io/badge/Platform-Windows-0078D4?logo=windows)
![Optional AI](https://img.shields.io/badge/AI-Ollama%20%7C%20API-0F766E)
![Project](https://img.shields.io/badge/University-Final%20Project-475569)

[Download for Windows](https://github.com/kaandevs-ops/magaza-kontrol-sistemi/releases/latest) · [Demo gallery](#demo-gallery) · [Features](#features) · [Getting started](#getting-started) · [Architecture](#architecture)

![Manager dashboard showing the store status, stock alerts and operational priorities](assets/screenshots/manager-dashboard.png)

## Overview

Mağaza Kontrol Sistemi brings cashier, warehouse and manager workflows into one Turkish-language console application. It models a store's daily operations, from barcode sales and inventory movements to cash reconciliation, procurement, customer reservations and management reports.

The application uses a single C# source file and XML storage. Its optional assistant combines store-specific rules, local language models and compatible cloud APIs to help users assess priorities, prepare plans and review operational decisions. The core application runs without an AI model or an internet connection.

Designed as a university final project for **Temel Programlama**, the system demonstrates structured programming, data management, validation, object-oriented programming and practical business logic through connected workflows.

## Demo gallery

The following captures reproduce actual console output from the demo application using sample store records. They were rendered from the managed executable running on a local .NET host. The MP4 walkthroughs present those captures in workflow order.

| Point of sale and customers | Inventory and management |
| --- | --- |
| [![Entry and roles](assets/screenshots/overview.png)](assets/screenshots/overview.png) | [![Warehouse capacity](assets/screenshots/warehouse.png)](assets/screenshots/warehouse.png) |
| Application entry and roles | Shelf capacity, warehouse stock and refill needs |
| [![Product catalog](assets/screenshots/product-catalog.png)](assets/screenshots/product-catalog.png) | [![Stock count](assets/screenshots/stock-count.png)](assets/screenshots/stock-count.png) |
| Product and stock lookup | Batch stock count with approval |
| [![Checkout](assets/screenshots/checkout.png)](assets/screenshots/checkout.png) | [![Daily report](assets/screenshots/daily-report.png)](assets/screenshots/daily-report.png) |
| Discount, split payment and receipt | Daily financial totals and next-day priorities |
| [![Reservations](assets/screenshots/reservation.png)](assets/screenshots/reservation.png) | [![Period report](assets/screenshots/period-report.png)](assets/screenshots/period-report.png) |
| Customer reservation lookup | Multi-day sales and product performance |
| [![Refunds](assets/screenshots/returns.png)](assets/screenshots/returns.png) | [![Campaign simulation](assets/screenshots/campaign.png)](assets/screenshots/campaign.png) |
| Refund preview and payment allocation | Discount impact simulation |
| [![Shopping advisor](assets/screenshots/shopping-advisor.png)](assets/screenshots/shopping-advisor.png) | [![Manager dashboard](assets/screenshots/manager-dashboard.png)](assets/screenshots/manager-dashboard.png) |
| Shopping suggestions within a budget | Store status and operational priorities |

### Assistant and decision support

| Operational planning | Research and procurement |
| --- | --- |
| [![Offline assistant](assets/screenshots/quick-assistant.png)](assets/screenshots/quick-assistant.png) | [![Procurement approval](assets/screenshots/procurement.png)](assets/screenshots/procurement.png) |
| Quick questions about live store state | Review and approve a proposed purchase order |
| [![Demand scenario](assets/screenshots/demand-scenario.png)](assets/screenshots/demand-scenario.png) | [![Supplier ranking](assets/screenshots/supplier-ranking.png)](assets/screenshots/supplier-ranking.png) |
| What-if demand and stock planning | Weighted supplier scoring using sample offers |
| [![Local AI](assets/screenshots/local-ai.png)](assets/screenshots/local-ai.png) | Local model run with Ollama and llama3.1:8b |

### Video walkthroughs

| Video | Contents |
| --- | --- |
| [Retail workflow (MP4)](assets/videos/retail-workflow.mp4) | Entry, products, customer advice, checkout, reservations and refunds |
| [Warehouse and management (MP4)](assets/videos/warehouse-and-management.mp4) | Dashboard, stock, counts, sales reports and campaign simulation |
| [Assistant workflow (MP4)](assets/videos/assistant-workflow.mp4) | Offline queries, demand scenarios, purchase orders, supplier scoring and local AI |

## Features

| Area | Capabilities |
| --- | --- |
| Cashier | Barcode lookup, multi-item sales, discounts, cash/card split payments, change calculation, receipts and returns |
| Customer service | Product search, budget-based shopping suggestions, reservations and collection |
| Warehouse | Warehouse-to-shelf transfers, shelf capacity, inventory counts, quarantine stock and delivery receiving |
| Management | Role-based access, cash movements, cash reconciliation, daily and period reports, campaign planning |
| Procurement | Critical-stock forecasts, order quantities, partial deliveries, overdue orders and replacement planning |
| Assistant | Store queries, shift plans, local/API model selection, demand scenarios, research and approval-based operations |
| Data | XML persistence, separate demo records, backups and input validation |

## AI-assisted operations

The assistant supports several operating modes.

- **Offline rules** — stock alerts, reports, quick queries and operational plans based on current store data.
- **Local model** — selectable Ollama models, including smaller models suitable for classroom demonstrations.
- **API model** — OpenAI or a compatible Chat Completions endpoint with a user-supplied API key.
- **Market research** — optional Brave Search integration for supplier research and source-linked price comparisons.
- **Operations planning** — evaluate stock needs, delivery delays and alternatives, then review proposed changes before approval.

Supplier recommendations use a transparent scoring model:

| Criterion | Maximum score |
| --- | ---: |
| Comparable unit price | 40 |
| Delivery speed | 30 |
| Recorded delivery history | 30 |
| **Total** | **100** |

Supplier prices are compared within the same VAT group. Missing delivery history receives a neutral score. Proposed purchases and replacements require manager approval before they are recorded.

## Getting started

### Run the Windows release

1. Download the ZIP from [Releases](https://github.com/kaandevs-ops/magaza-kontrol-sistemi/releases/latest).
2. Extract the entire archive.
3. Open `Baslat-Windows.cmd`.
4. Select **1** to run without AI, or **2** to prepare local AI.

The Windows executable requires .NET Framework 4.8. The offline option needs no model download. The optional launcher can prepare Ollama and a small local model on supported Windows systems when needed. First-time AI setup requires an internet connection and several gigabytes of free disk space.

**Türkçe hızlı başlangıç:** ZIP dosyasını çıkart, `Baslat-Windows.cmd` dosyasını aç ve yapay zekasız kullanım için 1'i seç. Uygulamada **Demo → Analiz ve asistan** yoluyla örnek kayıtları inceleyebilir, kasiyer, depo görevlisi veya yönetici olarak giriş yapabilirsin.

### Build in Visual Studio

- Open `MagazaKontrol.sln` in Visual Studio on Windows.
- Ensure the .NET Framework 4.8 development/targeting pack is installed.
- Build the solution and press **F5**.
- All application logic is in [Program.cs](Program.cs).

### Optional AI configuration

Open the assistant's model settings to choose an installed Ollama model or configure a compatible API endpoint. A Brave Search API key enables online market research. API keys can also be supplied through environment variables.

| Variable | Purpose |
| --- | --- |
| `OPENAI_API_KEY` | OpenAI credentials |
| `MAGAZA_API_KEY` | Compatible API credentials |
| `BRAVE_SEARCH_API_KEY` | Supplier and market research |
| `MAGAZA_VERI_KLASORU` | Optional data directory override |

Normal records are stored under `%LOCALAPPDATA%\MagazaKontrol` by default. Demo data is separate.

## Architecture

```mermaid
flowchart TD
    UI[Turkish console menus] --> R[Role-based workflows]
    R --> M[Store business logic]
    R --> A[Operations assistant]
    A --> M
    A --> E[Optional Ollama or API model]
    A --> S[Optional market research]
    M --> X[(XML storage and backups)]
    M --> P[Reports and operational plans]
```

The Windows solution targets **C# 7.3 / .NET Framework 4.8**. Application logic is maintained in one source file with classes for store entities, business rules, persistence, menus and assistant integration.

## Validation and scope

The demo captures cover functional console workflows using sample data. A local Ollama model was exercised for shift planning. Supplier scoring uses a controlled sample-offer fixture so its calculations can be reproduced independently of search results.

This project is an educational store management application. Live supplier research depends on external credentials and available search results. The documentation captures were produced on a local .NET host; the Windows launcher and installation have yet to be verified on a physical Windows computer.

## Development history

The repository includes preserved project source snapshots from December 14, December 15 and December 21, 2026. They were imported during GitHub publication on December 21. Git commit timestamps reflect the actual import and documentation work.

## License

Copyright © 2026 kaandevs-ops. All rights reserved. See the [LICENSE](LICENSE)
for the educational project notice. Third-party software and models retain
their original license terms.
