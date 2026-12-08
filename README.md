# Blood Bank Management System

A Windows desktop application for managing blood bank donors, donations, inventory, and requests, with a TCP-connected client for hospitals to submit blood requests.

## Overview

The solution contains an administrator-facing Windows Forms application and a separate Hospital Client. The Admin application manages donor records, records donations that update inventory, displays and filters request records, allows staff to create requests directly in the Admin app, and can host the TCP server. The Hospital Client connects to that server to view request summary data and submit blood requests.

The server checks blood availability and records each hospital request in the shared SQL Server LocalDB database. When the request is submitted from the Hospital Client, the server automatically records it as **Approved** if enough units are available, or **Declined** otherwise. An approved request reserves the units.

## Features

- **Admin application:** User registration, sign-in, and password change, plus dashboard and management screens.
- **Donor management:** Register donors, search by donor ID or name, and view the last completed donation date.
- **Donation recording:** Record pending or completed donations. A completed donation increases available inventory for the donor's blood type.
- **Blood inventory:** View available, reserved, and total units by blood type, with stock status and low-stock indicators. The Admin app checks for low-stock types in a background thread every 30 seconds.
- **Blood requests:** View, search, and filter request records in the Admin app, and create requests directly there.
- **Hospital request submission:** Submit a patient's name, hospital name, blood type, units required, and priority from the Hospital Client.
- **Automatic availability check:** For requests received through the TCP server, available units are checked when the request is processed.
- **Server responses:** The server returns the saved request ID and its **Approved** or **Declined** status, with a message describing the result.
- **TCP client/server communication:** JSON messages are sent over a newline-framed TCP connection using the shared `BloodBank.Networking` project.
- **Multiple clients:** The server accepts and handles multiple simultaneous TCP client connections.
- **Asynchronous and multithreaded work:** Database and network operations use async APIs; accepted client connections are handled concurrently. Donor formatting also runs on a worker task, and low-stock checks run on a background thread.

> Approval and decline described above apply to requests submitted through the Hospital Client and TCP server. The Admin app's "New Request" form creates a request record with a selected status; it does not provide an approval/decline action for existing requests.

## Project Architecture

- **`Blood Managment`** — The administrator Windows Forms app, including login/registration, dashboard, donor, inventory, and request screens. It also contains `BloodBankTcpServer` and the server-control form. Admin screens and the TCP server use `DatabaseConnection` to connect to the database.
- **`BloodBank.Networking`** — Shared network message model and newline-framed JSON transport used by the server and Hospital Client.
- **`hospital client`** — The hospital-facing Windows Forms app. It connects to the TCP server, fetches dashboard request totals/recent requests, and submits blood requests. It does not connect directly to SQL Server.

```mermaid
flowchart LR
	HC[Hospital Client<br/>Windows Forms] -->|TCP: newline-framed JSON<br/>127.0.0.1:5050| S[Admin TCP Server]
	S -->|ADO.NET / SqlClient| DB[(SQL Server LocalDB<br/>BloodBankDB)]
	A[Admin Windows Forms app] -->|ADO.NET / SqlClient| DB
	N[BloodBank.Networking<br/>messages and framing] -. shared by .-> HC
	N -. shared by .-> S
```

The server listens on the port entered in the Admin app's **Network Server** window and binds to all local network interfaces. The Hospital Client currently connects to the fixed endpoint `127.0.0.1:5050`; therefore, the default setup is to run both applications on the same computer and start the server on port **5050**. There is no client-side server address or port setting in the UI.

## Technologies Used

- C#
- Windows Forms
- .NET 10 (`net10.0-windows` for both desktop apps; `net10.0` for the shared networking library)
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`)
- ADO.NET via `Microsoft.Data.SqlClient` in the Admin project
- TCP/IP sockets (`TcpListener` / `TcpClient`)
- JSON message serialization and newline-delimited message framing
- `async`/`await`, concurrent client tasks, and a background `Thread` for low-stock monitoring

## Database

The SQL setup script is `SQLQuery1.sql`. It creates the `BloodBankDB` database, its tables, and initial inventory rows for the eight standard blood types. The Admin app's current connection uses Windows Integrated Security and expects the LocalDB instance and database named below. The connection is configured in `Blood Managment/DatabaseConnection.cs`; there is no separate connection-settings file.

| Table | Primary key | Relevant columns | Relationships |
|---|---|---|---|
| `Users` | `UserID` | `Username`, `Email`, `Password` | No foreign keys in the provided schema. |
| `Donors` | `DonorID` | `DonorName`, `Age`, `BloodType`, `Phone` | Referenced by `Donations`. |
| `Inventory` | `BloodType` | `AvailableUnits`, `ReservedUnits` | Referenced by `Donations` and `BloodRequests`. |
| `Donations` | `DonationID` | `DonorID`, `BloodType`, `UnitsDonated`, `DonationDate`, `DonationStatus` | `DonorID` references `Donors.DonorID`; `BloodType` references `Inventory.BloodType`. |
| `BloodRequests` | `RequestID` | `PatientName`, `Hospital`, `BloodType`, `UnitsRequired`, `RequestDate`, `Priority`, `Status` | `BloodType` references `Inventory.BloodType`. |

The setup script initializes all eight inventory blood types with zero available and reserved units. Record completed donations in the Admin app to add units before testing approval of hospital requests.

## Installation and Setup

### Prerequisites

- Windows
- Visual Studio with the **.NET desktop development** workload and .NET 10 SDK, or the .NET 10 SDK and a compatible Windows development environment
- SQL Server Express LocalDB with the `(localdb)\MSSQLLocalDB` instance available

### 1. Open and build the solution

1. Clone or download this repository.
2. Open `Blood Managment.slnx` from the repository root in Visual Studio.
3. Restore the solution's NuGet dependencies and build the solution. The Admin project references `Microsoft.Data.SqlClient`; the other project dependencies are project references in the solution.

### 2. Create the database

1. Connect to `(localdb)\MSSQLLocalDB` using SQL Server Management Studio or another SQL query tool.
2. Open and execute `SQLQuery1.sql` once against that LocalDB instance. The script creates `BloodBankDB`, creates the five tables listed above, and seeds the inventory blood types.
3. The Admin app already targets this LocalDB instance and catalog. If your environment uses a different SQL Server instance or database name, the current source connection setting is in `Blood Managment/DatabaseConnection.cs` (it is not configured through the UI or an external settings file).

### 3. Start the Admin application and TCP server

1. Set **Blood Managment** as the startup project in Visual Studio and run it.
2. From the sign-in screen, register a user if the `Users` table is empty, then sign in.
3. In the Admin app, open **Network Server**.
4. Enter port **5050** and start the server. Keep the server running while using the Hospital Client.

### 4. Run and connect the Hospital Client

1. Set **hospital client** as the startup project and run it (you can run it alongside the Admin app).
2. On the Hospital Client dashboard, select **Connect**. The client connects to `127.0.0.1:5050`, so start the server on port 5050 on the same computer.
3. Once connected, the dashboard loads request totals and the three most recent requests. Open **New Blood Request**, complete the form, and submit it.

## How It Works

1. A hospital user enters the patient and hospital names, blood type, requested units, and priority in the Hospital Client.
2. The client creates a unique request ID and sends the request as a JSON message over TCP. The server validates the values and opens a database transaction.
3. The server reads the available units for that blood type while holding the relevant inventory lock, so concurrent requests cannot reserve the same units.
4. **If enough units are available:** the server subtracts the requested quantity from `Inventory.AvailableUnits`, adds it to `Inventory.ReservedUnits`, and records the request with status **Approved**.
5. **If there are not enough units:** the server leaves inventory unchanged and records the request with status **Declined**. The response includes the currently available quantity and the requested quantity.
6. In either case, the transaction commits and the server responds with the generated database request ID, status, and explanatory message. The Hospital Client displays the result and refreshes its dashboard.

## Project Structure

```text
.
├── Blood Managment.slnx
├── SQLQuery1.sql
├── Blood Managment/
│   ├── Blood Managment.csproj
│   ├── Program.cs
│   ├── DatabaseConnection.cs
│   ├── BloodBankTcpServer.cs
│   ├── NetworkServerForm.cs
│   ├── MainForm.cs
│   ├── DashboardControl.cs
│   ├── DonorsControl.cs
│   ├── InventoryControl.cs
│   ├── RequestsControl.cs
│   ├── LoginForm.cs
│   ├── RegisterForm.cs
│   ├── ForgotPasswordForm.cs
│   ├── [Windows Forms designer and resource files]
│   └── Properties/
├── BloodBank.Networking/
│   ├── BloodBank.Networking.csproj
│   ├── FramedJsonConnection.cs
│   └── NetworkMessage.cs
└── hospital client/
	├── hospital client.csproj
	├── Program.cs
	├── HospitalTcpClient.cs
	├── mainform.cs
	├── dashboard.cs
	├── dashboardPage.cs
	├── requestBloodPage.cs
	├── myRequestsPage.Designer.cs
	└── [Windows Forms designer and resource files]
```

## Team / Contributors

_Add contributors and roles here._
