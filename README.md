# Ayfa Care – online doctor booking

[![CI](https://github.com/BroadSpec/AyfaCare/actions/workflows/ci.yml/badge.svg)](https://github.com/BroadSpec/AyfaCare/actions/workflows/ci.yml)

AyfaCare is a web application that lets patients find a healthcare practitioner, see their open time slots and
request an appointment online. Doctors publish their own availability and accept or decline requests, and
practice managers get a dashboard of activity across the platform.

It started as a university group project and has since been refactored into a cleaner, more secure,
tested codebase (see [Project history](#project-history)).

<!-- TODO: add docs/screenshots/home.png, then uncomment:
![Home page](docs/screenshots/home.png)
-->

## Features

**Patients**
- Register and sign in to a patient portal with a personal dashboard (next appointment and recent activity)
- Browse doctors and filter by specialisation, name, hospital or area
- View a doctor's profile and upcoming open slots
- Request an appointment and give a reason for the visit
- Track appointments (Pending / Accepted / Declined / Cancelled) and cancel them

**Doctors**
- Doctor portal overview: today's appointments, requests to review, upcoming schedule and next patient
- Register a practice with an optional profile photo
- Add, edit and delete availability, with overlap detection
- Accept or decline appointment requests; declining frees the slot again
- Optional email notification to the patient (SMTP, off by default)

**Management**
- Dashboard with patient, doctor and appointment totals
- Searchable, sortable table of the latest bookings

## Tech stack

| Layer | Technology |
| --- | --- |
| Web front end | ASP.NET Web Forms (.NET Framework 4.7.2), Bootstrap 5, Bootstrap Icons, jQuery, DataTables |
| Domain library | C# class library (`AyfaCare.Core`) targeting .NET Framework 4.7.2 and .NET 8 |
| Data | SQL Server / LocalDB with ADO.NET (parameterised queries, repository classes) |
| Tests | xUnit (78 tests) |
| CI | GitHub Actions: unit tests on Linux, full solution build on Windows |

## Architecture

```
AyfaCare.sln
├── src/
│   ├── AyfaCare.Core/          Domain model and rules, no web or database code
│   │   ├── Models/             Patient, Doctor, TimeSlot, Appointment (+ status rules)
│   │   ├── Security/           PBKDF2 password hashing
│   │   └── Validation/         Email, phone, password and date checks
│   └── AyfaCare.Web/           ASP.NET Web Forms site
│       ├── Data/               Repositories: all SQL lives here
│       ├── Infrastructure/     DB access, role-based base pages, uploads, email
│       ├── Site.Master         Public site layout (home, doctor directory)
│       ├── Auth.Master         Split-screen sign-in / registration layout
│       ├── Portal.Master       Sidebar layout for the patient, doctor and management portals
│       └── *.aspx              Pages
├── tests/AyfaCare.Core.Tests/  Unit tests for the domain library
└── database/                   Schema and demo seed scripts
```

Pages never talk to the database directly. They call repositories in `Data/`, which use the
domain types from `AyfaCare.Core`. Business rules, such as "a slot can only be booked once" and
"only a pending appointment can be accepted", live in the domain library, where they are unit tested.

### Security

- Passwords are stored as salted PBKDF2-HMAC-SHA256 hashes (100,000 iterations), never in plain text
- Every SQL statement is parameterised, so no user input is concatenated into SQL
- Pages for patients, doctors and managers check the signed-in role, and doctors can only change their own slots and appointments
- A slot is booked inside a transaction, guarded by a unique index, so two patients cannot double-book it
- Uploads are limited to JPG/PNG files under 2 MB, saved under random file names in a folder that cannot run scripts
- Output is HTML-encoded, cookies are HttpOnly, and responses send basic security headers
- Secrets such as SMTP passwords go in a git-ignored `Web.secrets.config`

## Getting started

### Prerequisites
- Windows with **Visual Studio 2022** and the *ASP.NET and web development* workload
- **SQL Server LocalDB**, which is installed with Visual Studio, or SQL Server Express

### 1. Create the database
Open `database/01_schema.sql` and then `database/02_seed.sql` in Visual Studio (or SSMS / Azure Data Studio),
connect to `(localdb)\MSSQLLocalDB` and run them in that order. Or, from a terminal:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -I -i database\01_schema.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -I -i database\02_seed.sql
```

If you use SQL Server Express instead, change `Data Source` in `src/AyfaCare.Web/Web.config` to `.\SQLEXPRESS`.

### 2. Run the site
Open `AyfaCare.sln` and press **F5**. **AyfaCare.Web** is the default startup project. If Visual Studio says a class library cannot be started, right-click **AyfaCare.Web** in Solution Explorer and choose **Set as Startup Project**. Visual Studio remembers startup choices from earlier opens in the hidden `.vs` folder, so you may need to do this once.
Visual Studio builds the solution and launches the site in IIS Express.

### 3. Sign in with the demo accounts

| Role | Email / username | Password |
| --- | --- | --- |
| Patient | `lerato.khumalo@example.com` | `Demo@1234` |
| Doctor | `naledi.mokoena@example.com` | `Demo@1234` |
| Manager | `admin` (link in the footer) | `Admin@1234` |

All demo people and practices are fictional.

### Optional: email notifications
Copy `src/AyfaCare.Web/Web.secrets.config.example` to `Web.secrets.config` in the same folder and fill in your SMTP details.
For Gmail, use an [App Password](https://myaccount.google.com/apppasswords).

### Using your own photos
The design leaves room for photography (the home page hero, the sign-in panel and the patient welcome banner).
Put images in `src/AyfaCare.Web/Images/` and set them at the top of `Content/site.css`:

```css
--ac-hero-photo: url("../Images/hero.jpg");
--ac-auth-photo: url("../Images/sign-in.jpg");
--ac-patient-photo: url("../Images/patient.jpg");
```

### Running the tests
The domain library and its tests are cross-platform:

```bash
dotnet test tests/AyfaCare.Core.Tests
```

## Screenshots

<!-- TODO: run the site, save screenshots into docs/screenshots/ with these names, then remove this comment wrapper.

| Find a doctor | Book an appointment |
| --- | --- |
| ![Find a doctor](docs/screenshots/find-doctor.png) | ![Book](docs/screenshots/book.png) |

| Doctor: appointment requests | Management dashboard |
| --- | --- |
| ![Doctor appointments](docs/screenshots/doctor-appointments.png) | ![Admin dashboard](docs/screenshots/admin-dashboard.png) |
-->
_Screenshots coming soon._

## Project history

AyfaCare was built in 2025 as a group assignment at university. After graduating, I refactored it for my portfolio:

- Merged the separate class library into `AyfaCare.Core` and fixed its constructor bugs, which stopped it from compiling
- Replaced string-built SQL with parameterised queries in repository classes, closing SQL injection holes
- Replaced plain-text passwords with salted PBKDF2 hashes
- Redesigned the UI: a new teal design system, a public site, split-screen sign-in pages, and sidebar portals for patients, doctors and managers
- Fixed broken links and redirects, and removed unfinished pages and placeholder data
- Linked bookings to the signed-in patient, so patients can track and cancel their appointments
- Added transactional booking to stop double-booking, plus overlap checks for doctor slots
- Replaced the manager dashboard's hard-coded login and mock data with real sign-in and real figures
- Added database scripts with seed data, unit tests and CI

### Team
<!-- TODO: add your teammates' names (and GitHub profiles if they agree) and describe your own part in the original project. -->
- **Elethu** ([@BroadSpec](https://github.com/BroadSpec)): _your role in the original project_ and the 2025 refactor
- _Teammate name_
- _Teammate name_

## Roadmap
- Public clinic directory with walk-in hours
- Online payments through a payment provider (card details would never be stored by AyfaCare)
- Email or SMS reminders the day before an appointment
- Migrate the front end to ASP.NET Core
