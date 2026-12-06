# Student Management Portal - Emerald Institute of Technology

ASP.NET Core Web API (ADO.NET) + SQL Server + AngularJS, with JWT authentication and role-based access.
Theme: **Premium Emerald** (Deep Green `#123C35`, Emerald `#159B75`, Background `#F5F8F6`, Mint `#B5E5D2`).

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core Web API (.NET 9), **ADO.NET** (SqlConnection / SqlCommand / SqlDataReader / SqlDataAdapter + DataSet), no ORM |
| Database | SQL Server, managed with SSMS (`database/`) |
| Security | JWT bearer tokens, BCrypt password hashes, role-based authorization, secrets in `dotnet user-secrets` |
| Frontend | AngularJS 1.8 ($http, ngRoute, HTTP interceptor), JWT kept in `sessionStorage` |
| Tests | xUnit + Moq (backend), Jasmine + Karma (frontend) |
| Hosting | IIS Express locally; frontend on GitHub Pages (see `DEPLOYMENT.md`) |

## Pages and features
| Page | Who | What |
|---|---|---|
| Home / Overview | everyone | Landing page for visitors; for users: institute totals, attendance donut, students-by-department and average-marks-by-subject charts, notice board, quick links |
| My Profile | logged-in users | Student: ID card, DOB/age, register number, year, department, enrolled subjects, mentor teacher(s), marks + grades, attendance summary, weekly timetable. Teacher: details, subjects taught, mentored students. Print / Save as PDF |
| Students, Teachers | read: all roles | Search, sort, pagination, CSV export, open any full profile |
| Subjects, Examinations, Marks, Attendance, Timetable | read: all roles (Students see only their own marks/attendance/timetable) | Same table tools; Teacher/Admin can add records |
| Search (header box) | everyone | Server-side search across students, teachers and subjects (parameterized `LIKE`) |

## Forgot password
`Login -> Forgot your password?` -> enter the email -> open the link -> choose a new password.
* `POST /api/auth/forgot-password` always answers the same message, so nobody can find out which emails have accounts.
* The reset link holds a signed token (30 minutes, **single use**: it stops working as soon as the password changes) and is
  not stored in the database. It can never be used as a login token.
* **Local testing without email:** when the API runs in *Development* and no SMTP server is configured, the page shows the
  reset link on screen and the API log prints it. In any other environment the link is never shown.
* **Real email:** set an SMTP server in user-secrets (no code change):
  ```
  dotnet user-secrets set "Email:Host" "smtp.gmail.com" --project backend/StudentManagement.API
  dotnet user-secrets set "Email:Port" "587" --project backend/StudentManagement.API
  dotnet user-secrets set "Email:User" "you@gmail.com" --project backend/StudentManagement.API
  dotnet user-secrets set "Email:Password" "<app password>" --project backend/StudentManagement.API
  dotnet user-secrets set "Email:From" "you@gmail.com" --project backend/StudentManagement.API
  ```
* The link points to `Frontend:BaseUrl` (default `http://localhost:4200`; use your GitHub Pages address when deployed).

## Roles
| Role | Rights |
|---|---|
| Student | **Read only.** Marks, attendance and timetable only for themselves. |
| Teacher | **Full CRUD** on students, subjects, examinations, marks and attendance. Can read teachers but **cannot add, edit or delete Teacher accounts**. |
| Admin | Everything, including Teacher accounts, the dashboard, assignments and admin-create endpoints. |

> The assignment says "Teacher: all CRUD operations". Managing other Teachers' accounts was deliberately restricted to Admin
> (a teacher editing colleagues' records is not sensible). All other CRUD stays with Teachers.

Registration (`POST /api/auth/register`, page `#!/register`): Name, DOB, Designation (Student/Teacher), Email (login), Password.
Admin accounts cannot be self-registered.

## Run locally
1. **Database** - in SSMS run `database/schema.sql`, then `database/seed.sql` (skip the schema if your database already exists).
2. **Secrets** (JWT key + connection string, stored outside the repo):
   ```powershell
   cd backend
   .\setup-secrets.ps1
   ```
   or manually:
   ```
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=StudentsManagement_ADO;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;" --project backend/StudentManagement.API
   dotnet user-secrets set "Jwt:Key" "<random string, 32+ characters>" --project backend/StudentManagement.API
   ```
3. **API on IIS Express** - open `backend/StudentManagement.sln` in Visual Studio, choose the **IIS Express** profile, press F5.
   Swagger: `http://localhost:5018/swagger`.
4. **Frontend** (Node.js required):
   ```
   cd frontend
   npm install      # also copies Angular and Bootstrap into ./vendor
   npm start        # http://localhost:4200
   ```
   The API address is in `frontend/config.js`.
5. Register a Teacher and a Student, then log in as each.

## Tests (regression: run both before every deployment)
```
dotnet test backend/StudentManagement.sln      # xUnit + Moq
cd frontend && npm test                        # Jasmine + Karma (headless Chrome)
```

## Requirement checklist (assignment spec)
| # | Requirement | Where |
|---|---|---|
| 1 | Visual Studio, ASP.NET Core Web API (ADO.NET), SQL Server, AngularJS, IIS Express | `backend/`, `frontend/`, `launchSettings.json` (IIS Express profile) |
| 2 | Git + GitHub, push/pull | `.gitignore`, `.github/workflows/` (CI + Pages) |
| 3 | ADO.NET: SqlConnection, SqlCommand, SqlDataReader, SqlDataAdapter; no ORM; connection string via configuration; DAL/Repository | `Repositories/*` (readers), `PortalRepository.GetOverviewAsync` (SqlDataAdapter + DataSet), `Data/SqlConnectionFactory` |
| 4 | Unit testing: xUnit + Moq, AAA; Jasmine + Karma, `$httpBackend` | `backend/StudentManagement.Tests`, `frontend/tests` |
| 5 | Backend: at least 5 tests (valid input, null/invalid, SqlException) | Controller, service, auth, middleware, validation and role tests (100+) |
| 5 | Frontend: 2+ controllers/services; success, error, role-based UI | Student/Teacher/Subject controllers, services, interceptor, Profile, Home, Search specs |
| 6 | Deploy locally on IIS Express | IIS Express launch profile |
| 7 | MVC / Web API, SSMS, DB design (ER, normalization, joins), ADO.NET concepts, unit & regression testing, OOP | this README, `database/ER-diagram.md` |
| 8 | JWT, role-based authorization (Student read, Teacher CRUD), hashed passwords | `AuthController`, `TokenService`, per-action `[Authorize(Roles=...)]`, BCrypt |
| 9 | Registration: Name, DOB, Designation, Email, Password (plus forgot / reset / change password) | `POST /api/auth/register`, Register page, Forgot password pages |
| 10 | CRUD | Student, Teacher, Subject, Examination, Marks, Attendance |
| 11 | AngularJS `$http`, JWT via interceptor, role-based UI | `auth.interceptor.js`, `ng-if="vm.canModify()"` views |
| 12 | Backend and frontend test summary | Tests section above |

## Architecture (MVC / Web API + OOP)
- **Model** - `Models/` entities and `DTO/` request/response objects (validation attributes).
- **Controller** - `Controllers/` handle HTTP, authorization and status codes only.
- **Service** - `Services/` business rules (hashing, registration, profile assembly, search term rules).
- **Repository / DAL** - `Repositories/` contain all ADO.NET code with parameterized SQL (prevents SQL injection).
- OOP: *encapsulation* (DTOs), *abstraction* (`I...Service` / `I...Repository`), *dependency injection* (`Program.cs`),
  *single responsibility* per layer.
- RESTful Web API: nouns as routes, HTTP verbs for CRUD, JSON, proper status codes (201, 403, 404, 409...).

## ADO.NET quick reference
- `SqlConnection` opens the connection; `SqlCommand` runs queries; `SqlDataReader` is a forward-only, read-only stream.
- `SqlDataAdapter` + `DataSet` = disconnected access (used for the overview dashboard: five result sets in one round trip).
- Parameterized queries only (`@Term`, `@Id` ...), and LIKE wildcards typed by users are escaped.
