# Project: StudentManagement (Emerald Institute of Technology portal)
- backend/StudentManagement.API: ASP.NET Core Web API (.NET 9), ADO.NET only (no EF), Controller -> Service -> Repository.
- backend/StudentManagement.Tests: xUnit + Moq (AAA pattern, mock services/repositories, never a real DB).
- frontend: AngularJS 1.8 + Jasmine/Karma ($httpBackend). Theme: Premium Emerald (#123C35, #159B75, #F5F8F6, #B5E5D2).
- Roles: Student = read only (own marks/attendance/timetable); Teacher = full CRUD on students, subjects, exams, marks, attendance;
  Admin = everything, and ONLY Admin can add/edit/delete Teacher accounts.
- ASP.NET gotcha: several [Authorize(Roles=...)] attributes are ANDed. Class level holds only Policy="PasswordChanged"; roles are set per action.
- Secrets (JWT key, connection string) live in dotnet user-secrets / environment variables, never in appsettings.json. The JWT is kept in sessionStorage.
- Always use parameterized SQL and BCrypt for passwords. Build and run all tests after each change; do not rename public APIs.
