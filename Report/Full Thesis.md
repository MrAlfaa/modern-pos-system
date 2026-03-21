# Design and Development of a Modern Point of Sale Web Application with Forecast-Ready Architecture for Retail Demand Prediction

## Full Thesis

### Submitted By
Student Name: `[Enter Student Name]`  
Registration Number: `[Enter Registration Number]`  
Degree Programme: `[Enter Degree Programme]`  
Department: `[Enter Department]`  
University: `[Enter University Name]`

### Supervision
Supervisor: `[Enter Supervisor Name]`  
Co-Supervisor: `[Enter Co-Supervisor Name or N/A]`

### Submission
Month and Year: `[Enter Submission Month and Year]`

---

## Declaration
I declare that this thesis is my own work and that it has not been submitted, either in whole or in part, for any other academic award. All literature, technical documentation, public datasets, and software references used in the preparation of this document have been acknowledged in the reference list using IEEE citation style. Where design ideas, architectural approaches, or implementation concepts were informed by official documentation or published sources, those sources have been cited appropriately. Any limitations of the study, including the implementation-based evaluation scope and the absence of an extensive comparative forecasting benchmark, have also been stated clearly within the body of the thesis.

## Acknowledgment
I wish to express my sincere gratitude to my supervisor for the guidance, academic insight, and encouragement provided throughout this research project. I also acknowledge the support of lecturers, peers, and family members who contributed to the completion of this work through discussion, motivation, and practical assistance. In addition, I recognize the importance of publicly available technical resources, open software documentation, and research-oriented learning communities that supported the development of the system presented in this thesis. The official documentation for ASP.NET Core, MongoDB, FastAPI, Bootstrap, Chart.js, and Cloudinary, together with forecasting-related literature and the Kaggle forecasting dataset, played an important role in shaping both the implementation and the research perspective of this work.

## Abstract
Retail organizations, particularly small and medium-sized businesses, require more than simple billing software to operate efficiently. They need integrated control over products, categories, customers, suppliers, purchases, inventory updates, sales history, reports, user permissions, and increasingly, predictive insight into future demand. Many small-scale point of sale applications address only transaction entry and immediate invoice generation while ignoring the broader business processes that determine stock availability, replenishment timing, and managerial decision making. This creates operational fragmentation and also prevents the meaningful integration of modern analytical methods such as demand forecasting.

This thesis presents the design and development of a modern web-based Point of Sale system that addresses those limitations while also establishing a forecasting-ready architecture for future retail demand prediction. The proposed solution is implemented using ASP.NET Core MVC, Razor views, Bootstrap 5, JavaScript, MongoDB Atlas, and a Python FastAPI forecasting microservice driven by an XGBoost model. The system provides secure authentication, role-based and form-based access control, POS billing, purchases and GRN handling, inventory management, customer and supplier maintenance, sales history, report generation, product image management, loyalty-aware checkout, and a forecasting dashboard.

The central contribution of the work lies in the integration of practical retail workflows with a software architecture that is prepared for machine learning based forecasting. Historical sales data is aggregated from completed transactions, transformed into forecasting-oriented input, sent to a dedicated prediction service, and persisted as forecast documents that are then translated into reorder suggestions and managerial insights. The evaluation presented in this thesis is implementation based rather than purely statistical. It focuses on functional completeness, workflow coherence, user-role suitability, architectural extensibility, and operational relevance for a retail setting.

The study concludes that a modern POS platform can be developed as both a usable business application and a strong foundation for future research in demand prediction, inventory optimization, and retail decision support. By combining enterprise application design with AI-readiness, the project demonstrates how a final-year research system can move beyond isolated CRUD development and become a more substantial and academically relevant software artifact.

**Keywords:** Point of Sale, retail management system, ASP.NET Core MVC, MongoDB Atlas, demand forecasting, XGBoost, FastAPI, inventory management, role-based access control, loyalty-based checkout

## Table of Contents
This Markdown version is arranged in complete chapter order. When exported to PDF or Word, the final table of contents, figure list, and table list can be generated automatically by the target formatting tool.

## List of Figures
Figure 1. Overall system architecture  
Figure 2. Clean layered architecture  
Figure 3. Forecasting integration architecture  
Figure 4. POS billing and inventory workflow  
Figure 5. Main user roles and functional use cases  
Figure 6. Forecast generation sequence  
Figure 7. Conceptual data and collection model

## List of Tables
Table 1. Core technology stack  
Table 2. Functional modules of the proposed system  
Table 3. Non-functional requirements  
Table 4. Major MongoDB collections  
Table 5. Verification-oriented test summary  
Table 6. Research limitations and improvement directions  
Table 7. Selected forecasting-related feature categories  
Table 8. Example system configuration areas

---

# Chapter 1: Introduction

## 1.1 Background of the Study
Retail commerce has undergone significant digital transformation during the last decade. Customers increasingly expect fast checkout, accurate billing, clear product information, digital receipts, and consistent pricing. Business owners, in turn, expect inventory visibility, sales summaries, customer records, employee accountability, and decision-support reporting. In spite of this, many smaller retail operations still rely on fragmented software tools or manual workflows. A shop may use one tool for invoices, a spreadsheet for stock, another record for suppliers, and separate paper-based processes for purchases or approvals. Such fragmentation causes duplication of work, data inconsistency, poor visibility into stock movement, and weak support for future analytics.

A Point of Sale system is often treated as the front-facing billing tool of a store, but in reality it serves as the operational center of retail information. A completed sale changes stock, contributes to sales reports, influences customer history, and eventually becomes part of the data that can support forecasting or replenishment planning. When a POS system is designed only as a transaction entry form, the broader business value of that data is lost. Therefore, a more meaningful retail solution must integrate product management, categories, suppliers, purchases, customers, inventory changes, reporting, and administrative access within one coherent software structure.

The growing interest in data-driven retail management adds another important requirement. Businesses increasingly want answers to questions such as which products may run out soon, which items are slow-moving, how much demand to expect next week, and whether current stock levels are healthy. Such questions cannot be answered reliably unless the operational system is structured to preserve and interpret historical sales data. As a result, building a forecast-ready POS application is not simply an academic exercise. It is a practical software design goal that aligns daily business operations with future analytical decision support.

This thesis responds to that need by presenting the design and implementation of a modern web-based POS platform that is both operationally useful and architecturally prepared for future forecasting. The work extends beyond basic billing and CRUD management by including secure authentication, role governance, inventory-aware workflows, loyalty-enabled checkout, modular services, automated forecasting support, and media handling. The forecasting design uses a Python FastAPI service and an XGBoost model to demonstrate how machine learning integration can be added in a maintainable way without compromising the primary business application.

## 1.2 Problem Statement
Many retail software solutions designed for small businesses suffer from one or more of the following weaknesses: limited module integration, weak stock governance, poor user-role separation, insufficient reporting, and lack of forecasting readiness. Systems that handle billing only may not maintain consistent stock records when purchases and inventory adjustments occur. Systems that handle stock may not connect customer history or loyalty rewards to checkout. Systems used for academic projects often stop at CRUD screens and dashboards, leaving unresolved issues of layered architecture, real workflow design, and extensibility toward intelligent modules.

The specific problem addressed in this thesis is the absence of a modern, secure, modular, and forecasting-ready POS system that can support practical retail operations while also acting as a software foundation for demand prediction and inventory intelligence. In many existing systems, forecasting is treated as a separate notebook or research experiment with no integration into the main software. In contrast, this project seeks to close the gap between operational retail software and research-driven analytics by integrating them into one coherent architecture.

## 1.3 Aim of the Research
The main aim of this research is to design and develop a modern web-based Point of Sale application for retail management that supports secure and efficient daily business operations while also providing a software architecture ready for machine learning based demand forecasting and inventory decision support.

## 1.4 Objectives of the Research
The first objective is to build a modular POS platform that supports billing, product management, customer and supplier handling, purchases, inventory tracking, sales history, and reports. The second objective is to implement authentication, role-based access, and form-level screen permissions so that business operations can be governed securely. The third objective is to use MongoDB Atlas as a cloud-backed persistence layer suitable for master data, transactional records, and forecast documents. The fourth objective is to redesign important interfaces such as POS Billing and Forecasting so they are operationally realistic and user friendly. The fifth objective is to integrate a Python FastAPI forecasting service that can consume historical sales data and return prediction results for managerial interpretation. The sixth objective is to prepare the system for automatic periodic forecast generation in addition to manual refresh workflows. The seventh objective is to evaluate the implemented platform from a software engineering and operational perspective rather than limit the study to isolated programming tasks.

## 1.5 Research Questions
This study is guided by several practical and research-oriented questions. First, how can a POS application be designed so that daily retail workflows such as sales, purchases, stock updates, and customer interaction remain integrated and consistent? Second, what software architecture best supports future expansion toward forecasting and intelligent retail features without requiring a full rewrite of the operational platform? Third, how can historical sales data be preserved and structured in a way that is useful for machine learning integration? Fourth, can the forecasting pipeline be incorporated into the business application in a manner that is understandable and usable for managers rather than existing only as a technical background process? These questions shaped both the implementation and the evaluation strategy adopted in the thesis.

## 1.6 Significance of the Study
The study is significant in both practical and academic terms. From a practical viewpoint, it provides a realistic software platform that can be demonstrated as a working retail solution. The system supports immediate business functions such as checkout, stock updates, customer selection, report viewing, and purchase recording. From an academic viewpoint, the study demonstrates how software engineering, web development, cloud persistence, service integration, forecasting readiness, and user-role governance can be combined in one final-year project.

This project is especially valuable because it goes beyond building disconnected forms and reports. It shows how a transactional enterprise system can be intentionally designed for later predictive research. Many student projects stop after demonstrating data entry and a few charts. In contrast, the system described here includes a complete integration path from completed sales data to a forecasting microservice and back into the managerial interface. This makes the work more credible as applied research and also more useful as a base for future extensions such as comparative model studies, procurement optimization, or multi-store analytics.

## 1.7 Scope of the Study
The implemented scope includes login and logout, cookie-based authentication, role and form permission management, dashboard metrics, POS billing, product and category management, customers, suppliers, purchases, GRN-style stock updates, inventory views, sales history, reporting, product image handling, loyalty-based checkout behavior, and forecasting integration support. The application also includes an automatic scheduling mechanism for daily forecast generation and a modal-based presentation approach for improved user experience in both billing and forecasting modules.

The forecasting scope is intentionally integration focused. The system demonstrates how historical sales data can be aggregated and sent to a prediction service, how predictions can be stored, and how they can be translated into reorder suggestions and slow-moving indicators. However, the study does not claim a full empirical comparison of forecasting algorithms under multiple datasets and metrics. The forecasting contribution of this thesis is therefore architectural and operational rather than purely experimental.

## 1.8 Limitations of the Study
Several limitations are acknowledged at the outset. The system currently assumes a single-store operational model for forecasting even though the architecture is designed to support future multi-store expansion. The evaluation is mainly based on functional verification and architectural discussion rather than on a large controlled user study involving multiple retail organizations. The forecasting module uses XGBoost as the principal integrated model, but the thesis does not benchmark it against many alternative algorithms. In addition, although the software is implemented with enterprise-style layering and cloud persistence, the thesis remains a final-year project and therefore focuses on feasibility, integration, and system quality rather than large-scale industrial deployment evidence.

## 1.9 Organization of the Thesis
This thesis is organized into seven chapters. Chapter 1 introduces the background, problem, objectives, questions, significance, scope, and limitations. Chapter 2 reviews related literature on POS systems, inventory management, forecasting, modern web application architecture, and service-based integration. Chapter 3 discusses the methodology and system analysis process used in the project. Chapter 4 presents the system design and architecture using diagrams and conceptual models. Chapter 5 explains the implementation of the major modules and technical integrations. Chapter 6 discusses the results, testing outcomes, and interpretation of the completed system. Chapter 7 concludes the study and presents future work directions. The thesis ends with references and appendices.

---

# Chapter 2: Literature Review

## 2.1 Introduction to the Literature Review
The purpose of this chapter is to position the present study within the context of existing knowledge in retail software, inventory management, enterprise web application development, and demand forecasting. A strong POS system is not only an interface for sales entry; it is also a data generation engine and an operational coordination platform. Therefore, the literature relevant to this thesis spans both business systems and predictive analytics. This chapter reviews those areas and identifies the research gap addressed by the proposed system.

## 2.2 Point of Sale Systems in Retail Operations
Point of Sale systems are central to modern retail because they formalize the interaction between customer purchase behavior and business process execution. When a sale occurs, the system must record line items, payment details, timestamps, cashier information, stock impact, and sometimes customer history. Earlier POS implementations often focused on receipt printing and cash drawer support, but modern retail systems are expected to manage far richer information. They frequently include item lookup, barcode support, discount application, customer profiles, return handling, tax calculation, reporting, and data synchronization with back-office systems.

From a software engineering perspective, a POS system should be treated as a multi-module enterprise application rather than a single screen. The quality of such a system is influenced by how well sales operations integrate with products, inventory, customers, suppliers, and management views. If those parts are not connected, the software may still process transactions, but it will not support broader retail management or analytics.

The literature on retail information systems consistently suggests that data continuity is critical. Sales records should not exist independently from stock records, and pricing changes should not be isolated from product maintenance. When software is fragmented, businesses face duplicate entry, weak auditability, and inconsistent insights. This thesis therefore adopts the view that a POS application must be architected as an integrated operational platform.

## 2.3 Inventory Management and Replenishment Context
Inventory management literature emphasizes that correct stock levels are critical to business performance. Overstocking increases storage cost and ties up capital, while understocking leads to lost sales and customer dissatisfaction. Effective replenishment depends on knowing current stock, recent sales velocity, seasonality, safety stock needs, and supplier response times. Classical inventory management texts highlight the importance of reorder points, lead times, safety stock, and planning methods [9]. In a real retail information system, these concepts must be supported by consistent data capture rather than by isolated manual calculations.

In the context of this thesis, inventory management is not handled as an isolated module. Purchases increase stock, billing decreases stock, and forecast outputs influence reorder recommendations. This integrated treatment reflects the literature view that inventory decisions depend on the continuity of transactional data and managerial interpretation rather than on one-time snapshots.

The relationship between inventory and sales is especially important. A system that deducts stock incorrectly during checkout, or fails to increase stock consistently during purchases, undermines the reliability of reports and forecasting. This means inventory consistency is both an operational requirement and an analytical requirement. For this reason, the present study treats inventory control as a foundational component rather than as a secondary feature.

## 2.4 Web-Based Enterprise Applications
Enterprise web applications benefit from architectures that encourage separation of concerns, structured validation, authentication, and maintainable UI composition. ASP.NET Core MVC is suitable in this regard because it provides routing, middleware, dependency injection, controller/view coordination, model binding, and authentication infrastructure [4]. These capabilities are especially useful in business applications where multiple modules must share layout patterns, authorization rules, and service-layer logic.

Web-based delivery is also advantageous for retail systems because it enables centralized updates, device-independent access, and easier deployment in comparison with isolated desktop software. When combined with responsive frontend tools such as Bootstrap, the system can adapt to desktop, laptop, and tablet usage contexts. For this project, those qualities were important because the application needed to support both operational workflows like billing and managerial workflows like forecasting and reporting.

Another relevant consideration is maintainability. In many smaller systems, logic becomes tightly coupled to UI actions, making future enhancement difficult. A layered web application, by contrast, allows the developer to separate view presentation, request coordination, business rules, and persistence logic. This separation is especially important when analytical or automation-focused features are added later. The thesis adopts this literature-backed engineering approach.

## 2.5 Document Databases and Retail Data Structures
Retail applications contain a mixture of relatively stable master data and evolving transactional data. Products, categories, users, and suppliers are examples of master data, while sales and purchases are transactional documents that often include nested item arrays, payment details, and calculated values. MongoDB is appropriate for this pattern because its document-oriented model fits nested business objects naturally [5]. MongoDB Atlas further adds cloud-hosted reliability and remote management convenience, which is useful for modern web applications and student research projects alike.

The choice of MongoDB also supports flexibility in areas such as forecasting. Forecast documents can store generated timestamps, product-level predictions, confidence labels, daily breakdowns, reorder suggestions, and source metadata without forcing rigid relational redesign each time the forecasting logic evolves. This flexibility is one of the reasons document databases are frequently considered suitable for rapidly evolving business platforms.

From a research perspective, the use of a document database is also useful because it supports quick adaptation when project scope grows during implementation. In this thesis, evolving requirements such as payment breakdown fields, loyalty behavior, forecast metadata, and Cloudinary-backed image URLs could be supported without a highly disruptive schema migration burden.

## 2.6 Demand Forecasting in Retail
Demand forecasting is the process of estimating future sales based on historical patterns and relevant context variables. In retail, forecasting is especially useful because demand is influenced by time, item identity, store effects, seasonality, promotions, and consumption behavior. Forecasting literature emphasizes the value of time-based feature engineering, lag variables, trend components, and rolling statistics in predicting future demand [2]. Such methods are more meaningful when the historical data is consistently structured and available at the correct time granularity.

Retail demand forecasting can support several practical outcomes. It can help businesses anticipate future sales, plan stock replenishment, identify likely shortages, and detect products with unusually low expected movement. However, a forecasting model alone is not enough. The prediction must be embedded into a business workflow that converts numbers into decisions. This is why the architecture of the surrounding application is so important.

The forecasting process in a business system differs from the forecasting process in a research notebook. In a notebook, the analyst can load a dataset, engineer features, train or apply a model, and inspect metrics. In a live retail system, the software must first capture correct operational data, aggregate it by the correct time granularity, manage missing values safely, preserve product and store mappings, interpret model output into business terms, and expose the results through understandable interfaces. This broader operational requirement is central to the current thesis.

## 2.7 XGBoost in Forecasting-Oriented Systems
XGBoost is widely used in machine learning for structured tabular data because it combines strong predictive performance with efficient tree boosting and regularization [1]. It is particularly useful when feature engineering plays a major role, as is often the case in retail forecasting. Time-based forecasting with XGBoost commonly relies on engineered features such as day-of-week, month, lag values, rolling means, rolling standard deviations, and trend indicators. Such features can capture seasonality, recent sales momentum, and short-term demand changes.

The present project adopts XGBoost not because it is the only viable forecasting model, but because it is a credible and practical model for a forecast-ready integration architecture. The model can consume engineered feature rows created from historical daily sales data, and its outputs can be transformed into business-scale demand predictions. This makes it appropriate for an implementation where software integration and maintainability are central concerns.

It is also important that XGBoost integrates well with a service-based architecture. The model can be serialized, loaded in a Python service, and used behind a simple prediction API. This supports decoupling between the main web system and the forecasting runtime. For a final-year project, such decoupling is valuable because it demonstrates awareness of maintainable system boundaries rather than relying on tightly coupled experimental code.

## 2.8 Forecasting Datasets and the Kaggle Benchmark
Public forecasting datasets are useful because they provide a structured foundation for model development and architectural planning. The Kaggle Store Item Demand Forecasting Challenge is especially relevant because it models retail demand using store, item, date, and sales values [3]. The problem structure aligns closely with the type of historical data that a POS system can produce if completed sales are aggregated daily by product and store. For this reason, the dataset influenced the forecasting design used in this project, especially the engineering of features and the expected separation between product identity, store identity, and time-based explanatory variables.

The significance of the Kaggle challenge in this thesis is not that the application directly reproduces the competition environment. Rather, the challenge offers a practical example of how a retail prediction problem can be structured around historical daily item demand. It also reinforces the importance of data consistency, feature engineering, and evaluation-ready data pipelines.

## 2.9 FastAPI and Service-Oriented ML Integration
FastAPI is a modern Python framework that is particularly well suited for lightweight machine learning service exposure because it supports request validation, typed schemas, and rapid development of REST endpoints [6]. When a forecasting model is served through FastAPI, the main web application does not need to execute Python code directly. Instead, it can consume a clear HTTP API. This approach is useful for maintainability because the web platform and the forecasting service can evolve independently while still cooperating through stable contracts.

The service-oriented approach is especially important in mixed-technology systems. In the project described by this thesis, the core retail platform is written in ASP.NET Core while the forecasting logic is hosted in Python. The literature on enterprise application structure supports this kind of layered and service-separated design because it improves clarity, modularity, and adaptability [12].

The operational value of this design is also significant. If the forecasting model is retrained or replaced later, the main application does not need a complete redesign. Only the service behavior and its contracts need to remain compatible. This is one of the reasons the current study treats service separation as an architectural strength rather than an implementation burden.

## 2.10 Frontend Frameworks and Visualization
Business applications require more than functional correctness. They must also present complex information clearly. Bootstrap supports responsive layouts, forms, grids, modals, spacing utilities, and component consistency [7], making it suitable for dashboard and form-driven applications. Chart.js provides lightweight, browser-based chart rendering, which is useful for displaying forecast data and management summaries [8]. In this project, both were used to turn stored forecast results into understandable visual insights.

Visualization is particularly important in forecasting because raw numeric rows are difficult to interpret quickly. A manager can understand top-demand items, reorder-priority products, and category-level predicted demand much faster through charts than through plain tables alone. This is why the Forecasting screen was designed so that charts receive priority space and the detailed results table is available through a modal.

## 2.11 Loyalty, Customer-Centered Billing, and UX Considerations
A useful POS platform should connect customer selection to checkout rather than treat the sale as anonymous by default. Customer-linked transactions allow the business to build loyalty programs, review customer history, and personalize interactions. From a UX perspective, billing interfaces must also support speed and clarity. Cashiers need to see the live cart, product details, payment method, and totals without excessive screen switching. Therefore, user-friendly design decisions such as modal-driven product selection, visible cart summaries, and compact checkout flows contribute to both usability and operational correctness.

The literature around enterprise system usability consistently indicates that workflow friction can reduce both productivity and accuracy. In a POS context, this means screen design directly affects operational quality. The present study therefore treats UI redesign decisions as part of the system engineering process, not merely as cosmetic changes.

## 2.12 Research Gap
The reviewed literature and practical software patterns reveal a gap between operational POS development and forecasting-focused research. Many retail applications are built as narrow transaction systems that do not provide architectural hooks for machine learning integration. At the same time, many forecasting studies focus on notebooks, datasets, and model outputs without embedding those outputs into a usable business application. The gap addressed by this thesis is the creation of an integrated retail platform that supports immediate business operations while also preserving the architectural and data foundations required for demand forecasting.

This gap is significant for final-year project research because it provides an opportunity to go beyond isolated forms, isolated analytics, or isolated technical experiments. By combining both operational software and predictive readiness, the project demonstrates a broader understanding of real-world software engineering and practical business value.

## 2.13 Conceptual Position of the Present Study
The present study positions itself at the intersection of enterprise application design and applied forecasting integration. It does not attempt to claim that one forecasting algorithm is universally best. Instead, it argues that the more urgent and foundational contribution in a final-year context is to build the software environment in which predictive methods can be meaningfully applied. The thesis therefore contributes a complete POS system, a forecast-ready data and service architecture, and a demonstration of how predictive outputs can become part of managerial decision support.

---

# Chapter 3: Methodology and System Analysis

## 3.1 Research Methodology
This study follows an applied software engineering methodology. The project began with problem identification and requirement analysis based on realistic retail workflows. Those requirements were then converted into modules, domain models, service boundaries, user-interface structures, and data persistence strategies. The implementation followed an iterative build-and-refine approach in which operational modules were completed first, followed by usability improvements, forecasting integration, automation support, and report packaging.

The methodology is not purely experimental in the statistical sense. Instead, it is development centered, because the main research artifact is a completed system. The evaluation is therefore based on functional verification, module integration quality, architectural readiness, workflow completeness, and future extensibility. This approach is appropriate because the thesis is primarily concerned with designing and implementing a modern POS platform that can later support deeper forecasting experimentation.

## 3.2 Requirement Elicitation
Requirements were derived from the expected activities of users in a retail environment. These included cashier tasks such as product lookup, billing, customer selection, discount handling, payment collection, and invoice generation. They also included managerial tasks such as viewing dashboard summaries, inspecting stock conditions, reviewing sales history, and analyzing forecast outputs. Administrative requirements focused on user creation, role definition, permission mapping, and master-data governance.

The system was therefore planned around three primary user groups. Cashiers focus on operational speed and transaction completion. Managers focus on information visibility and decision support. Administrators focus on control, configuration, and security. This role-based view became an important analytical framework for organizing the software.

## 3.3 Functional Requirements
Functional requirements define what the system must do to support the target retail environment. They include the ability to authenticate users, manage roles and permissions, create and update products, organize categories, handle customer and supplier records, process purchases, maintain inventory, complete billing, generate invoices, view sales history, produce reports, and display forecasts.

### Table 1. Core Technology Stack
| Concern | Selected Technology | Purpose |
| --- | --- | --- |
| Frontend | ASP.NET Core MVC, Razor, Bootstrap 5, JavaScript | Responsive user interface and interaction |
| Backend | ASP.NET Core 8 | Business logic, dependency injection, middleware, security |
| Database | MongoDB Atlas | Cloud-backed document persistence |
| Forecast Service | Python FastAPI | External inference and prediction API |
| Forecast Model | XGBoost | Demand forecasting from engineered features |
| Charts | Chart.js | Forecasting and management visualizations |
| Exports | ClosedXML, QuestPDF | Excel and PDF support |
| Media | Cloudinary | Product image upload and storage |

### Table 2. Functional Modules of the Proposed System
| Module | Purpose |
| --- | --- |
| POS Billing | Product selection, cart management, payment, invoice generation |
| Products | Product CRUD, barcode handling, stock thresholds, image management |
| Categories | Classification and lookup support |
| Inventory | Stock visibility, movement consistency, low stock monitoring |
| Purchases / GRN | Supplier-driven stock receiving and stock increase |
| Customers | Customer profiles, loyalty points, purchase linkage |
| Suppliers | Supplier records and procurement linkage |
| Sales History | Historical invoice viewing and reprint support |
| Reports | Business summaries, exports, and analytics views |
| Users / Roles / Permissions | Access control and role governance |
| Forecasting | Demand prediction insight, reorder support, slow-moving analysis |

### Table 3. Non-Functional Requirements
| Requirement | Interpretation in This Study |
| --- | --- |
| Security | Cookie authentication, hashed passwords, screen-level permissions |
| Maintainability | Layered services, repositories, DTO separation |
| Scalability | Cloud-backed storage and modular feature boundaries |
| Usability | Compact UI, cashier-oriented billing, modal-driven detail flows |
| Extensibility | FastAPI forecasting integration and scheduled automation |
| Reliability | Persisted sales, purchases, forecasts, and settings state |

## 3.4 Actor Analysis
Administrators require broad system visibility but are concerned mainly with control. They create users, assign roles, configure permissions, and maintain foundational entities such as products and categories. Managers require summary dashboards, reports, stock awareness, and forecast insight. Their primary interest is not entering each transaction manually but understanding the operational state of the store. Cashiers interact with the POS billing experience directly. They need a fast and accurate interface that allows them to search products, add items to a cart, select customers, collect payments, redeem loyalty points when valid, and complete the sale.

This actor analysis influenced both backend design and UI design. For example, the forecasting module belongs naturally in the manager's information domain, while checkout-specific form behavior belongs to the cashier's workflow domain. Such separation reduces interface clutter and improves role clarity.

## 3.5 Business Process Analysis
The system was modeled around a set of linked retail processes. Product and supplier data enable purchases. Purchases increase stock. Stock availability influences POS billing. Completed billing decreases stock and contributes to sales history. Sales history contributes to reports and also becomes the basis for forecasting. Forecast outputs then influence reorder recommendations and managerial review. This process chain means the application cannot be treated as a set of isolated forms. Each module must preserve consistency with others.

From a research perspective, this process linkage is especially important because forecasting depends on the integrity of the sales history. If billing and inventory are not correctly implemented, the forecasting module cannot produce meaningful business insight. Therefore, system analysis in this project always treated forecasting as dependent on operational correctness.

## 3.6 Feasibility Analysis
The project is technically feasible because the chosen framework combination is mature, well documented, and suitable for enterprise-style web applications. ASP.NET Core supports modular business application development, MongoDB Atlas provides accessible cloud persistence, and FastAPI offers an efficient path for Python-based model serving. The XGBoost model is practical for feature-engineered forecasting and fits the project goal of integrating prediction into business software.

The project is also operationally feasible because the modules mirror common retail tasks. Product management, stock receiving, checkout, invoice generation, and reporting are all standard business needs. Forecasting is introduced as decision support rather than as a replacement for operational judgment. Academically, the project is feasible because it demonstrates complete system development while still supporting future research expansion in forecasting, inventory optimization, and intelligent retail analytics.

## 3.7 Data Considerations
The system stores master data, transactional data, and derived forecast data. Master data includes products, categories, suppliers, customers, users, roles, and permissions. Transactional data includes sales and purchases. Derived data includes forecast documents, reorder suggestions, and summary indicators. Forecast generation depends on daily aggregated completed sales, which means raw invoice-level data must first be transformed into forecasting input. This relationship between operational data and analytical data was built directly into the service design.

### Table 7. Selected Forecasting-Related Feature Categories
| Feature Category | Examples |
| --- | --- |
| Identity Features | Store code, item code |
| Time Features | Day of week, day of month, month, quarter |
| Cyclical Features | Month sine, month cosine, weekday sine, weekday cosine |
| Lag Features | Lag 1, lag 2, lag 3, lag 7, lag 14 |
| Rolling Features | Rolling mean 7, rolling mean 14, rolling std 7 |
| Trend Features | Trend 1 to 7, trend 7 to 14 |

## 3.8 Development Strategy
The software was developed incrementally. First, the core authentication and shell layout were implemented. Then master data modules such as products, categories, customers, and suppliers were created. Purchases, inventory, and billing followed. Once the operational foundation was stable, the forecasting architecture was integrated through DTOs, API contracts, persistence logic, and UI visualizations. Later iterations focused on usability improvements, automatic forecast scheduling, Cloudinary image support, loyalty-aware checkout, and reporting refinements.

This iterative approach was essential because many implementation decisions became clearer only after earlier modules were working. For example, the redesign of the POS Billing page into a cart-focused modal workflow emerged from observing that a large product grid and checkout panel on one screen reduced usability. Likewise, the forecasting table was moved into a modal after experience showed that charts needed more visual space on the main screen.

## 3.9 Ethical and Practical Considerations
The thesis does not involve sensitive clinical or biometric data, but it does involve business-oriented user and transaction information. Therefore, ethical handling of user accounts, passwords, and configuration secrets remains important. Passwords were designed to be stored in hashed form rather than plain text. Sensitive integration values such as cloud media credentials and database connection details are intended to be kept in secure configuration storage or user secrets rather than being exposed directly in publicly shared project files. This design choice supports safer project demonstration and better professional practice.

In practical terms, the system was also designed to reduce avoidable operational confusion. For example, auto forecasting was implemented as a background activity, while manual forecast generation remains available for user control. Similarly, product image upload supports cloud-hosted storage while preserving a manual URL fallback. These decisions reflect the principle that software should remain flexible during both development and deployment.

---

# Chapter 4: System Design and Architecture

## 4.1 Architectural Overview
The implemented system follows a layered web-application architecture centered on ASP.NET Core MVC as the orchestration layer and MongoDB Atlas as the persistence platform. The frontend uses Razor views, Bootstrap 5, and JavaScript to create role-aware business screens. The service layer contains business rules for billing, reporting, forecasting, loyalty handling, and media integration. A separate Python FastAPI microservice is used for future-facing demand prediction workflows and interacts with persisted retail history through JSON APIs.

Figure 1 illustrates the overall system architecture of the project. It shows the interaction between users, the ASP.NET Core application, MongoDB Atlas, the reporting and export layer, Cloudinary-based image management, and the FastAPI forecasting service.

![Figure 1. Overall system architecture](images/thesis-system-architecture.png)

Figure 2 presents the clean layered architecture used in the application. The design separates presentation, controllers, services, repositories, and data stores. This separation supports maintainability and makes it easier to extend the application with features such as automatic forecasting and media upload without rewriting the core billing module.

![Figure 2. Clean layered architecture](images/thesis-layered-architecture.png)

## 4.2 Design Principles
Several design principles guided the architecture. The first was separation of concerns. User-interface composition, controller coordination, domain logic, and persistence responsibilities were intentionally separated so that changes in one area would not unnecessarily disrupt another. The second principle was operational continuity. A sale should influence stock, customer history, reports, and future forecasts in a consistent chain. The third principle was extensibility. The system needed to support later analytical features such as automatic forecasting, richer replenishment rules, and possibly multi-store operations. The fourth principle was usability. Important screens such as billing and forecasting were redesigned to better match real user behavior rather than remain as overloaded academic demos.

## 4.3 Forecasting Integration Architecture
The forecasting module is intentionally separated from the main transactional platform. The POS system aggregates historical daily sales from completed sales invoices, engineers the feature data required by the trained XGBoost model, calls the FastAPI service, and receives prediction results as JSON. Those predictions are then converted into reorder suggestions, slow-moving flags, summary charts, and persisted forecast documents. This integration approach avoids mixing Python model execution inside the .NET runtime while keeping the business workflow tightly connected.

![Figure 3. Forecasting integration architecture](images/thesis-forecasting-integration.png)

The forecasting integration design also supports maintainability because model files, feature columns, API contracts, and scheduling behavior can evolve independently from the billing and inventory modules. This was one of the major architecture goals of the project. By persisting forecast outputs in MongoDB after generation, the system also allows the UI to display stored results without recalculating predictions every time the page is opened.

## 4.4 POS Billing and Inventory Workflow
The billing workflow begins when the cashier opens the POS page, selects or confirms a customer, adds products to the cart, edits quantity or discount values, chooses the payment method, and completes the transaction. After checkout, the system persists the sale, updates stock quantities, adjusts loyalty points where applicable, and generates the e-bill or invoice view. In parallel, the sale becomes part of the historical data foundation used by reporting and forecasting workflows.

![Figure 4. POS billing and inventory workflow](images/thesis-pos-workflow.png)

This workflow highlights an important design reality of the system: the billing page is not merely a frontend screen. It is the source of data consistency for several downstream modules. Therefore, UX improvements to the billing process also improve data reliability and later analysis quality.

## 4.5 User Roles and Use Cases
Role-based design was a critical part of the system. Administrators configure the system, manage users, roles, and permissions, and maintain master data. Managers consume dashboards, reports, forecasting views, and stock insights. Cashiers handle billing and customer-facing transaction activities. Figure 5 summarizes the use case relationships among the three main user groups and the principal modules of the system.

![Figure 5. Main user roles and functional use cases](images/thesis-use-case-diagram.png)

This use-case separation is important because it shapes both security and usability. A cashier should not be distracted with administrative controls, and a manager should not need to navigate through transaction-heavy pages just to review forecast outputs. The architecture and menu system therefore reflect intentional role separation.

## 4.6 Forecast Generation Sequence
The forecasting process is implemented as a multi-step business sequence. The POS system queries historical sales, transforms them into daily product histories, sends them to the FastAPI prediction service, and persists the returned predictions to MongoDB. The same sequence is used for both manual forecast refreshes and automatic scheduled runs. Figure 6 summarizes this operational interaction.

![Figure 6. Forecast generation sequence](images/thesis-forecast-sequence.png)

The sequence also highlights why the project uses a dedicated forecasting service rather than embedding the model directly into the web application runtime. Separation of the prediction path reduces coupling and makes model updates safer.

## 4.7 Conceptual Data Model
Although MongoDB is document-oriented rather than relational, the project still benefits from a conceptual collection model. Products, categories, suppliers, customers, sales, purchases, users, roles, permissions, forecasts, and settings are stored as separate logical collections with application-level relationships. Figure 7 shows the conceptual data structure used by the thesis implementation.

![Figure 7. Conceptual data and collection model](images/thesis-conceptual-data-model.png)

### Table 4. Major MongoDB Collections
| Collection | Purpose |
| --- | --- |
| Users | Authentication, role assignment, and audit information |
| Roles | Role definitions and linked permissions |
| Permissions | Screen-level permission definitions |
| Products | Product master data, pricing, image URL, forecast item code |
| Categories | Category master records |
| Suppliers | Supplier details |
| Customers | Customer profiles and loyalty points |
| Sales | Completed invoices with line items and payment details |
| Purchases | Purchase and GRN style stock-in records |
| Forecasts | Predicted demand, reorder status, and forecast breakdown |
| AppSettings | Key-value operational settings including forecast markers |

The conceptual model demonstrates that the application has grown beyond a flat set of pages. It uses connected collections that support operational workflows, forecast persistence, scheduled run tracking, and configurable settings.

## 4.8 Security and Access Design
Security design in the project is based on authenticated access, hashed passwords, role assignment, and screen-level permission control. The login system establishes the user identity, while role and permission checks determine which modules appear in the navigation and which actions are available. This is especially important in a retail environment where billing, reports, user management, and forecasting may be handled by different staff categories.

The security design also extends to configuration handling. Sensitive values such as database connection strings, cloud media credentials, and forecasting service URLs are meant to be handled through configuration binding and secrets management practices rather than through insecure hard-coded values.

## 4.9 User Interface Design Strategy
The interface design aimed to remain practical for a final-year project demonstration while still resembling a commercial retail application. The dashboard, POS billing page, reporting views, and forecasting screen were all revised toward a compact and modern layout. Special attention was given to the forecasting page and billing page because those modules combine dense information with action-driven workflows. The final design choice was to keep core actions visible, reduce unnecessary whitespace, and provide charts, tables, and modals in a way that supports operational readability.

The POS Billing redesign is a particularly good example of this strategy. Instead of leaving the screen crowded with a full product grid, checkout controls, and multiple information panels at once, the final design moves product selection into a modal and payment into a checkout modal. This makes the bill and cart the main focus of the page. The forecasting page follows a similar principle by keeping charts prominent and moving the detailed results table into a dedicated modal.

## 4.10 Deployment-Oriented Architecture Perspective
Although the system is implemented as a final-year project, the architecture was designed with deployment-oriented thinking. The ASP.NET Core application can run independently as the main operational platform. MongoDB Atlas provides the central cloud database. The FastAPI service can run on the same machine in development or on a separate service host in production-style environments. Cloudinary provides off-application media hosting for product images. This separation means the project demonstrates realistic concerns such as service coordination, API communication, hosted assets, and scheduled background activity.

---

# Chapter 5: Implementation

## 5.1 Overview of the Implementation
The implementation of the proposed system followed the architecture discussed in the previous chapter. ASP.NET Core MVC was used as the foundation for the main application, with services and repositories handling the majority of business and persistence logic. MongoDB Atlas was used as the primary data store. Razor views, Bootstrap 5, and JavaScript handled the user-facing interface. Python FastAPI was used for forecasting integration. The final result is a complete retail platform with multiple interacting modules and a forecast-ready software pipeline.

## 5.2 Application Shell and Navigation
The application uses a consistent layout structure that includes a sidebar, top bar, and content area. This design allows users to move between modules without losing orientation. Role-sensitive navigation ensures that users only see screens relevant to their permissions. The layout also supports shared styling for cards, tables, badges, alerts, charts, and modal dialogs, which reduces UI inconsistency and improves maintainability.

The shell was refined over the project timeline to create a more compact and professional visual identity. Oversized typography, invisible action buttons, crowded tables, and unclear panel structure were gradually improved. This iterative refinement was important because the system had to remain suitable both for supervisor review and for realistic business demonstration.

## 5.3 Authentication and Authorization Implementation
Authentication is implemented using ASP.NET Core cookie authentication. User accounts are stored in the database with hashed passwords rather than plain text. After login, the application loads the user's role and permission context and adjusts accessible screens accordingly. Logout behavior was refined to use a safer and clearer POST-based flow rather than a hidden or confusing link action.

Authorization in this project goes beyond basic roles. It also includes form-level permissions so that access can be controlled at the screen or module level. This makes the system more credible as an enterprise-style application because administrators can tailor access beyond broad high-level labels. Such control is especially useful when the same application must serve cashiers, managers, and administrators with different responsibilities.

## 5.4 Product, Category, Supplier, and Customer Modules
The master-data modules form the foundation of the operational platform. Products contain identity data, prices, barcode values, category references, supplier references, stock-related fields, and image information. Categories allow products to be grouped and filtered more effectively. Suppliers support purchase records and stock replenishment workflows. Customers support sales linkage, loyalty tracking, and future relationship-oriented features.

These modules appear simple at first glance, but they are critical to system quality. Without clean product data, billing becomes unreliable. Without supplier data, purchase tracking becomes weak. Without customer data, loyalty functionality and customer-aware billing lose meaning. Therefore, the implementation of master data was treated as a major part of the overall solution.

## 5.5 Product Image Handling with Cloudinary
One of the practical enhancements added during implementation was cloud-backed product image handling. Product forms were extended to support image file upload in addition to manual URL entry. When an image file is uploaded, the server sends it to Cloudinary and stores the secure URL returned by the service. If no file is uploaded, the user may still provide an image URL manually. This approach balances convenience and compatibility.

The use of Cloudinary is significant from a software design standpoint. Instead of storing media files directly within the application or relying on fragile local paths, the system delegates media hosting to a dedicated service. This reduces local file management complexity and allows the same image URL to be rendered in products, billing, and other views. It also shows that the project considered real deployment concerns rather than assuming all assets would remain local.

## 5.6 Purchases, GRN, and Inventory Logic
The purchases and GRN workflow records stock incoming from suppliers. When a purchase is completed, the inventory-related values for the relevant products are updated. This stock increase logic complements the stock deduction logic used during POS billing. By connecting both purchase-side and sale-side stock movement into the same data model, the application maintains more accurate inventory visibility than a billing-only system.

The inventory module presents stock levels and supports management awareness around low stock conditions. Reorder level and safety stock related values are especially relevant because they later connect to the forecasting and reorder suggestion features. This is another example of operational design decisions supporting analytical readiness.

## 5.7 POS Billing Workflow Implementation
The POS Billing workflow underwent significant redesign during the project. Earlier layouts placed large product sections and checkout controls on the same screen, which reduced usability. The final implementation instead focuses on a cashier-first workflow where the live cart remains the main working area. Product addition is handled through a product-picker modal that supports search, category filtering, barcode lookup, and adjustable card size. Checkout is handled through a dedicated modal that presents payment and loyalty controls more clearly.

This redesign reflects an important software engineering lesson. A technically working interface is not necessarily a good operational interface. By iteratively revising the billing page, the project improved cashier efficiency, reduced visual clutter, and made the software feel more like a practical commercial application.

## 5.8 Payment Methods and Checkout Logic
The checkout flow supports multiple payment methods, including cash, card, fund transfer, and split payment. Each method reveals its relevant fields. Cash payment emphasizes amount received and change. Card payment focuses on card amount and optional reference information. Fund transfer includes reference details. Split payment allows multiple payment components to combine toward the final payable amount.

This implementation is important because retail payment handling is often more complex than a single numeric field. By explicitly modeling payment modes and their associated data, the system provides a more realistic and extensible checkout process. The same data is persisted to the sale record and later reflected in invoice or sales history views.

## 5.9 Customer Loyalty Integration
The project integrates customer loyalty behavior directly into checkout. When a named customer is selected, the system can show the available loyalty points, allow valid redemption, and calculate points earned from the completed purchase according to the configured business rule. Walk-in customers do not redeem or earn points, which preserves a clear distinction between anonymous and identified sales.

The value of this feature is twofold. Operationally, it enhances customer-facing service and demonstrates a more advanced billing process. Academically, it shows that the system captures and applies business rules beyond simple data persistence. Loyalty integration required both frontend interaction design and backend calculation logic, illustrating the importance of coordinated full-stack development.

## 5.10 Sales History, Reporting, and Export Behavior
Completed transactions are stored with sufficient detail to support later review. Sales history views allow users to inspect invoice records and, where appropriate, revisit the generated bill. Reporting features summarize business activity and support export-friendly outputs. The use of tools such as ClosedXML and QuestPDF reinforces the idea that the project is not limited to on-screen data viewing but can also support broader administrative workflows.

Reports are especially important in a management context because they turn operational data into decision-support visibility. In this system, reports work alongside the dashboard and forecasting screen, helping managers move from transactional detail to summary understanding.

## 5.11 Forecasting Service Integration
The forecasting feature is implemented through a separate Python FastAPI service. The service loads two important files: the trained XGBoost model file and the stored feature-column definition file. The first file contains the learned relationship between engineered sales-history features and forecast targets. The second file provides the exact feature names and order that the model expects during prediction. This distinction is important because forecasting models often fail at inference time if the incoming feature layout does not match training.

On the ASP.NET side, completed sales are aggregated into daily product sales histories. Those histories are transformed into request DTOs and sent to the FastAPI API through an `HttpClientFactory`-based integration service. Returned predictions are converted from log scale into business-scale quantities, enriched with reorder logic, saved into MongoDB, and then displayed in the Forecasting dashboard.

The system also preserves the difference between raw model output and business interpretation. The model predicts values associated with a transformed demand target, and those outputs are converted back into units that make sense to the user interface and reorder logic. This implementation detail is important because a research-ready forecasting integration must respect the assumptions under which the model was originally trained.

## 5.12 Forecast Result Storage and Business Interpretation
Forecast results are not treated as temporary UI values. They are persisted in a dedicated Forecasts collection so the application can reload them, filter them, visualize them, and compare their generated times. Each forecast document stores product identity, store identity, next-day prediction, next-7-day total, daily breakdowns, reorder suggestions, slow-moving indicators, confidence labels, generated timestamps, and source metadata.

Persisting forecast results has several advantages. First, it avoids unnecessary repeated prediction calls for every page view. Second, it gives managers a stable record of what was generated for a given date. Third, it allows the system to distinguish between automatically generated and manually refreshed forecasts. Fourth, it prepares the application for future historical analysis of forecast behavior itself.

## 5.13 Automatic Forecast Scheduling
The system includes a hosted background service that supports scheduled daily forecast generation. This means the Forecasting page is no longer dependent only on manual user-triggered generation. At runtime, the application checks whether the daily forecast has already been generated for the configured store. If not, and if the scheduled time has been reached, it triggers the same generation service used by the manual workflow. Persisted run markers prevent duplicate forecasts from being produced repeatedly after application restart. This approach demonstrates a practical bridge between operational software and predictive automation.

The scheduling functionality is especially valuable because it shifts forecasting from a purely user-triggered activity to an operational background capability. Managers can still use manual generation and refresh actions when needed, but the system is also capable of maintaining current forecasts over time without relying on constant human intervention.

## 5.14 Forecasting Screen and Visualization
The Forecasting screen provides summary cards, charts, filters, and detailed forecast results. The results table was redesigned into a modal-driven pattern so that the chart area remains clean and readable. Users can view top predicted products, reorder-heavy products, slow-moving products, and category-wise demand without the screen being dominated by a wide data table. The full results remain accessible through a dedicated modal, preserving detail without harming readability.

This redesign is noteworthy because it reflects a broader principle: screens with high information density benefit from separating overview and detail. Charts provide quick interpretation, while modal-based tables preserve depth when the user actively requests it. The forecasting screen therefore supports both summary consumption and detailed inspection.

## 5.15 Configuration and Environment Support
The application uses configuration binding to manage operational settings. These include database connectivity, forecasting API endpoints, scheduling values, and image upload settings. Sensitive values are intended to be stored in environment-aware configuration or user secrets. This approach supports safer local development and prepares the application for more realistic deployment scenarios.

### Table 8. Example System Configuration Areas
| Configuration Area | Purpose |
| --- | --- |
| MongoDB Settings | Database name, connection string, collection mapping |
| Forecast API Settings | Base URL, timeout, service behavior |
| Forecasting Options | Auto-run enablement, schedule time, thresholds |
| Loyalty Rules | Earn and redemption behavior |
| Cloudinary Settings | Cloud name, API key, secret, image folder |

## 5.16 Summary of the Implementation Chapter
The implementation described in this chapter demonstrates that the project is far more than a collection of screens. It is a coordinated business application with secure access, structured master data, transactional correctness, media handling, automated forecasting support, and user-oriented workflow refinements. This implementation depth is what makes the system suitable as both a final-year development project and a research-oriented foundation.

---

# Chapter 6: Results, Testing, and Discussion

## 6.1 Evaluation Approach
The evaluation strategy used in this study is implementation based. Instead of claiming unsupported statistical superiority of a forecasting algorithm, the project is assessed on whether the complete retail platform functions correctly, integrates its modules coherently, and exposes a credible forecasting workflow. Testing therefore emphasized module interaction, UI usability, data persistence, payment handling, access control, and forecast lifecycle behavior.

This type of evaluation is appropriate because the main artifact of the research is the working system. The thesis does not present a large benchmark competition between forecasting models. Instead, it demonstrates how operational retail software can be built to support such research meaningfully. Therefore, the most relevant evidence concerns completeness, correctness, and extensibility.

## 6.2 Functional Verification Outcomes
The implemented system successfully supports secure login, role-based navigation, product and category management, supplier and customer maintenance, purchase recording, inventory updates, POS billing, invoice generation, reporting, and forecasting display. The checkout workflow supports multiple payment modes and loyalty redemption behavior. Forecast results can be generated manually and automatically, stored in MongoDB, and explored through charts and a detailed modal workflow.

### Table 5. Verification-Oriented Test Summary
| Area | Verified Behavior | Outcome |
| --- | --- | --- |
| Authentication | Login, logout, cookie session, role-aware navigation | Passed |
| Permissions | Screen access based on role and form permissions | Passed |
| POS Billing | Cart updates, checkout, invoice generation, stock deduction | Passed |
| Loyalty | Redemption and earning for named customers only | Passed |
| Purchases | Stock increase through purchase and GRN flow | Passed |
| Reports | Dashboard metrics and export-ready reporting views | Passed |
| Forecasting | Manual generation, stored forecasts, chart rendering, result modal | Passed |
| Auto Forecasting | Daily scheduled trigger with persisted run markers | Passed |
| Product Images | Cloudinary upload with URL fallback | Passed |

## 6.3 Billing and Transaction Workflow Results
The billing flow produced one of the most visible improvements in the project. Earlier layouts made it difficult to keep the cart visible while browsing products or completing checkout. Through redesign, the final interface became more cashier friendly by centering the live bill, moving product browsing into a modal, and handling payment in a separate checkout modal. This resulted in a clearer operational sequence: add product, review cart, select customer if needed, choose payment type, complete sale, and open the e-bill.

The loyalty-enhanced checkout also behaved correctly under the tested scenarios. Named customers could redeem points according to the configured rules and earn new points after purchase. Walk-in customers did not use the loyalty logic, preserving correct business separation.

## 6.4 Forecasting Readiness and Workflow Results
One of the main outcomes of the project is that forecasting was treated as part of enterprise workflow design rather than as a detached analytical experiment. Historical sales aggregation, feature engineering support, API-based prediction, forecast persistence, reorder insight, and UI presentation were all designed as a continuous operational chain. This makes the application highly suitable for further research, because the next stage of work can focus on model evaluation, hyperparameter experimentation, forecast accuracy metrics, and advanced replenishment policies without first rebuilding the software foundation.

The addition of automatic daily forecasting improves this readiness even further. Forecast generation is no longer dependent only on a user remembering to press a button. At the same time, manual controls remain available for manager-driven refresh scenarios. The combined approach is operationally practical and architecturally credible.

## 6.5 Visualization and User Experience Discussion
Several UI refinements were made during the project to improve operational usability. The POS Billing screen was redesigned multiple times to ensure the cart remained visible and that product addition and checkout were handled through modals rather than through an overloaded single screen. The Forecasting screen was similarly refined so that charts could remain clear while forecast tables were moved to a dedicated modal. These improvements reflect an iterative development process in which working functionality was gradually aligned with real cashier and manager expectations.

The lesson here is that usability is not secondary to system correctness. In business software, interface clarity contributes directly to operational quality. A cashier who cannot clearly see the cart is more likely to make mistakes. A manager who cannot clearly read forecast charts is less likely to use the forecasting insight meaningfully. Therefore, the usability refinements made during the project are part of the research contribution.

## 6.6 Architectural Discussion
The final system demonstrates clear separation between operational logic and predictive logic. ASP.NET Core handles business workflows and persistence, while FastAPI handles the prediction service. MongoDB stores both operational and analytical records without unnecessary rigidity. Cloudinary handles media assets externally, showing awareness of deployment-oriented concerns. These decisions collectively indicate a higher level of architectural maturity than is typical in smaller academic systems.

Another important outcome is that forecasting was not added as an isolated visual page. Instead, it was integrated through services, DTOs, stored documents, auto-run settings, and UI interactions. This means the system is ready for future forecasting improvements without structural rework.

## 6.7 Limitations
Although the project is functionally complete as a research prototype and operational demo, some limitations remain. The current implementation uses a single-store forecasting assumption even though the architecture is prepared for multi-store expansion. The forecasting evaluation in this thesis focuses on system integration rather than on large-scale comparative model benchmarking. Automatic scheduling is daily and configuration driven but not yet integrated with a full external job management framework such as Hangfire or Quartz. Finally, the thesis does not include a controlled user study with measured usability metrics.

### Table 6. Research Limitations and Improvement Directions
| Limitation | Improvement Direction |
| --- | --- |
| Single-store forecasting assumption | Extend to real multi-store retail structures |
| Integration-focused evaluation | Add MAE, RMSE, MAPE, and benchmark comparisons |
| No external scheduler framework | Add Hangfire or Quartz for enterprise-grade scheduling |
| Limited user-study evidence | Conduct usability testing with real cashier and manager users |
| Basic reorder rule | Add supplier lead time and more advanced replenishment policies |

## 6.8 Overall Discussion
The final system demonstrates that a modern retail POS platform can be designed as both a usable business system and a research-ready analytical environment. The application shows clear evidence of software engineering maturity through modularity, role governance, cloud persistence, service-based forecasting integration, responsive UI design, and operational automation. These characteristics make the project strong not only as a coursework artifact but also as a base for future publishable research extensions.

---

# Chapter 7: Conclusion and Future Work

## 7.1 Conclusion
This thesis presented the design and development of a modern Point of Sale web application with forecast-ready architecture for retail demand prediction. The system integrates secure authentication, role-based access control, POS billing, inventory and purchase management, customer and supplier maintenance, reporting, loyalty-aware checkout, Cloudinary-based product imaging, and a forecasting workflow built around ASP.NET Core, MongoDB Atlas, FastAPI, and XGBoost. The main contribution of the study is the creation of a realistic retail platform that already supports daily operations while also establishing the data, architecture, and workflow foundation required for machine learning driven demand forecasting.

The work demonstrates that a final-year project can move beyond isolated CRUD development and instead combine enterprise architecture, operational workflow design, cloud persistence, and predictive integration readiness in one coherent system. Through this approach, the project provides both a practical software solution and a credible academic research artifact.

## 7.2 Future Work
Future work can extend the forecasting module through rigorous accuracy experiments using alternative models such as LightGBM, Prophet, ARIMA, and LSTM-based methods. Multi-store support can be introduced by extending the operational data model and forecast mappings. Forecast-driven procurement workflows can also be expanded by incorporating supplier lead times, order batching logic, and automated alerting. On the application side, future enhancements may include barcode-scanner optimization, customer-facing digital receipts, mobile dashboard variants, and integration with cloud scheduling or message-queue infrastructure.

Further work could also include controlled usability studies involving real cashiers and managers. Such work would help quantify whether the modal-based billing flow, chart-first forecasting layout, and compact operational interface improve efficiency and satisfaction. These studies would add valuable empirical evidence to complement the implementation-based findings of the present thesis.

---

# References

[1] T. Chen and C. Guestrin, "XGBoost: A Scalable Tree Boosting System," in *Proceedings of the 22nd ACM SIGKDD International Conference on Knowledge Discovery and Data Mining*, San Francisco, CA, USA, 2016, pp. 785-794.  
[2] R. J. Hyndman and G. Athanasopoulos, *Forecasting: Principles and Practice*, 3rd ed. Melbourne, Australia: OTexts, 2021. [Online]. Available: https://otexts.com/fpp3/  
[3] Kaggle, "Store Item Demand Forecasting Challenge," [Online]. Available: https://www.kaggle.com/competitions/demand-forecasting-kernels-only. Accessed: Mar. 21, 2026.  
[4] Microsoft, "Overview of ASP.NET Core MVC," Microsoft Learn, [Online]. Available: https://learn.microsoft.com/en-us/aspnet/core/mvc/overview?view=aspnetcore-9.0. Accessed: Mar. 21, 2026.  
[5] MongoDB, "MongoDB C#/.NET Driver Documentation," [Online]. Available: https://www.mongodb.com/docs/drivers/csharp/current/. Accessed: Mar. 21, 2026.  
[6] S. Ramirez, "FastAPI Documentation," [Online]. Available: https://fastapi.tiangolo.com/. Accessed: Mar. 21, 2026.  
[7] Bootstrap Team, "Get Started with Bootstrap," [Online]. Available: https://getbootstrap.com/docs/5.3/getting-started/introduction/. Accessed: Mar. 21, 2026.  
[8] Chart.js Contributors, "Chart.js Documentation," [Online]. Available: https://www.chartjs.org/docs/latest/. Accessed: Mar. 21, 2026.  
[9] D. F. Pyke, E. A. Silver, and R. Peterson, *Inventory Management and Production Planning and Scheduling*, 3rd ed. New York, NY, USA: Wiley, 1998.  
[10] A. Geron, *Hands-On Machine Learning with Scikit-Learn, Keras, and TensorFlow: Concepts, Tools, and Techniques to Build Intelligent Systems*, 3rd ed. Sebastopol, CA, USA: O'Reilly Media, 2022.  
[11] Cloudinary, ".NET SDK - .NET Upload + Image, Video Transformations," [Online]. Available: https://cloudinary.com/documentation/dotnet_integration. Accessed: Mar. 21, 2026.  
[12] M. Fowler, *Patterns of Enterprise Application Architecture*. Boston, MA, USA: Addison-Wesley, 2002.

---

# Appendices

## Appendix A: Implemented Module Inventory
The completed project includes the following operational modules: login and authentication, dashboard, POS billing, products, categories, inventory, purchases and GRN, customers, suppliers, sales history, reports, forecasting, users, roles, and form permissions. Each module is integrated through the same application shell and follows the same service-oriented backend structure.

## Appendix B: Forecasting Workflow Note
The forecasting workflow begins by aggregating completed sales into daily product histories. These histories are then transformed into the feature layout expected by the trained XGBoost model. The model predicts log-transformed demand, which is converted back into unit-scale demand through `expm1`. The resulting next-day and next-7-day outputs are used to derive reorder quantities, reorder status, slow-moving flags, and dashboard visualizations.

## Appendix C: Sample Configuration Areas
The system includes configuration areas for MongoDB connectivity, forecasting API connectivity, scheduling behavior, loyalty rules, and Cloudinary media upload settings. Sensitive values such as database credentials and cloud media secrets should be stored in environment variables or secure secret stores rather than in tracked configuration files.

## Appendix D: Seeded Roles and Operational Users
The implementation supports seeded roles such as administrator, manager, and cashier. These roles are paired with form-level permissions so that demonstration accounts can represent realistic operational separation during evaluation and presentation.

## Appendix E: Diagram and Figure Note
All thesis diagrams were regenerated as clean static report figures and stored in the `Report/images/` folder. The draw.io source references used for preparing those report figures are listed separately in `Report/Diagram References.md`.
