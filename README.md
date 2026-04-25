#  CampusConnect — Smart Student Planner & Resource Hub

**Student:** Sudhish Chitturi  
**Course:** Tech For Mobile Apps  
**Framework:** .NET MAUI | **Language:** C# | **Database:** SQLite  

---

##  Project Overview

CampusConnect is a cross-platform mobile application built for college students who struggle to manage assignments, deadlines, and academic tasks across multiple apps. It brings everything into **one clean, offline-first mobile app** built with .NET MAUI.

---

## Problem Statement

College students use 4–5 different apps to manage their academic life — email, notes, reminders, calendars, and learning platforms. This fragmentation causes missed deadlines and unnecessary stress. CampusConnect solves this by combining task management, deadline tracking, and scheduling into a single mobile application that works **completely offline**.

---

## Features

| Feature | Status |
|---|---|
| User Registration with validation | ✅ |
| User Login with credential checking | ✅ |
| Dashboard — view all upcoming tasks | ✅ |
| Add Task — Create assignments (CRUD) | ✅ |
| Edit Task — Update assignments (CRUD) | ✅ |
| Delete Task — Remove assignments (CRUD) | ✅ |
| Calendar View — tasks by selected date | ✅ |
| Course-based task organization | ✅ |
| Mark tasks as complete (checkbox) | ✅ |
| Push Notifications toggle | ✅ |
| Dark / Light theme toggle | ✅ |
| SQLite offline local database | ✅ |
| Clear all data option | ✅ |

---

## Technology Stack

| Technology | Purpose |
|---|---|
| .NET MAUI | Cross-platform mobile framework |
| C# | Programming language |
| XAML | UI design and layout |
| SQLite (sqlite-net-pcl) | Local offline database |
| MVVM Architecture | App structure pattern |
| Shell Navigation | Tab bar and route navigation |
| MAUI Preferences API | Local user settings storage |
| Visual Studio 2022 | Development environment |
| GitHub | Version control |

---

##  NuGet Packages

| Package | Version | Purpose |
|---|---|---|
| sqlite-net-pcl | 1.9.172 | SQLite ORM for .NET MAUI — simple async CRUD operations |
| SQLitePCLRaw.bundle_green | 2.1.8 | Native SQLite bindings required by sqlite-net-pcl on Android |

---

##  Project Structure

```
CampusConnect/
├── Models/
│   └── TaskItem.cs                  ← SQLite data model
├── Views/
│   ├── LoginPage.xaml / .cs         ← Login screen
│   ├── RegisterPage.xaml / .cs      ← Account registration
│   ├── DashboardPage.xaml / .cs     ← Main task list
│   ├── AddTaskPage.xaml / .cs       ← Add new task
│   ├── EditTaskPage.xaml / .cs      ← Edit or delete task
│   ├── CalendarPage.xaml / .cs      ← View tasks by date
│   └── SettingsPage.xaml / .cs      ← Theme, notifications, account
├── Services/
│   └── DatabaseService.cs           ← All SQLite CRUD operations
├── ViewModels/
│   └── BaseViewModel.cs             ← MVVM base class
├── Resources/
│   └── Styles/
│       ├── Colors.xaml              ← App color palette
│       └── Styles.xaml              ← Global UI styles
├── App.xaml / App.xaml.cs           ← App entry point
├── AppShell.xaml / AppShell.xaml.cs ← Navigation & tab bar
└── MauiProgram.cs                   ← Startup & dependency injection
```

---

##  How to Build and Run

### Requirements
- **Visual Studio 2022** (version 17.3 or later)
- **.NET 8.0 SDK**
- **.NET MAUI workload** installed
- **Android Emulator** or physical Android device

### Steps

**1. Clone the repository**
```
git clone https://github.com/YOUR_USERNAME/CampusConnect.git
```

**2. Open in Visual Studio 2022**
```
Open CampusConnect.sln
```

**3. Install NuGet Packages**

Right-click project → Manage NuGet Packages → Browse → install:
- `sqlite-net-pcl`
- `SQLitePCLRaw.bundle_green`

**4. Select target platform**

In the toolbar, select **Android Emulator** or your connected device.

**5. Run the app**
```
Press F5 or click the Run button
```

---

##  App Screens

| Screen | Description |
|---|---|
| Login | Email and password login with register link |
| Register | Create account with name, email, password |
| Dashboard | All tasks sorted by due date with checkboxes |
| Add Task | Form to create new assignment |
| Edit Task | Update or delete existing assignment |
| Calendar | Pick any date and see tasks for that day |
| Settings | Dark mode, notifications, account info, clear data |

---

##  Database

The app uses **SQLite** via `sqlite-net-pcl`. The database file `campusconnect.db3` is created **automatically on first launch** inside the app's local data directory. No internet connection or manual setup is required.

**TaskItem Table Schema:**

| Column | Type | Description |
|---|---|---|
| Id | INTEGER | Primary key, auto-increment |
| Title | TEXT | Task title (required) |
| Description | TEXT | Optional task details |
| DueDate | DATETIME | When the task is due |
| CourseName | TEXT | Course the task belongs to |
| IsCompleted | INTEGER | 0 = incomplete, 1 = complete |

---

##  Architecture

The app follows the **MVVM (Model-View-ViewModel)** architecture pattern:

- **Models** — Data classes (TaskItem)
- **Views** — XAML pages and code-behind
- **Services** — Database logic separated from UI
- **ViewModels** — Base class for future ViewModel expansion
- **Shell Navigation** — Centralized routing via AppShell

---

##  Known Limitations

- User authentication is stored locally using MAUI Preferences (not a server)
- Push notifications show a count of upcoming tasks but do not use OS-level scheduled notifications
- App targets Android primarily; iOS and Windows builds may require additional platform-specific configuration

---

##  Author

**Sudhish Chitturi**  
Tech For mobile apps — Final Project  
April 2026

