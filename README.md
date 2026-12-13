<div align="center">

# Task Management API

Manage tasks from a browser or through a REST API.

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Minimal_APIs-2563EB?style=flat-square)
![EF Core](https://img.shields.io/badge/EF_Core-10-512BD4?style=flat-square)
![SQL Server](https://img.shields.io/badge/Database-SQL_Server-334155?style=flat-square)

[Getting started](#getting-started) · [API reference](#api-reference) · [Project layout](#project-layout)

</div>

## Overview

Task Management API is an ASP.NET Core project with **Taskly**, a browser interface served by the same application. You can create, edit, and delete tasks, set priorities and due dates, and filter tasks by completion status. Entity Framework Core stores tasks in SQL Server.

## Getting started

**Prerequisites** · .NET 10 SDK and SQL Server. The default configuration uses SQL Server LocalDB on Windows.

Run these commands from the directory containing `TaskManagementApi.slnx`.

### Set up the database

Install the EF Core CLI once if you do not already have a compatible version.

```sh
dotnet tool install --global dotnet-ef --version 10.0.15
```

Restore dependencies and apply the migrations.

```sh
dotnet restore TaskManagementApi.slnx
dotnet ef database update --project TaskManagementApi.csproj
```

The default database is `TaskManagementDb`. To use another SQL Server instance, set the `ConnectionStrings__DefaultConnection` environment variable before applying migrations and running the app.

### Start the application

```sh
dotnet run --project TaskManagementApi.csproj --launch-profile http
```

Open [localhost:5022](http://localhost:5022) to use Taskly. The app adds three sample tasks at startup if the task table is empty.

## API reference

| Method | Endpoint | Action |
| :--- | :--- | :--- |
| `GET` | `/api/tasks` | List tasks. Filter with `?isCompleted=true` or `?isCompleted=false`. |
| `GET` | `/api/tasks/{id}` | Get a task by ID. |
| `POST` | `/api/tasks` | Create a task. |
| `PUT` | `/api/tasks/{id}` | Update a task. |
| `PATCH` | `/api/tasks/{id}/complete` | Mark a task as complete. |
| `DELETE` | `/api/tasks/{id}` | Delete a task. |

### Create a task

Send the following JSON in a `POST /api/tasks` request with `Content-Type: application/json`.

```json
{
  "title": "Prepare the project demo",
  "priority": "High",
  "isCompleted": false
}
```

A successful request returns `201 Created`. Titles are required, cannot contain only whitespace, and have a 50-character limit. More examples are available in [TaskManagementApi.http](TaskManagementApi.http). Set the host in that file to `http://localhost:5022` when using the `http` launch profile.

## Project layout

| Path | Purpose |
| :--- | :--- |
| [`Program.cs`](Program.cs) | Application startup and Minimal API endpoints |
| [`Models/`](Models/) and [`Dtos/`](Dtos/) | Data models and API request and response types |
| [`Data/`](Data/) and [`Migrations/`](Migrations/) | EF Core context and database migrations |
| [`wwwroot/`](wwwroot/) | Taskly web interface |
