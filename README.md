# 🗓️ CalID – Scheduling & Identity Automation Platform

CalID is a **full-stack scheduling application** inspired by Cal.com, built using **ASP.NET Core Web API** and **Razor Pages**.  
It allows users to create meeting types, generate booking links, and let visitors book meetings based on real-time availability.

This project demonstrates **backend API development, authentication, database design, and frontend integration** using the .NET ecosystem.

---

## 🚀 Features

### 🔐 User Management
- User registration and login
- Secure authentication using **JWT**
- User profile with timezone, links, and role support

### 📅 Meeting Types
- Create multiple meeting types
- Configurable duration and buffer time
- Optional agenda/notes from visitors

### 🕒 Booking System
- Automatic availability validation
- Prevents double booking
- Auto-generates video meeting links
- Stores booking history

### 🔗 Cal ID Links
- Unique Cal ID per user
- Shareable booking links

### 📧 Notifications (Mock)
- Booking confirmation system
- Notification logging

### 🧑‍💼 Admin / Management
- View all bookings
- Export booking data (CSV-ready backend)

---

## 🏗️ Tech Stack

**Backend**
- C#  
- ASP.NET Core Web API  
- Entity Framework Core  
- SQL Server  
- JWT Authentication  

**Frontend**
- ASP.NET Core Razor Pages  
- HttpClient for API communication  

**Tools**
- Visual Studio 2022  
- Swagger (API testing)  
- NuGet Package Manager  

---

## ⚙️ Setup Instructions (Step-by-Step)

### 1️⃣ Prerequisites
Make sure you have:
- Visual Studio 2022  
- .NET 7 or .NET 8 SDK  
- SQL Server / SQL Server Express  

### 2️⃣ Clone the Repository
```bash
git clone https://github.com/your-username/CalID.git
