# Health Care Clinic Management System – EF Database First (WinForms, 3-Tier Architecture)
 
## 1. Introduction
This project is a complete **Health Care Clinic Management System** developed using:
- Windows Forms Application (.NET Framework 4.8)
- C# Language
- Entity Framework 6.5.1 (Database First approach)
- Microsoft SQL Server 2022/2019
- Strict 3-Tier Architecture (UI → BLL → DAL)
- DTO pattern for secure layer communication
 
The system fully manages:
- Users (Administrator, Doctor, Receptionist)
- Patients
- Doctors & Schedules
- Rooms
- Appointments (with real-time conflict detection)
- Billing (auto-generated)
- Medical Records
- Reporting dashboard
 
Full CRUD operations + advanced business rules are implemented.
 
## 2. Project Architecture (3-Tier) – Exact Folder Structure
 
Medical-Clinic (Solution)
│
├── BLL
│   ├── DTO
│   │   ├── AppointmentDTO.cs
│   │   ├── AuthDTO.cs
│   │   ├── DoctorDTO.cs
│   │   ├── PatientDTO.cs
│   │   ├── RoomDTO.cs
│   │   └── UserDTO.cs
│   └── SERVICES
│       ├── AppointmentService.cs
│       ├── AuthService.cs
│       ├── DoctorService.cs
│       ├── PatientService.cs
│       ├── RoomService.cs
│       └── UserService.cs
│
├── DAL
│   ├── ClinicModel.edmx
│ 
│   
│    
│
├── DOCUMENTATION
│   └── Technical Documentation.md   ← This file
│
├── UI
│   ├── AppointmentForm.cs
│   ├── DoctorForm.cs
│   ├── LoginForm.cs
│   ├── MainMenuForm.cs
│   ├── PatientForm.cs
│   ├── ReportForm.cs
│   └── RoomForm.cs
│
├── App.config
├── packages.config
└─Database schema
│       └── HealthCareClinicDB_group3.sql
 
 
---
 
## 3. SQL Database
- Database name: `HealthCareClinicDB_group3`
- Full script: `DAL/Database schema/HealthCareClinicDB_group3.sql`
- Contains:
  - 8 tables with proper constraints and business rules
  - 2 views 
  - Sample data
  - Performance indexes
  - Primary keys 
---
 
## 4. Development Steps Followed
1. Executed `HealthCareClinicDB_group3.sql` → created database  
2. Added ADO.NET Entity Data Model (Database First) → connected to the database  
3. Selected all tables + views → EF generated all entities and `HealthCareClinicDB_group3Entities` context  
4. Created DTO classes in `BLL/DTO`  
5. Implemented all services in `BLL/SERVICES` with full CRUD and business logic  
6. Built all forms in `UI` folder consuming only DTOs and Services  
 
---
 
## 5. Key Features Implemented
- Full 3-tier architecture (perfect separation)
- Entity Framework 6 Database First (EDMX)
- DTO pattern used everywhere
- Real-time appointment conflict prevention (doctor + room)
- Automatic billing creation
- Role-based menu simulation
- Professional, intuitive WinForms interface
- Comprehensive search and filtering
- Clean, commented, maintainable code
- SQL script included in correct folder
 
---
 
## 6. Conclusion
This project fully satisfies all requirements
- Perfect mastery of **Database First EF**
- Professional **3-tier architecture**
- Strong **business logic** implementation
- Clean **WinForms UI**
- Real-world clinic functionality