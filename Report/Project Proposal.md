# Project Proposal

## Research Title
**Design and Development of a Modern Point of Sale Web Application with Forecast-Ready Architecture for Retail Demand Prediction**



## Abstract
This proposal presents the design and development of a modern web-based Point of Sale system intended for small and medium retail operations while also serving as a final year research project with a clear pathway toward artificial intelligence driven demand forecasting. Many small retail businesses continue to rely on fragmented billing methods, manual stock tracking, and disconnected reporting practices that reduce operational visibility and increase the likelihood of stock shortages, delayed replenishment, and inaccurate decision making. The proposed system addresses these limitations by providing an integrated platform that supports billing, product and category management, customer and supplier management, inventory control, purchase handling, sales history, reporting, and role-based access management through a responsive web interface. The solution is implemented using ASP.NET Core MVC, Razor views, Bootstrap 5, JavaScript, and MongoDB Atlas, with a clean layered architecture that separates presentation, business, data access, and domain concerns. An additional research contribution of this project is the intentional preparation of the system for future integration with the Kaggle dataset titled "Store Item Demand Forecasting Challenge," enabling later work on sales prediction, stock forecasting, reorder recommendation, and slow-moving item analysis. In this way, the project combines immediate retail utility with long-term academic and practical value.

## Introduction and Background
Retail businesses require fast and accurate transaction processing, continuous stock visibility, and reliable reporting in order to sustain service quality and profitability. In many local shop environments, billing operations are still handled through basic tools that focus only on sales entry and ignore deeper operational needs such as permission control, inventory movements, purchase receiving, customer tracking, and forward-looking decision support. This creates gaps between day-to-day transactions and managerial planning. A modern Point of Sale platform should not only record sales but also become a unified operational layer that brings together billing, stock control, administrative oversight, and analytical readiness.

The proposed research project introduces a modern POS application that can be used in daily retail operations while also establishing a research foundation for predictive inventory intelligence. The current implementation already provides the necessary transaction and inventory structures that will later support machine learning based forecasting. This is especially valuable in a research context because forecasting models are only effective when transactional, product, inventory, and customer data are recorded in a structured and extensible manner. Therefore, the proposed system is not treated as a standalone billing application, but as a full retail information platform prepared for future analytical expansion.

## Problem Statement
Existing small-scale billing solutions often fail to offer integrated support for operational control and future intelligent analysis. In many cases, product records, stock adjustments, purchase entries, customer details, and sales reporting are handled separately or manually, which causes duplication, human error, and poor visibility into current stock status. Managers are often unable to identify low stock items on time, evaluate sales performance across products and staff, or prepare for future demand fluctuations. Furthermore, many academic demo systems focus only on CRUD pages without addressing the usability, security, and architectural quality needed for a realistic final year research submission.

The research problem addressed in this project is therefore the absence of a modern, layered, secure, and forecast-ready POS platform that can simultaneously support daily retail transactions and serve as a foundation for future AI-based sales prediction and stock forecasting. The project seeks to close this gap by building a production-style web application that is usable today and analytically extensible tomorrow.

## Research Aim
The primary aim of this project is to design and develop a modern retail Point of Sale web application that supports daily business operations through secure and role-aware modules while maintaining a clean technical architecture that is ready for future integration with demand forecasting and stock prediction models.

## Research Objectives
The first objective of the study is to develop a responsive web-based POS platform that supports billing, stock reduction, purchase receiving, reporting, and user role control in a single system. The second objective is to implement a clean layered architecture that improves maintainability, testing potential, and extensibility. The third objective is to integrate MongoDB Atlas as a cloud-hosted database platform capable of storing operational collections such as users, products, sales, purchases, inventory movements, and forecasts. The fourth objective is to provide administrator-controlled form access management so that the system sidebar and screen access dynamically reflect assigned permissions. The fifth objective is to design the data and service structure in a way that supports future machine learning integration using the "Store Item Demand Forecasting Challenge" dataset for next-day sales prediction, next-week demand estimation, and reorder recommendation.

## Significance of the Study
This project is significant from both practical and academic perspectives. From the practical perspective, it provides a realistic retail application that can improve billing speed, reduce stock errors, and strengthen visibility over sales and inventory activities. From the academic perspective, it demonstrates how a properly engineered information system can be developed in layers so that later predictive analytics can be added without rewriting the core application. It also offers a clear example of how transaction-oriented web systems can be designed to support future intelligent modules through careful data modeling, modular service design, and extensible interface boundaries.

## Proposed Solution Overview
The proposed solution is a modern POS web application that uses ASP.NET Core MVC and Razor views for the user interface, Bootstrap 5 and JavaScript for responsive interaction, and MongoDB Atlas for cloud data persistence. The system provides a secure login process, cookie-based authentication, role-based authorization, module-level form permissions, a fixed sidebar layout, and a compact cashier-focused billing experience as the default post-login landing page. The application records sales and purchases, automatically adjusts stock, maintains movement history, supports management reports, and includes a forecasting placeholder module that will later connect to external machine learning services.

The solution has been intentionally organized around four internal architectural layers consisting of the web layer, application service layer, repository and infrastructure layer, and domain model layer. This separation ensures that user interface components are not tightly coupled to database logic and that future forecasting services can be introduced through service interfaces instead of structural redesign.

## Technology Stack
| Layer / Concern | Selected Technology | Rationale |
| --- | --- | --- |
| Frontend | ASP.NET Core MVC with Razor Views, Bootstrap 5, JavaScript | Supports server-rendered pages, responsive layout, reusable partial views, and fast development for business applications |
| Backend | ASP.NET Core 8 | Provides modern web application features, dependency injection, middleware, validation, and secure authentication patterns |
| Database | MongoDB Atlas with MongoDB .NET Driver | Supports flexible document storage, cloud accessibility, and scalable collections for transactional and forecast-related data |
| Authentication | Custom cookie authentication with secure password hashing | Offers full control over business roles and form access while integrating cleanly with MongoDB |
| Reporting | ClosedXML and QuestPDF | Enables Excel export, PDF generation, and supervisor/demo-ready output |
| Visualization | Chart.js | Provides clear dashboard visualization for sales and stock summaries |
| Future AI Extension | Forecast provider interface with external Python or ML API support | Allows future demand forecasting without redesigning the current system |

## Functional Scope of the Proposed System
| Module | Purpose |
| --- | --- |
| POS Billing | Supports product search, barcode-based quick add, cart handling, payment processing, invoice generation, and stock deduction |
| Dashboard | Presents daily sales, invoice totals, stock alerts, customer counts, charts, and recent transactions |
| Products and Categories | Maintains sellable item records, category grouping, prices, barcode values, and reorder levels |
| Inventory | Provides stock visibility, adjustment handling, low stock monitoring, out-of-stock review, and movement history |
| Customers and Suppliers | Maintains retail customer profiles and supplier records required for transactions and purchasing |
| Purchases / GRN | Records goods received from suppliers and increases stock automatically |
| Sales History | Stores completed invoices for search, review, and reprint operations |
| Reports | Produces daily and range-based sales summaries, inventory insights, purchase summaries, and cashier performance outputs |
| Users and Role Permissions | Allows administrators to manage users, roles, and screen-level form access permissions |
| Forecasting Placeholder | Presents mock forecast cards and reorder suggestions while reserving the extension path for ML integration |

## Proposed Methodology
The project will follow an applied software engineering methodology supported by research-oriented system analysis. The work begins with requirement identification based on retail operations such as billing, stock control, purchase receiving, reporting, and administrative access management. The next stage focuses on architectural design, where the application is structured into separate layers and data collections are defined for the core retail entities. The implementation phase follows, during which controllers, services, repositories, models, view models, and Razor views are developed in a modular way. Once the transactional system is stable, a forecasting placeholder module is added to establish the service contracts and data storage conventions required for later predictive work.

Evaluation of the system will be based on correctness of business rules, usability of the cashier workflow, visibility of stock movement outcomes, reliability of access control, and readiness for future forecasting integration. The current platform already demonstrates the operational foundation, while the later research extension may focus on training forecasting models on Kaggle demand data and publishing forecast outputs back into the system through dedicated forecast collections and service interfaces.

## System Architecture
The overall system architecture is shown in Figure 1. It illustrates how administrators, cashiers, and managers interact with the browser-based user interface, which communicates with the ASP.NET Core MVC web layer. The web layer delegates business behavior to application services, which in turn coordinate with repository components backed by the MongoDB .NET driver and MongoDB Atlas collections. The same service layer also supports reporting output generation and provides an explicit extension point for a future Python or machine learning forecasting service.

![Figure 1: Overall system architecture](images/system-architecture.png)

The internal clean layered architecture is shown in Figure 2. This design keeps controllers and views in the presentation layer, business rules in the application layer, persistence concerns in the infrastructure layer, and core entities in the domain layer. Such separation is important for maintainability, testability, and future integration work because forecasting can later be attached through interfaces in the application layer without disturbing the domain or presentation structure.

![Figure 2: Clean layered architecture](images/layered-architecture.png)

The operational workflow of billing and inventory control is shown in Figure 3. The flow begins with cashier authentication and the default POS screen, continues through product search or barcode scanning, validates stock before checkout, stores the completed sale, updates stock levels, records inventory movements, and finally exposes the resulting data for reports and future forecasting. This workflow illustrates how the project connects operational transactions with managerial visibility and future intelligence.

![Figure 3: POS billing and inventory flow](images/pos-flow.png)

The proposal diagrams included in this document were regenerated as clean draw.io-based visual assets so that the report package contains static submission-ready figures rather than screenshots of interactive editor interfaces. This is important for academic presentation quality because the figures must remain readable and professional when reviewed by a supervisor, panel, or examiner.

## Data Design and Persistence Strategy
The system uses MongoDB Atlas collections to store users, roles, forms, permissions, products, categories, customers, suppliers, sales, purchases, inventory movements, forecasts, and application settings. This document-oriented strategy is appropriate for the project because sales and purchases naturally contain nested line-item data, while administrative collections such as users and permissions remain simple and flexible. Indexes are maintained on key operational fields such as username, product code, barcode, invoice number, customer code, and supplier code in order to improve lookup speed and data integrity. The design also includes audit-related fields such as creation and update timestamps, created-by information, and activation flags so that soft deletion and traceability are consistently supported.

## Security and Access Control
Security is handled through cookie-based authentication with hashed passwords, role-aware claims, and custom form-level access control. This design allows the administrator to control which modules are visible and accessible for each user role. In practical terms, this means that a cashier can be restricted to POS Billing, Customers, and Sales History, while a manager can be assigned Dashboard, Inventory, Reports, and Forecasting. This capability is especially important for retail environments because it enforces operational boundaries and reduces the risk of unauthorized access to sensitive administrative screens.

## Forecasting Readiness and Research Extension
One of the most important academic contributions of this project is its readiness for future AI-based forecasting. The current system already contains a forecasting placeholder module and forecast-related models, which create a practical bridge between operational retail data and future predictive analysis. When the next research phase begins, the Kaggle "Store Item Demand Forecasting Challenge" dataset can be used to train prediction models capable of estimating next-day and next-week product demand. The trained model may be exposed through a Python API or another ML service, while the ASP.NET Core application continues to act as the business platform that displays forecast summaries, reorder suggestions, and slow-moving item analysis. Because the current architecture already separates service interfaces from the user interface, this future integration can be implemented with minimal structural change.

## Feasibility
The project is technically feasible because the selected technologies are mature, well-documented, and already aligned with the current implementation. ASP.NET Core provides a strong web foundation, MongoDB Atlas simplifies cloud-backed persistence, and the modular service structure reduces implementation risk. The project is also operationally feasible because the core retail modules reflect real shop workflows and can be evaluated through realistic scenarios such as invoice generation, low stock monitoring, purchase receiving, and report export. From a research feasibility perspective, the forecasting objective is realistic because the necessary retail data structures have already been prepared and the system includes a placeholder path for future ML outputs.

## Expected Outcomes
The expected outcome of this research is a fully functional modern POS platform that demonstrates both operational value and academic extensibility. The final system is expected to support secure login, cashier-friendly sales processing, automatic stock updates, purchase handling, reporting, and role-based form access management through a compact and responsive interface. In addition, the system is expected to serve as a reliable platform for future demand forecasting experiments, where predictive outputs can be integrated into a live retail dashboard rather than remaining as isolated notebook results.

## Implementation Schedule
| Phase | Activity | Expected Duration |
| --- | --- | --- |
| Phase 1 | Requirement analysis, literature framing, and workflow identification | 2 weeks |
| Phase 2 | System design, layered architecture definition, database modeling, and UI planning | 2 weeks |
| Phase 3 | Core implementation of authentication, POS billing, product, customer, supplier, and inventory modules | 4 weeks |
| Phase 4 | Purchase, sales history, reporting, dashboard analytics, and form access management | 3 weeks |
| Phase 5 | Forecasting placeholder, testing, usability refinement, and supervisor review preparation | 2 weeks |
| Phase 6 | Final documentation, presentation preparation, and research submission | 1 week |

## Deliverables
| Deliverable | Description |
| --- | --- |
| Working Web Application | Modern POS platform with secure authentication, billing, stock, purchase, reporting, and administration modules |
| System Architecture Documentation | Proposal document with embedded architecture and workflow diagrams |
| Database Design | MongoDB collection strategy with indexed operational entities |
| Research Extension Foundation | Forecasting placeholder module, forecast models, and future ML integration path |
| Export and Reporting Outputs | PDF and Excel capable reporting layer suitable for business review and academic demonstration |

## Conclusion
This project proposes a modern retail Point of Sale platform that is both practically useful and academically meaningful. It addresses current retail management problems by unifying billing, stock control, purchasing, reporting, and permission management in a single web application with a clean layered architecture. At the same time, it establishes a strong foundation for future intelligent forecasting work by preparing the service boundaries, data structures, and forecast modules required for machine learning integration. As a final year research project, the system demonstrates that operational software quality and research extensibility do not need to be treated separately. Instead, both can be combined into a single coherent platform that supports real business activity today while enabling predictive decision support in the next stage of research.
