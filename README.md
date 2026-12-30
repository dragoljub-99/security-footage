# SecurityFootage

Cloud-based backend API for managing access to security footage stored in Azure Blob Storage.

**Project status:** In active development.

## Download and run

The project requires the .NET 10 SDK, a SQL Server database and configured Azure resources. Complete setup instructions will be added as development progresses.

## Test the API

The current API exposes the following endpoints:

* `GET /health` — check API availability.
* `POST /footageaccess/retrieve` — submit a footage access request.
* `GET /footageaccess/{requestId}` — check request status and retrieve the download URL when available.

Requests can be tested through Swagger in the development environment or Postman.

## What this project demonstrates

This project is being developed as a backend portfolio project to demonstrate REST API design, location-based access control, asynchronous request processing, audit logging, Azure service integration and CI/CD with GitHub Actions.

## About the project

SecurityFootage evaluates user access permissions for a requested location and processes accepted requests in the background. Azure Functions generates time-limited, read-only SAS URLs for downloading footage from Azure Blob Storage.

The solution separates the API, domain logic, persistence, Azure Functions and storage integration.

**Technologies:** .NET 10, ASP.NET Core, Entity Framework Core, SQL Server, Azure App Service, Azure Functions, Azure Blob Storage, GitHub Actions and Swagger.
