# Platform Demo - Technical Assessment

## Task Description

**Objective:** Share a link to a new GitHub repository with recruiting@logicimtech.com.

### Repository Requirements
- **Repository name:** platform_demo_024
- Contains a single .NET solution and a readme.md file

### Solution Requirements

**Solution Name:** PlatformDemo

The solution contains 2 projects:

#### 1. .NET 8 Class Library (PlatformDemo.Data)
- Entity Framework DbContext using LocalDB
- **ServicePlan** entity: ServicePlanId, DateOfPurchase
- **Timesheet** entity: TimesheetId, ServicePlanId (FK), DateTimeStart, DateTimeEnd, Description
- Relationship: A service plan can have 0 or more timesheets

#### 2. ASP.NET Core 8 Web App (PlatformDemo.Web)
- References the class library
- Displays list of service plans with date of purchase and timesheet count
- Each service plan shows on a single line (even with 0 timesheets)
- Seed data: 10-15 service plans with 0-5 timesheets each

---

## How to Run

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022
- SQL Server LocalDB

### Steps

1. Clone the repository
2. Open `PlatformDemo.sln` in Visual Studio 2022
3. Press F5 to run
4. The database will be automatically created and seeded

---

## Custom Additions

### Visual Enhancements
- Dashboard Summary Cards
- Bootstrap Icons
- Responsive Design
- Color-coded Status Indicators

### Functional Enhancements
- Hours Calculation per Service Plan
- Detail View with Timesheet Breakdown
- Professional ID Formatting (SP-0001, TS-0001)

### Code Quality
- Comprehensive XML Comments
- Design Decisions Documented
- SOLID Principles Applied

---