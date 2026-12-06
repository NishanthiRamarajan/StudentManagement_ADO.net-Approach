# Deploying to GitHub

## What GitHub can and cannot host
* **GitHub Pages hosts only static files**, so it serves the AngularJS frontend.
* The **.NET Web API and SQL Server cannot run on GitHub Pages.** The deployed website therefore needs an API that is
  reachable over **HTTPS** (Azure App Service + Azure SQL, or any other host). The Pages site simply calls that API.

## 1. Push the code
Run these in the folder that contains `backend`, `frontend` and `database`:
```
git init                      # skip if this folder is already a repository
git add .
git status                    # check: no node_modules, no secrets.json, no appsettings with keys
git commit -m "Student Management Portal"
git branch -M main
git remote add origin https://github.com/<your-user>/<your-repo>.git
git push -u origin main
```
The JWT key and connection string are in **user-secrets**, which live in your Windows profile, not in the repository.
If an old `.git` folder exists inside `backend/StudentManagement.API`, delete it first (the repository must start at the top folder).

## 2. Turn on the website
1. Repository **Settings -> Pages -> Source: GitHub Actions**.
2. **Settings -> Secrets and variables -> Actions -> Variables -> New repository variable**:
   `API_BASE_URL` = `https://<your-api-host>/api`
3. Push any change under `frontend/` (or run the *Deploy frontend to GitHub Pages* workflow). The site appears at
   `https://<your-user>.github.io/<your-repo>/`.

The *CI* workflow runs `dotnet test` and `npm test` on every push.

## 3. Host the API
Whatever host you use, set these as **environment variables / app settings** (not in files):

| Setting | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | connection string of your hosted SQL Server / Azure SQL |
| `Jwt__Key` | a random string of 32+ characters |
| `Cors__AllowedOrigins__2` | `https://<your-user>.github.io` (origin only: no path, no trailing slash) |
| `Frontend__BaseUrl` | `https://<your-user>.github.io/<your-repo>` (used inside password reset links) |
| `Email__Host`, `Email__Port`, `Email__User`, `Email__Password`, `Email__From` | SMTP server for password reset emails (without it, reset emails are not sent in production) |

Run `database/schema.sql` on that database once. Azure App Service example: Create Web App (.NET 9) -> Configuration ->
add the three settings -> deploy from Visual Studio (Publish) or GitHub Actions.

## Demo without a hosted API (your own computer only)
The Pages site can talk to the API running on **your** machine, but only in **your** browser:
1. Run the API on IIS Express with HTTPS (`https://localhost:44318`) and trust the development certificate.
2. Set the repository variable `API_BASE_URL` = `https://localhost:44318/api`.
3. Allow the Pages origin: `dotnet user-secrets set "Cors:AllowedOrigins:3" "https://<your-user>.github.io" --project backend/StudentManagement.API`
4. Chrome may ask permission to "access devices on your local network" - allow it.

Nobody else can use that deployment, so use a hosted API for a real submission.
