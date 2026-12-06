# Training Center Management API

A RESTful backend for managing a training center: students, trainers,
courses, enrollments, attendance and payments, secured with JWT.

## Tech Stack
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core (Code First, Migrations)
- SQL Server (LocalDB)
- JWT Authentication and Role-based Authorization

## Features
- CRUD for Students, Trainers, Courses, Attendance
- Enrollments with business rules:
  - No duplicate enrollment in the same course
  - Limited seats per course
- Payments: cannot exceed the course price, remaining balance calculation
- Attendance: one record per enrollment per day
- Validation using Data Annotations and DTOs
- Register and Login with hashed passwords
- Roles: Admin (create/update/delete) and Student (read, enroll)

## Database Relationships
- Trainer 1 → N Courses
- Student N ↔ N Courses (via Enrollment)
- Enrollment 1 → N Attendances
- Enrollment 1 → N Payments

## How to Run
1. Clone the repository
2. Update the connection string in `appsettings.json` if needed
3. Run `Update-Database` in Package Manager Console
4. Run the project and open `/openapi/v1.json`
   or use the `.http` file to test the endpoints

## Main Endpoints
| Method | Endpoint | Access |
|---|---|---|
| POST | /api/Auth/register | Public |
| POST | /api/Auth/login | Public |
| GET | /api/Courses | Authenticated |
| POST | /api/Enrollments | Authenticated |
| POST/PUT/DELETE | /api/Trainers, /api/Courses | Admin |

## Author
Doaa Rababah - linkedin.com/in/doaa-rababah
