#

## About the Project

# ImtahanApp – Exam Management System

ImtahanApp is an exam management system developed using ASP.NET Core. The application allows users to manage courses, students, and exam records through a web interface and RESTful API.

The project was developed to practice backend development, database operations, authentication, and CRUD functionality using ASP.NET Core.

## Technologies Used

- C#
- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- RESTful API
- Swagger / OpenAPI
- HTML
- CSS
- Bootstrap
- Git & GitHub

## Features

### Authentication

- Login page
- Session-based authentication
- Protected application pages

### Course Management

- Add new courses
- View course list
- Edit course information
- Delete courses

### Student Management

- Add new students
- View student list
- Edit student information
- Delete students

### Exam Management

- Create exam records
- View exam results
- Update exam grades
- Delete exam records
- Prevent duplicate exams for the same student, course, and date

### Dashboard

- Overview of total courses
- Overview of total students
- Management panel

### RESTful API

- GET – Retrieve data
- POST – Create new records
- PUT – Update existing records
- DELETE – Remove records
- Swagger documentation

## Database Structure

The application uses three main entities:

- **Dersler** – Courses
- **Sagirdler** – Students
- **Imtahanlar** – Exams

Exam records are connected to courses and students through foreign keys.

## Installation and Setup

1. Clone the repository:

   ```bash
   git clone YOUR_GITHUB_REPOSITORY_URL
   ```

2. Open the project in Visual Studio.

3. Configure your database connection using your local configuration or User Secrets.

4. Apply Entity Framework Core migrations if required:

   ```bash
   dotnet ef database update
   ```

5. Run the application:

   ```bash
   dotnet run
   ```

## Future Improvements

- Search and filtering functionality
- Pagination
- Role-based authorization
- Improved validation and error handling
- Unit and integration testing

## Author

Developed as a personal backend development project.
