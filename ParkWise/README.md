# ParkWise – Smart Parking Reservation & Management System

ASP.NET Web Forms (.NET Framework 4.8) · ADO.NET · SQL Server · 3-layer architecture.
Availability is database-driven with manual check-in/check-out; payments are **simulated** (no card data stored, no IoT/GPS claims).

## Run it
1. **Database** – open SSMS and run, in order: `Database/Tables.sql`, `Database/Procedures.sql`, `Database/SampleData.sql`.
2. **Connection string** – edit `ParkWise.Web/Web.config` → `Data Source=` (default `.\SQLEXPRESS`).
3. Open `ParkWise.sln` in Visual Studio 2019 or 2022 (ASP.NET and web development workload, .NET Framework 4.8 targeting pack; no .NET SDK needed), set **ParkWise.Web** as startup project, press F5.

Demo logins (change them after the first run):

| Role | Email | Password |
|---|---|---|
| Admin | admin@parkwise.com | Admin@123 |
| Operator | operator@parkwise.com | Operator@123 |
| Customer | customer@parkwise.com | Customer@123 |

## Structure
```
ParkWise.Web   Presentation: pages by role (Account / Admin / Customer / Operator), master page, Invoice
ParkWise.BLL   Business rules: booking validation, billing, cancellation, check-in/out, password hashing, error log
ParkWise.DAL   ADO.NET repositories + DbConnectionFactory (parameterised SQL / stored procedures only)
Database       Tables.sql, Procedures.sql, SampleData.sql
```

## Where each roadmap phase lives
| Phase | Implemented in |
|---|---|
| 2 Database | `Database/*.sql` (8 tables, indexes, 6 stored procedures) |
| 3 Authentication | `Account/*`, `UserService`, `PasswordHasher`, `BasePage` (role check) |
| 4 Admin dashboard | `Admin/Dashboard`, `Locations`, `ManageSlots`, `Customers` |
| 5 Parking search | `Customer/SearchParking`, `usp_GetAvailableSlots`, `usp_GetLocationAvailability` |
| 6 Reservations | `Customer/BookParking`, `MyBookings`, `ReservationService.Book/Cancel`, `ReservationRepository.CreateReservation` |
| 7 Operator | `Operator/ManageParking`, `ReservationService.CheckIn/CheckOut` |
| 8 Billing | `BillingService`, checkout payment record, `Invoice.aspx` |
| 9 Reports | `Admin/Reports`, `Admin/Reservations` |

## Business rules implemented
- **No double booking** – SERIALIZABLE `SqlTransaction`, `UPDLOCK, HOLDLOCK` on the slot row, then the overlap test
  `existing.Start < requested.End AND existing.End > requested.Start` on `Confirmed`/`CheckedIn` bookings, insert only if clear.
  The same vehicle also cannot hold two overlapping bookings.
- **Availability is time-range based** – no permanent "Available" column.
- **Billing** – hourly rate × billable hours; any partial hour is rounded up, minimum 1 hour. Estimate at booking, final bill from actual check-in/check-out times.
- **Cancellation** – only if status is `Confirmed`, not checked in, and at least `CancellationCutoffMinutes` (Web.config, default 60) before start. Enforced inside the UPDATE statement itself.
- **Booking rules** – min 30 min, max 24 h, up to 30 days ahead, no past start; vehicle type must match slot type (Car/Bike/EV).
- **Check-in** – opens 30 min before start; operator must type the plate seen at the gate and it must match the booking.

## Security
PBKDF2-SHA256 (100k iterations, per-user salt, constant-time compare) · parameterised SQL everywhere · role checks in `BasePage` + Forms-auth deny-anonymous ·
HttpOnly cookies, 30-min sliding session, no-cache on protected pages · server-side validation on every input · HTML-encoded output ·
unhandled errors logged to `App_Data/Logs` and replaced by a friendly page · protect `connectionStrings` with `aspnet_regiis -pef` and set `requireSSL="true"` when deployed on HTTPS.

## Known limitations (good "future work" talking points)
- Operators are not bound to a single location; admin cannot create operator accounts from the UI (insert via SQL with a hash produced by `PasswordHasher.Hash`).
- A vehicle that overstays its booked end time is still billed correctly, but its slot shows as free for later windows.
- Session fixation hardening, account lockout and email verification are not included.
- No automated tests yet; adding interfaces under `BLL/Interfaces` and `DAL/Interfaces` would make unit testing with mocks straightforward.
