# NaviraQuerySystem

## AI-Powered Financial Query & Trading Intelligence Platform

### Project Overview

NaviraQuerySystem is an AI-powered financial query platform developed as part of an internship Epic assignment. The objective was to design and implement a system capable of understanding natural language user requests, classifying their intent using a Large Language Model (LLM), and retrieving relevant financial information from a SQL Server database through a secure and scalable API architecture.

The platform enables users to interact with financial and trading data using natural language instead of manually writing SQL queries, providing a more intuitive and intelligent user experience.

---

## Epic Objective

The Epic required the development of a complete end-to-end solution that included:

* Backend API development using .NET
* SQL Server database integration
* REST API architecture
* Natural language query processing
* Intent classification and routing
* Retrieval of financial data through stored procedures
* Query auditing and monitoring
* Frontend user interface
* AI/LLM integration for intelligent query understanding

---

## Solution Architecture

```text
User Query
     │
     ▼
Frontend Dashboard
     │
     ▼
ASP.NET Core Web API
     │
     ▼
Ollama (Llama 3)
Intent Classification
     │
     ▼
Intent Router
     │
     ▼
SQL Stored Procedures
     │
     ▼
SQL Server Database
     │
     ▼
Response Returned to User
```

---

## Key Features

### Natural Language Query Processing

Users can ask questions in plain English such as:

* What is the profit of CC456?
* Show holdings for CC123.
* How many trades were executed by CC456?
* Provide margin status for CC789.
* Show ledger balance for CC123.

The system automatically identifies the user's intent and retrieves the required information.

---

### AI-Powered Intent Classification

The application integrates **Ollama** with the **Llama 3** Large Language Model for intent classification.

Supported intents:

* PnL Queries
* Position Queries
* Trade Activity Queries
* Margin Status Queries
* Ledger Balance Queries

The AI layer enables the system to understand multiple variations of the same question and route requests to the appropriate database operation.

---

### Financial Data Management

The platform manages and retrieves:

* Client Profit & Loss (PnL)
* Client Positions
* Trade Activity
* Margin Status
* Ledger Balances

using SQL Server Views and Stored Procedures.

---

### Audit & Monitoring

Every query execution is logged for monitoring and traceability, including:

* User Query
* Detected Intent
* Client Code
* Returned Response
* Execution Timestamp

---

### Interactive Trading Dashboard

The frontend provides:

* Trading terminal inspired UI
* Query submission interface
* Real-time responses
* Query history tracking
* AI status monitoring
* Database status monitoring
* Activity feed and metrics dashboard

---

## Technology Stack

### Backend

* ASP.NET Core Web API (.NET 10)
* C#
* REST API Architecture
* Dependency Injection
* Service-Based Architecture

### Database

* Microsoft SQL Server
* SQL Views
* Stored Procedures
* Query Optimization

### Artificial Intelligence

* Ollama
* Llama 3
* Natural Language Processing (NLP)
* Intent Classification

### Frontend

* HTML5
* CSS3
* JavaScript (ES6)

### DevOps & Tools

* Docker
* Git
* GitHub
* Visual Studio Code
* Swagger/OpenAPI

---

## Database Components

### Tables

* ClientPnL
* ClientPosition
* LedgerBalance
* MarginStatus
* TradeActivity

### Views

* vClientPnL
* vClientPosition
* vLedgerBalance
* vMarginStatus
* vTradeActivity

### Stored Procedures

* usp_AI_GetClientPnL
* usp_AI_GetClientPosition
* usp_AI_GetLedgerBalance
* usp_AI_GetMarginStatus
* usp_AI_GetTradeCount

---

## Running the Project

### Prerequisites

* .NET SDK 10
* SQL Server
* Node.js
* Docker
* Ollama
* Llama 3 Model

---

### 1. Clone Repository

```bash
git clone https://github.com/aarav999-glitch/NviraQuerySystem.git
cd NviraQuerySystem
```

### 2. Setup Database

Execute:

```sql
Database/setup.sql
```

This script will:

* Create database objects
* Create tables
* Create views
* Create stored procedures
* Insert sample financial data

---

### 3. Start Ollama

```bash
ollama run llama3
```

---

### 4. Run Backend

```bash
dotnet run
```

---

### 5. Run Frontend

Open a new terminal:

```bash
cd NaviraAI-Frontend
node server.js
```

---

## Sample Test Queries

```text
Show pnl for CC456
```

```text
What is the profit of CC456?
```

```text
Show holdings for CC123
```

```text
How many trades has CC456 executed?
```

```text
Provide margin status for CC789
```

```text
Display ledger balance for CC123
```

---

## Project Outcome

The project successfully delivers an AI-enabled financial query platform that combines modern backend development, SQL Server database technologies, RESTful APIs, and Large Language Models to provide intelligent access to financial information through natural language interactions.

The solution demonstrates practical implementation of AI-assisted intent classification, database integration, API development, and full-stack application design in a real-world financial services use case.
