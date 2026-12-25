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

The application uses a single C# source file with role-based access, XML persistence, inventory validation, procurement and optional model connections.

The response workflows use educational sample data and simplified quantities, fuel costs and travel distances. AFETNET is intended for classroom demonstration and software portfolio presentation.

### Visual identity

The original three-node logo represents the regional centers. Red highlights important actions and critical conditions, amber indicates warnings, and green indicates completed operations. The **Görünüm** menu offers color and plain display modes.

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
| Demand growth, ready stock, overdue deliveries and procurement gap | Weighted supplier scoring using offline demo offers |
| [![Local AI](assets/screenshots/local-ai.png)](assets/screenshots/local-ai.png) | [![Purchase preview](assets/screenshots/procurement-preview.png)](assets/screenshots/procurement-preview.png) |
| Local model answering a current incident question | Confirmed purchase price, quantity and shipment date |

### Video walkthroughs

| Video | Contents |
| --- | --- |
| [Coordination workflow (MP4)](assets/videos/coordination-workflow.mp4) | Entry, center dashboard, incident, allocation, dispatch and multi-incident scenario |
| [Logistics workflow (MP4)](assets/videos/logistics-workflow.mp4) | Center stocks, capacity, transfer, quarantine, overdue deliveries, finance and report |
| [Assistant workflow (MP4)](assets/videos/assistant-workflow.mp4) | Rule-based allocation, demand scenario, team assignment, supplier score, purchase approval and local model |

## Features

| Module | Capabilities |
| --- | --- |
| Coordination | ANK, IST and IZM centers with separate stock records and a shared dashboard |
| Incident management | Incident type, region, severity, population, incident priority and item requirements |
| Inventory | Material catalogue, safe removal/archive, barcode lookup, warehouse receipt, shelf movements, stock counts, quarantine and value reports |
| Logistics | Vehicle load capacity, sample distances, estimated fuel cost, inter-center transfer, incident dispatch, partial receipt, overdue tracking and cancellation |
| Funding | Donations, manual expenses, transport costs, procurement commitments and available center budget |
| Personnel | Field, warehouse and coordinator accounts, team expertise, availability, assignment and completion |
| Procurement | Priced purchase orders, partial supplier delivery, online or demo offers, delayed-order alternatives and weighted scoring |
| AI assistant | Offline operational summaries, allocation and team suggestions, demand scenarios and optional local/API model commentary |
| Persistence | Shared XML file, separate demo and normal datasets, temporary-file replacement, backups and TXT reports |

### Update a field requirement

In the coordinator menu, choose **7**, then **3**. Enter the requirement number shown in menu **3**, the revised total quantity and a reason. Confirm with **ONAY**. The total must cover all units already delivered or in transit. Menu **12** includes the previous and revised quantities, time, coordinator and reason in the report.

For example, if 30 of 400 tents have arrived and 370 are on the road, delivery progress is 7.5%. Raising the total to 450 opens a gap of 50 tents. Overdue loads remain in transit until received or cancelled.

### Volunteer and field operations

| Menu | Demo steps |
| --- | --- |
| **11 → 5 / 6** | Register a volunteer with a center and specialty, then set availability. Use **11 → 2 / 3** for assignment and completion. Volunteers on leave are excluded from suggestions and assignments. Finish active duties before placing someone on leave. |
| **17** | Warehouse staff and coordinators can record the earliest expiry date for a material at a center in **dd.MM.yyyy** format. The list flags the last seven days, the expiry day and expired stock. |
| **18** | Choose an incident to see fulfilled requirements, outstanding deliveries, volunteers, open tasks and transport costs. A coordinator can replace the latest field note (up to 100 characters). **12 → 1** exports the assessment in the TXT report. |

The classroom model tracks one optional date per center and material, without lot tracking. Undated stock remains eligible. Mixed stock keeps the earliest known date until depleted. The recorded day is inclusive. Dispatch checks expected arrival, and receipt checks the actual date. Cancel an expired shipment to move the remaining load to source quarantine. Use **16** for expired stock already in storage.

To try this in demo mode, set a date for **IZM / CAD** using the date shown in menu **17**, confirm the dispatch plan in **9**, then advance the demo clock 24 hours in **14 → 1**. Menu **17** shows the expired shipment. Use **15** to cancel its remainder.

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
- **Supplier research** offers optional Brave Search and explicitly labeled offline demo offers, compares visible offers within the same VAT group and scores suppliers using 40 points for price, 30 for delivery speed and 30 for delivery history.
- **Decision approval** separates suggestions from changes to stock, budgets and shipments. Model comments are advisory and can be inaccurate.

API keys are session configuration or environment variables (`OPENAI_API_KEY`, `AFETNET_API_KEY`, `BRAVE_SEARCH_API_KEY`). Network plans, summaries and operational reports remain usable offline.

## Getting started

### Run the Windows release

1. Download the ZIP from [Releases](https://github.com/kaandevs-ops/afetnet/releases/latest).
2. Extract the entire archive.
3. Open `Baslat-Windows.cmd`.
4. Choose **1** to run without AI or **2** for optional local Ollama setup.
5. Choose **Demo → Koordinasyon yöneticisi**, then **1** for the network dashboard or **9** to preview a shipment plan.

The executable targets .NET Framework 4.8 on Windows. Optional first-time Ollama setup needs internet access and free disk space. Select **3 – Görünüm** from the startup menu to choose a color or plain display. The environment variable `AFETNET_TEMA=sade` starts in plain mode.

### Build in Visual Studio

Open `AfetNet.sln` on Windows with the .NET Framework 4.8 targeting pack, build, and press F5. All C# logic is in [Program.cs](Program.cs).

## Course coverage

| Course topic | Concrete implementation |
| --- | --- |
| Data types, constants, operators, conversions | Shipment quantities, decimal budgets, fuel estimates and menu parsing |
| Conditionals, switch, loops | Role-based navigation, planning, allocation and numeric input |
| Methods, return values and overloading | Center stock operations, priced and unpriced purchase-order overloads, inventory adjustments and report constructors |
| Classes, objects, fields and constructors | Incident, center, vehicle, supply, team and shipment records |
| Encapsulation and access modifiers | Stock and incident severity validation, protected base fields |
| Static, readonly and const | Sample route matrix, fixed fuel price, report sequence and separator |
| Inheritance and polymorphism | Abstract `StokHareketi`, concrete incoming and outgoing stock movements, virtual summary and overrides |
| Abstraction and interfaces | `IVeriDeposu`, `IEkranaYaz`, `IDosyayaAktar` |
| Method hiding and constructor chaining | `AfetAgRaporu`, base report constructor and overloaded report constructors |
| Arrays, generic collections, foreach | Route matrix, lists of centers and incidents, safe catalogue addition/removal, dictionary allocation balances, `RaporTablosu<T>` |
| Exception handling and file I/O | Custom business exception, conversion errors, XML storage, TXT reports, backups and atomic file replacement |

## Validation and scope

The .NET Framework 4.8 Windows executable was built using reference assemblies. Its managed code was exercised on a local .NET host with isolated sample files. The final check included **105** explicit assertions across console workflows (65), service and procurement rules (35), and compatible HTTP API behavior (5), plus the previous regression and text-audit suites. A real local Ollama response was exercised. Supplier scoring and the research callback were tested with controlled offers, and the Windows launcher’s Ollama asset names and SHA-256 hashes were matched against its official release. A live Brave Search request and a paid cloud provider were not exercised.

Native execution of the Windows launcher on a physical Windows computer remains pending. The simulation uses sample operational data and is intended for educational assessment.

## Development history

AFETNET evolved from the earlier inventory-management project. The Git history preserves that development and the transition to multi-center disaster logistics.

## License

Copyright © 2026 kaandevs-ops. Licensed under the [Apache License 2.0](LICENSE).
Third-party software and models retain their own license terms.
