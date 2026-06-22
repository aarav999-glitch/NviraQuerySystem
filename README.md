# NaviraQuerySystem

## Overview

NaviraQuerySystem is a financial query platform that allows users to retrieve trading and client information using natural language queries. The system converts user requests into database operations and returns results through a web-based dashboard.

## Epic Objective

The objective of this Epic was to build a proof-of-concept application that:

* Accepts natural language financial queries
* Detects user intent
* Extracts client information
* Retrieves data from SQL Server using stored procedures
* Displays results through an interactive dashboard
* Provides API testing through Swagger

## Technologies Used

* ASP.NET Core Web API
* C#
* SQL Server
* Stored Procedures
* HTML, CSS, JavaScript
* Node.js
* Docker
* Git & GitHub

## Features

* Client PnL Lookup
* Position Lookup
* Trade Count Lookup
* Margin Status Lookup
* Ledger Balance Lookup
* Query History Tracking
* Activity Monitoring Dashboard
* Swagger API Documentation

## Business Use Cases

This solution can be used in trading firms, brokerage platforms, wealth management systems, and financial reporting applications where business users need quick access to client data without writing SQL queries.

## Running the Project

Clone the repository:

```bash
git clone <repository-url>
cd NaviraQuerySystem
```

Start Backend:

```bash
dotnet run
```

Start Frontend (new terminal):

```bash
cd NaviraAI-Frontend
node server.js
```

Access:

* Frontend: http://localhost:3000
* Swagger: http://localhost:5183/swagger

## Author

Aarav Goel

Developed as part of an internship project demonstrating full-stack development, database integration, API development, and natural language query processing.
