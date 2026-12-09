# Blood Bank Management System

A Windows desktop solution for managing blood donors, donations, inventory, and blood requests. It includes an administrator application and a separate Hospital Client that submits requests to the Admin TCP server.

## Table of Contents

- [Project Overview](#project-overview)
- [System Architecture](#system-architecture)
- [Admin Application Features](#admin-application-features)
- [Hospital Client Features](#hospital-client-features)
- [Database](#database)
- [Technologies Used](#technologies-used)
- [Requirements](#requirements)
- [Installation and Setup](#installation-and-setup)
- [How the System Works](#how-the-system-works)
- [Reports and PDF Export](#reports-and-pdf-export)
- [Project Structure](#project-structure)
- [Troubleshooting](#troubleshooting)
- [Future Improvements](#future-improvements)

## Project Overview

**Blood Bank Management System** is a C#/.NET Windows Forms solution for maintaining donor and donation records, monitoring blood inventory, and processing blood requests. Administrators work in **Blood Managment**. Hospitals use the separate **Hospital Client** to view request summary data and submit blood requests.

The Hospital Client sends JSON messages over TCP to the Admin application's server. The server validates incoming requests, checks and updates inventory, stores the request in SQL Server LocalDB, and sends a result to the client. The Hospital Client does not connect directly to the database.

## System Architecture

The solution contains three projects:

| Project | Responsibility |
|---|---|
| `Blood Managment` | Admin Windows Forms UI, database operations, PDF reporting, and the TCP server. |
| `BloodBank.Networking` | Shared JSON message model and newline-framed TCP stream transport. |
| `Hospital Client` | Hospital-facing Windows Forms UI and TCP client. Displays request totals/recent requests and submits blood requests. |

```mermaid
flowchart LR
	Admin[Admin Application<br/>Windows Forms] -->|ADO.NET / SqlClient| DB[(SQL Server LocalDB<br/>BloodBankDB)]
	Client[Hospital Client<br/>Windows Forms] -->|TCP: newline-framed JSON<br/>127.0.0.1:5050| Server[Admin TCP Server]
	Server -->|ADO.NET / SqlClient<br/>request and inventory transactions| DB
	Networking[BloodBank.Networking<br/>message types and framing] -. project reference .-> Client
	Networking -. project reference .-> Server
```

The Admin server binds to all local network interfaces on the port selected in its **Network Server** window. The Hospital Client currently uses the fixed endpoint `127.0.0.1:5050`; it has no UI setting for a different address or port. In the supplied configuration, run both applications on the same computer and start the server on port **5050**.

## Admin Application Features

- **Login:** Authenticates a user using the `Users` table; the login screen accepts either username or email.
- **Registration:** Creates an account after validating required fields, email/phone format, password length, and matching confirmation. It checks for an existing username or email first.
- **Forgot Password:** Checks that an email is registered, then lets the user set a new password. The current flow does not send an email.
- **Dashboard:** Shows donor, available-unit, request, and low-stock counts and lists urgent requests.
- **Donor Management:** Adds donors, searches by donor ID or name, displays donor records and the last completed donation date, and records donations.
- **Blood Inventory Management:** Displays available, reserved, and total units by blood type with stock labels. A background monitor checks low-stock types every 30 seconds; inventory below 10 available units is considered low stock.
- **Blood Requests Management:** Lists request records and supports searching and filtering by blood type/status. Administrators can create a request with a selected status. This screen does not provide an action to approve or reject an existing request.
- **Network Server:** Starts/stops the TCP listener, displays connection status, connected clients, and server log entries. The listener accepts multiple client connections concurrently.
- **Reports and Statistics:** Reads current database totals, inventory values, completed donations, monthly donation counts, and request statuses for export.
- **PDF Report Export:** The Reports button opens a Save File dialog and exports a multi-page PDF using current database data. See [Reports and PDF Export](#reports-and-pdf-export).

Donations recorded as **Completed** increase available inventory for the donor's blood type. Pending donations are stored but do not add inventory.

## Hospital Client Features

The Hospital Client is a separate Windows Forms application. Its startup form hosts the navigation control with the Dashboard and Request Blood views.

- **Connect to the Admin server:** The Dashboard provides a Connect/Disconnect control and connection status. The client connects to `127.0.0.1:5050` with a five-second connection timeout.
- **Dashboard:** When connected, displays total and approved request counts and details for up to three most recent requests (request ID, patient, blood type, units, priority, status, and date). It refreshes after a successful request submission.
- **Submit blood requests:** Collects patient name, hospital name, blood type, units required, and priority, then sends the request to the server.
- **Receive results:** Shows the server's message, database request ID, and the recorded approval/decline status.

The client has no direct SQL connection. Request information is retrieved through the Admin server.

## Database

The application uses **SQL Server LocalDB**, with database name `BloodBankDB`. The setup script is [`SQLQuery1.sql`](SQLQuery1.sql). It creates the database and five tables, then seeds the inventory table with the eight standard blood types at zero available and reserved units. It does not create an initial administrator account or donor/request sample records.

| Table | Primary key | Main columns | Relationships in the SQL script |
|---|---|---|---|
| `Users` | `UserID` | `Username`, `Email`, `Password` | No foreign keys. |
| `Donors` | `DonorID` | `DonorName`, `Age`, `BloodType`, `Phone` | No foreign keys are declared for this table. |
| `Inventory` | `BloodType` | `AvailableUnits`, `ReservedUnits` | Parent table for the blood-type foreign keys below. |
| `Donations` | `DonationID` | `DonorID`, `BloodType`, `UnitsDonated`, `DonationDate`, `DonationStatus` | `DonorID` references `Donors.DonorID`; `BloodType` references `Inventory.BloodType`. |
| `BloodRequests` | `RequestID` | `PatientName`, `Hospital`, `BloodType`, `UnitsRequired`, `RequestDate`, `Priority`, `Status` | `BloodType` references `Inventory.BloodType`. |

The Admin project opens database connections through `Blood Managment/DatabaseConnection.cs` using Windows Integrated Security. The configured LocalDB instance and catalog are `(localdb)\MSSQLLocalDB` and `BloodBankDB`. No password or private connection credential is required in the README. Database queries in the TCP server and report service use parameters for variable values.

## Technologies Used

| Technology / library | Use |
|---|---|
| C# and .NET 10 | Application and shared-library code (`net10.0-windows` desktop projects; `net10.0` networking library). |
| Windows Forms | Admin and Hospital Client desktop interfaces. |
| SQL Server LocalDB | Local relational database. |
| ADO.NET / `Microsoft.Data.SqlClient` 8.0.0 | Database access from the Admin project. |
| TCP sockets (`TcpListener`, `TcpClient`) | Client/server transport. |
| `System.Text.Json` | Serialize and parse network messages. |
| `PDFsharp-GDI` 6.2.2 | Build and save PDF reports. |
| `System.Drawing` / GDI+ | Render report charts as PNG images embedded in the PDF; there is no separate chart package. |

The shared networking project uses .NET base libraries and has no additional NuGet package reference in its project file.

## Requirements

- Windows, because both desktop applications target Windows Forms and the database is configured for LocalDB.
- .NET 10 SDK.
- Visual Studio with the **.NET desktop development** workload, or another compatible Windows .NET development environment.
- SQL Server Express LocalDB with the `(localdb)\MSSQLLocalDB` instance available.
- Network access to TCP port **5050** between the Hospital Client and Admin server; with the current hardcoded client endpoint, run them on the same computer.
- Internet access may be required to restore the project's NuGet package dependencies on a fresh development machine.

SQL Server Management Studio or another SQL query tool is optional, but is useful for executing the setup script and inspecting the database.

## Installation and Setup

### 1. Clone the repository

```powershell
git clone <repository-url>
cd Blood-Managment
```

Replace `<repository-url>` with the URL of your repository.

### 2. Open the solution and restore packages

Open `Blood Managment.slnx` from the repository root in Visual Studio. Restore NuGet packages from Visual Studio, or run:

```powershell
dotnet restore "Blood Managment.slnx"
```

### 3. Create the database

1. Ensure SQL Server LocalDB is installed and the `(localdb)\MSSQLLocalDB` instance is available.
2. Open `SQLQuery1.sql` in SQL Server Management Studio or another SQL query tool connected to that LocalDB instance.
3. Execute the script once. It creates `BloodBankDB`, the five tables above, and the initial inventory blood types.
4. Register an Admin account from the application's registration screen; the script does not seed a user.

The setup script uses `CREATE DATABASE` and `CREATE TABLE` without existence checks. Run it against a fresh database setup; do not re-run it against an already-created database.

### 4. Verify the database connection

The Admin application's connection is defined in `Blood Managment/DatabaseConnection.cs`. It uses Windows Integrated Security and expects `(localdb)\MSSQLLocalDB` with catalog `BloodBankDB`. There is no separate configuration UI or external connection-string file. If you use another instance or database name, the code's connection setting must match it.

### 5. Build the solution

From the repository root, run:

```powershell
dotnet build "Blood Managment.slnx"
```

Alternatively, build the solution in Visual Studio.

### 6. Run the Admin application

Set **Blood Managment** as the startup project and run it. Register an account if needed, then sign in. Open **Network Server**, enter port **5050**, and start the listener. Keep the Admin application and server running while the Hospital Client is connected.

### 7. Run and connect the Hospital Client

Set **Hospital Client** as the startup project and run it alongside the Admin application. Select **Connect** on the Dashboard. The client connects to `127.0.0.1:5050`; use port 5050 in the Admin server window.

To try an approved hospital request, first record a **Completed** donation in the Admin application so inventory has available units. Requests for which inventory is insufficient are saved as **Declined** instead.

## How the System Works

1. The hospital user connects to the Admin TCP server. The server accepts TCP connections and the shared networking library exchanges UTF-8 JSON messages terminated by a newline.
2. The user submits the patient and hospital names, one of the eight blood types, a positive unit count, and **Normal** or **Urgent** priority. The Hospital Client assigns a unique message request ID.
3. The server validates these values and processes the request using a SQL transaction. It locks the matching inventory row while reading available units.
4. If enough units are available, the server subtracts the requested amount from `Inventory.AvailableUnits`, adds it to `Inventory.ReservedUnits`, and inserts the request with status **Approved**.
5. If there are not enough units, the server leaves inventory unchanged and inserts the request with status **Declined**.
6. The server commits the request and inventory changes together, then sends the generated database request ID, status, available units, and explanatory message to the Hospital Client. The client displays the result and refreshes its Dashboard data.

The Admin application's separate **New Request** form allows staff to insert a request with a selected status; it is not the hospital TCP workflow and does not perform the server's automatic inventory approval/reservation logic.

## Reports and PDF Export

Select **Reports** in the Admin sidebar to open the Save File dialog. After a location and filename are chosen, the application retrieves fresh report data from `BloodBankDB`, generates the PDF, and displays a success or error message. The suggested filename is `BloodBank_Report_YYYY-MM-DD.pdf`.

The PDF includes:

- A cover with the report title and generation time, four key statistics, and a factual database summary.
- An inventory chart and table showing available units for all eight standard blood types and the total available units.
- A donation-by-blood-type chart and table, counting `Donations` records with `DonationStatus = 'Completed'`.
- A monthly completed-donation chart and table for the latest 12 calendar months.
- A request-status chart and table based on the status values recorded in `BloodRequests`, plus total, approved, declined/rejected, and pending counts.
- Page footers with page numbers.

Donation totals in this report are counts of completed donation records, not donor counts or units donated. Request statuses are grouped as actually stored. The summary combines `Declined` and `Rejected` for its declined total; other database status values remain visible in the status breakdown. Charts are rendered as images with `System.Drawing` and embedded in the PDF by PDFsharp.

## Project Structure

```text
.
├── Blood Managment.slnx
├── SQLQuery1.sql
├── README.md
├── Blood Managment/
│   ├── Blood Managment.csproj
│   ├── Program.cs
│   ├── DatabaseConnection.cs
│   ├── MainForm.cs                         # Admin navigation and reports export
│   ├── LoginForm.cs
│   ├── RegisterForm.cs
│   ├── ForgotPasswordForm.cs
│   ├── DashboardControl.cs
│   ├── DonorsControl.cs
│   ├── InventoryControl.cs
│   ├── RequestsControl.cs
│   ├── BloodBankTcpServer.cs
│   ├── NetworkServerForm.cs
│   ├── Reports/
│   │   ├── BloodBankReportData.cs
│   │   ├── BloodBankReportDataService.cs
│   │   ├── BloodBankPdfReportService.cs
│   │   └── ReportChartRenderer.cs
│   └── Properties/                          # Application resources
├── BloodBank.Networking/
│   ├── BloodBank.Networking.csproj
│   ├── FramedJsonConnection.cs
│   └── NetworkMessage.cs
└── Hospital Client/
	├── Hospital Client.csproj
	├── Program.cs                           # Starts the dashboard host form
	├── dashboard.cs / dashboard.Designer.cs # Host form containing the main UI control
	├── mainform.cs / mainform.Designer.cs   # Hospital navigation and TCP client lifecycle
	├── dashboardPage.cs / dashboardPage.Designer.cs
	├── requestBloodPage.cs / requestBloodPage.Designer.cs
	└── HospitalTcpClient.cs
```

Windows Forms `.Designer.cs` and `.resx` files accompany the forms and controls where present.

## Troubleshooting

| Problem | Checks |
|---|---|
| Database connection fails | Confirm SQL Server LocalDB is installed and `(localdb)\MSSQLLocalDB` is running. Verify `BloodBankDB` exists and the Windows account can access it. Check the connection setting in `Blood Managment/DatabaseConnection.cs`. |
| Database setup script reports that a database/table already exists | `SQLQuery1.sql` is a one-time creation script without existence checks. Do not execute it again against the already-created database. |
| Sign-in fails on a new database | Register an account first. The setup script creates no user records. |
| Hospital Client cannot connect | Start the Admin server on port 5050, keep both applications running on the same computer, and confirm the port is not blocked or already in use. The client address/port is fixed in the current implementation. |
| Server will not start | Confirm the selected port is between 1 and 65535 and is not already occupied. Use 5050 for the supplied Hospital Client. |
| Hospital request is declined | Check that the selected blood type has enough available units. A completed donation increases available units; a declined request does not reserve stock. |
| NuGet restore or build fails | Confirm the .NET 10 SDK is installed, restore packages, and use a Windows environment with the .NET desktop workload. Check that `PDFsharp-GDI` can be restored for the Admin project. |
| PDF export fails | Confirm the destination is writable and the database is reachable. Review the error message shown by the Admin application. |

## Future Improvements

The following are potential enhancements, not current features:

- Add a configurable server address and port to support connecting to an Admin server on another computer.
- Add authenticated and encrypted client/server communication for deployment beyond a trusted local environment.
- Add a dedicated hospital request history page and richer request tracking.
- Add role-based Admin permissions and a verified account recovery process.
- Add automated tests for request/inventory transactions, report calculations, and network framing.
- Add deployment and database migration guidance for environments beyond a developer LocalDB instance.

