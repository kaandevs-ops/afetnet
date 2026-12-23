# AFETNET | Disaster Coordination & Logistics

![AFETNET brand banner showing the three connected regional centers](assets/brand/afetnet-banner.png)

**A single-file C# console application for coordinating simulated disaster response across three regional logistics centers.**

![C# 7.3](https://img.shields.io/badge/C%23-7.3-BE1830?style=flat-square&logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-414650?style=flat-square&logo=dotnet&logoColor=white)
![Windows](https://img.shields.io/badge/Platform-Windows-414650?style=flat-square&logo=windows&logoColor=white)
![Optional AI](https://img.shields.io/badge/AI-Ollama%20%7C%20API-BE1830?style=flat-square)
![Data](https://img.shields.io/badge/Storage-XML-414650?style=flat-square)
![Project](https://img.shields.io/badge/University-Final%20Project-414650?style=flat-square)

[Download for Windows](https://github.com/kaandevs-ops/afetnet/releases/latest) · [Demo gallery](#demo-gallery) · [Features](#features) · [Architecture](#architecture) · [Course coverage](#course-coverage)

![AFETNET dashboard showing three centers, supply stocks, budgets and an incident](assets/screenshots/coordination-dashboard.png)

## Overview

AFETNET models coordinated emergency logistics across Ankara, İstanbul and İzmir. Each center has its own inventory, vehicles, operational funds and personnel. A shared coordination layer registers incidents, calculates outstanding supply needs, plans dispatches and tracks partial or delayed deliveries.

This university final project builds on the existing store operations codebase, including its validated inventory changes, role authentication, XML persistence, procurement workflows, reporting utilities and optional model connections. These components now support the disaster logistics context.

The response workflows use educational sample data and simplified quantities, fuel costs and travel distances. AFETNET is intended for classroom demonstration and software portfolio presentation.

### Visual identity

AFETNET uses an original three-node mark representing the coordinated regional centers. The red, white and charcoal theme appears in the console, Windows executable icon and repository media. Red highlights menu actions and critical conditions, amber identifies warnings, and green marks successful operations. The startup menu can switch to a plain console theme. The identity is independent of real emergency-service organizations.

[Logo (SVG)](assets/brand/afetnet-mark.svg) · [Logo (PNG)](assets/brand/afetnet-mark.png)

## Demo gallery

The screenshots reproduce real Turkish console output obtained by executing the compiled application on a local .NET host. Video walkthroughs arrange those captures in workflow order.

| Coordination | Logistics |
| --- | --- |
| [![Entry and roles](assets/screenshots/overview.png)](assets/screenshots/overview.png) | [![Warehouse inventory](assets/screenshots/warehouse.png)](assets/screenshots/warehouse.png) |
| Demo and normal mode | Center-specific material records and barcodes |
| [![Incident needs](assets/screenshots/incident-needs.png)](assets/screenshots/incident-needs.png) | [![Warehouse capacity](assets/screenshots/warehouse-capacity.png)](assets/screenshots/warehouse-capacity.png) |
| Incident severity and remaining requirements | Shelf capacity and stock preparation |
| [![Allocation plan](assets/screenshots/allocation-plan.png)](assets/screenshots/allocation-plan.png) | [![Center transfer](assets/screenshots/center-transfer.png)](assets/screenshots/center-transfer.png) |
| Approval-based allocation from three centers | Direct center-to-center shipment |
| [![Dispatch tracking](assets/screenshots/dispatch-tracking.png)](assets/screenshots/dispatch-tracking.png) | [![Partial delivery](assets/screenshots/partial-delivery.png)](assets/screenshots/partial-delivery.png) |
| Six planned shipments | Partial receipt with outstanding quantities |
| [![Multi-incident](assets/screenshots/multi-incident.png)](assets/screenshots/multi-incident.png) | [![Delayed delivery](assets/screenshots/delayed-delivery.png)](assets/screenshots/delayed-delivery.png) |
| Simultaneous incident simulation | Overdue shipments |
| [![Finance](assets/screenshots/finance.png)](assets/screenshots/finance.png) | [![Quarantine](assets/screenshots/quarantine.png)](assets/screenshots/quarantine.png) |
| Funding and transport costs | Damaged or expired stock quarantine |
| [![Team assignment](assets/screenshots/team-assignment.png)](assets/screenshots/team-assignment.png) | [![Report](assets/screenshots/report.png)](assets/screenshots/report.png) |
| Available team and incident assignment | Consolidated TXT report and XML backup |

### Assistant and procurement

| Planning | Research and model |
| --- | --- |
| [![Demand scenario](assets/screenshots/demand-scenario.png)](assets/screenshots/demand-scenario.png) | [![Supplier ranking](assets/screenshots/supplier-ranking.png)](assets/screenshots/supplier-ranking.png) |
| Demand growth, ready stock, overdue deliveries and procurement gap | Weighted supplier scoring using sample offers |
| [![Local AI](assets/screenshots/local-ai.png)](assets/screenshots/local-ai.png) | Local Ollama run with rule-based allocation and model commentary |

### Video walkthroughs

| Video | Contents |
| --- | --- |
| [Coordination workflow (MP4)](assets/videos/coordination-workflow.mp4) | Entry, center dashboard, incident, allocation, dispatch and multi-incident scenario |
| [Logistics workflow (MP4)](assets/videos/logistics-workflow.mp4) | Center stocks, capacity, transfer, quarantine, overdue deliveries, finance and report |
| [Assistant workflow (MP4)](assets/videos/assistant-workflow.mp4) | Rule-based allocation, demand scenario, team assignment, supplier score and local model |

## Features

| Module | Capabilities |
| --- | --- |
| Coordination | ANK, IST and IZM centers with separate stock records and a shared dashboard |
| Incident management | Incident type, region, severity, population, incident priority and item requirements |
| Inventory | Material catalogue, barcode lookup, warehouse receipt, shelf movements, stock counts, quarantine and value reports |
| Logistics | Vehicle load capacity, sample distances, estimated fuel cost, inter-center transfer, incident dispatch, partial receipt, overdue tracking and cancellation |
| Funding | Donations, manual expenses, transport costs, procurement commitments and available center budget |
| Personnel | Field, warehouse and coordinator accounts, team expertise, availability, assignment and completion |
| Procurement | Purchase orders, partial supplier delivery, supplier search, delayed-order alternatives and weighted scoring |
| AI assistant | Offline operational summaries, allocation and team suggestions, demand scenarios and optional local/API model commentary |
| Persistence | Shared XML file, separate demo and normal datasets, temporary-file replacement, backups and TXT reports |

## Multi-center logic

The sample scenario starts with an İzmir earthquake requiring 400 tents and 600 units of water. The deterministic plan checks outstanding requirements, ready stock, available vehicles, sample travel distances and available budgets. The demo can propose six shipments from the three centers. The coordinator previews and explicitly approves the plan before stock or budget records change.

A direct center-to-center shipment deducts stock at dispatch and adds it to the recipient inventory when received. A disaster shipment records delivered quantities against the corresponding incident requirement. Partial receipts leave the vehicle and remaining shipment active. Cancelling the remainder returns the unreceived quantities to the source stock; the recorded departure cost remains.

## Data and architecture

```mermaid
flowchart TD
    UI[Turkish console and role selection] --> C[AFETNET coordination service]
    C --> A[Incident, demand and shipment plans]
    C --> F[Budget and staffing]
    C --> W[Existing warehouse and procurement logic]
    W --> D[Selected center data adapter]
    A --> X[(Shared XML file)]
    F --> X
    D --> X
    C --> AI[Optional local or API model]
    W --> S[Optional Brave supplier search]
```

Each regional center has a separate nested inventory record in the common XML file. This supports consistent cross-center updates inside a single application instance. A file lock prevents simultaneous editing by another process. Physical network synchronization, live maps and a remote relational database are outside this classroom implementation.

Data is stored under `%LOCALAPPDATA%\AfetNet` by default. The `AFETNET_VERI_KLASORU` environment variable can override the location. Demo and normal records are kept in separate files.

## AI-assisted operations

- **Rule-based planning** works without model or internet access. It recommends shipments from current needs and stock availability.
- **Local Ollama** supports installed model selection.
- **Compatible API** supports OpenAI or other Chat Completions endpoints using a user-provided key.
- **Supplier research** uses optional Brave Search, compares visible offers within the same VAT group and scores suppliers using 40 points for price, 30 for delivery speed and 30 for delivery history.
- **Decision approval** separates suggestions from changes to stock, budgets and shipments. Model comments are advisory and can be inaccurate.

API keys are session configuration or environment variables (`OPENAI_API_KEY`, `MAGAZA_API_KEY`, `BRAVE_SEARCH_API_KEY`). Network plans, summaries and operational reports remain usable offline.

## Getting started

### Run the Windows release

1. Download the ZIP from [Releases](https://github.com/kaandevs-ops/afetnet/releases/latest).
2. Extract the entire archive.
3. Open `Baslat-Windows.cmd`.
4. Choose **1** to run without AI or **2** for optional local Ollama setup.
5. Choose **Demo → Koordinasyon yöneticisi**, then **1** for the network dashboard or **9** to preview a shipment plan.

The executable targets .NET Framework 4.8 on Windows. Optional first-time Ollama setup needs internet access and free disk space. Select **3** from the AFETNET startup menu to toggle the corporate and plain themes. The environment variable `AFETNET_TEMA=sade` starts in plain mode.

### Build in Visual Studio

Open `AfetNet.sln` on Windows with the .NET Framework 4.8 targeting pack, build, and press F5. All C# logic is in [Program.cs](Program.cs).

## Course coverage

| Course topic | Concrete implementation |
| --- | --- |
| Data types, constants, operators, conversions | Shipment quantities, decimal budgets, fuel estimates and menu parsing |
| Conditionals, switch, loops | Role-based navigation, planning, allocation and numeric input |
| Methods, return values and overloading | Center stock operations, inventory adjustments and report constructors |
| Classes, objects, fields and constructors | Incident, center, vehicle, supply, team and shipment records |
| Encapsulation and access modifiers | Stock and incident severity validation, protected base fields |
| Static, readonly and const | Sample route matrix, fixed fuel price, report sequence and separator |
| Inheritance and polymorphism | Abstract `StokHareketi`, concrete incoming and outgoing stock movements, virtual summary and overrides |
| Abstraction and interfaces | `IVeriDeposu`, `IEkranaYaz`, `IDosyayaAktar` |
| Method hiding and constructor chaining | `AfetAgRaporu`, base report constructor and overloaded report constructors |
| Arrays, generic collections, foreach | Route matrix, lists of centers and incidents, dictionary allocation balances, `RaporTablosu<T>` |
| Exception handling and file I/O | Custom business exception, conversion errors, XML storage, TXT reports, backups and atomic file replacement |

## Validation and scope

The .NET Framework 4.8 Windows executable was built using reference assemblies. Its managed code was exercised on a local .NET host with isolated sample files. Checks covered multi-center allocation and direct transfers, partial receipt, cancellation, stock conservation, role restrictions, budget validation, quarantine, normal-mode login, simulations, report export and persistence. A real local Ollama response was also captured; supplier scoring was exercised with controlled sample offers.

Native execution of the Windows launcher on a physical Windows computer remains pending. The simulation is educational and does not make validated real-world disaster-response decisions.

## Development history

AFETNET evolves the previously published Mağaza Kontrol Sistemi. Earlier preserved source snapshots remain in the Git history, and the current application reuses its inventory, procurement, persistence and assistant components for the new coordination domain.

## License

Copyright © 2026 kaandevs-ops. All rights reserved. See [LICENSE](LICENSE).
Third-party software and models retain their own license terms.
