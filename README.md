# 🚀 TeamFlow (version 0.0.1)

> Smart Team Scheduling & Absence Management System

TeamFlow is a backend-first scheduling system designed to help teams manage availability, absences, and workload visibility in a structured and scalable way.
It simulates a lightweight SaaS product similar to tools like BambooHR / Personio / Factorial (simplified version).

---

# 🎯 Project Goal

The goal of TeamFlow is not just to build a CRUD application, but to demonstrate:

- Real-world scheduling business logic
- Clean backend architecture with ASP.NET Core
- Integration with external services (Google Calendar)
- Scalable system design thinking

---

# 🧱 Tech Stack

## Backend
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- PostgreSQL
- RESTful API architecture

## Frontend (planned / optional phase)
- React + TypeScript
- TailwindCSS
- FullCalendar

## Infrastructure (planned)
- Docker
- Redis (caching layer)
- Cloud deployment (Azure / Render / Railway)

## Authentication
- Google OAuth 2.0

---

# 🧠 Core Features

## 👥 Employee Management
- Create and manage employees
- Basic team assignment
- Employee profile data

## 📅 Absence Management
- Create absences (vacation, sick leave, etc.)
- Full-day / partial-day support
- Recurring absence support (planned)

## 🔄 Google Calendar Sync
- Sync absences with Google Calendar
- Import external events
- Keep system and calendar aligned

## 📊 Availability Engine
- Calculate team availability by date
- Detect overlapping absences
- Identify low-capacity days

## ⚠️ Conflict Detection
- Flag overbooked or understaffed days
- Highlight scheduling risks

---

# 🏗️ Architecture

SmartScheduling.Api/
│
├── Controllers/
├── Services/
├── Domain/
├── Infrastructure/
├── DTOs/
├── Data/

---

# 🗄️ Data Model (Simplified)

## Employee
- Id
- Name
- Email
- Team

## Absence
- Id
- EmployeeId
- StartDate
- EndDate
- IsAllDay
- Type

---

# 🚀 Getting Started

## 1. Clone repository

git clone https://github.com/your-username/team-flow.git
cd team-flow

---

## 2. Backend setup

cd SmartScheduling.Api
dotnet restore
dotnet run

---

## 3. Database

Connection string in appsettings.json:

"DefaultConnection": "Host=localhost;Database=teamflow;Username=postgres;Password=yourpassword"

Run migrations:

dotnet ef database update

---

## 4. Frontend

cd smart-scheduling-web
npm install
npm run dev

---

# 🔑 API Endpoints

## Employees
GET /api/employees
POST /api/employees

## Absences
GET /api/absences
POST /api/absences
DELETE /api/absences/{id}

---

# 📈 Future Improvements

- Real-time dashboard
- Advanced scheduling engine
- Team capacity heatmap
- Role-based access control
- Email notifications
- Drag-and-drop calendar UI

---

# 🧪 Purpose

This project demonstrates:

- Backend architecture skills
- Business logic complexity handling
- SaaS-style system design
- API-first development
- Third-party integrations (Google Calendar)

---

# 📌 Status

Early MVP stage 🚧
