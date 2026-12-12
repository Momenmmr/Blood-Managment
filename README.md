# Blood Bank Management System

**Course:** Modern Development Tools  
**Course Code:** CS.312  
**Team:** 37

---

# A. Problem Definition & Requirements

## 1. Project Name

Blood Bank Management System

## 2. Project Description

The Blood Bank Management System is a C#/.NET Windows Forms desktop application designed to manage blood bank operations, including donor records, donations, blood inventory, and blood requests.

The solution consists of an administrative application and a separate Hospital Client application. The Hospital Client communicates with the Admin application through a TCP server to submit blood requests and receive their results.

The system uses SQL Server LocalDB for data storage and ADO.NET for database operations. It also provides inventory monitoring, request processing, and PDF reporting.

## 3. Problem Definition

Managing blood bank operations manually can result in inaccurate inventory records, delayed request processing, duplicated information, and difficulties tracking donations and blood availability.

Hospitals need a reliable way to submit blood requests, while blood bank administrators need to manage donor information, monitor available blood units, and process requests accurately.

This project addresses these challenges by providing a centralized database-driven application with an administrative interface and a network-based hospital client.

## 4. Project Objectives

The main objectives of the project are:

- Organize and manage blood donor records.
- Record and track blood donations.
- Maintain accurate blood inventory information.
- Monitor available and reserved blood units.
- Allow administrators to manage and track blood requests.
- Allow hospitals to submit blood requests through a separate client application.
- Process hospital requests and check blood availability.
- Update inventory when donations are completed.
- Reserve available blood units for approved hospital requests.
- Provide search and filtering capabilities.
- Generate reports and statistics.
- Export blood bank reports as PDF files.
- Improve data consistency through database transactions.
- Support asynchronous operations and TCP client-server communication.

## 5. Target Users & Main Actors

### Administrator

The administrator uses the main application to:

- Log in and access the administrative system.
- Register and manage account information.
- Add and search donor records.
- Record donations.
- Monitor blood inventory.
- Create, search, and filter blood requests.
- View dashboard information and statistics.
- Generate PDF reports.
- Start and manage the TCP server.

### Hospital User

The hospital user interacts with the Hospital Client application to:

- Connect to the Admin server.
- View request summary information.
- Enter patient and hospital details.
- Select the required blood type and number of units.
- Set request priority.
- Submit blood requests.
- Receive the server's response and request status.

### Database

The database stores and maintains:

- User account information.
- Donor records.
- Blood inventory.
- Donation records.
- Blood request records.

## 6. Main Functional Requirements

The system provides the following main functions:

1. User registration and login.
2. Account recovery through the Forgot Password screen.
3. Donor record creation and searching.
4. Donation recording and status tracking.
5. Automatic inventory updates for completed donations.
6. Blood inventory monitoring by blood type.
7. Low-stock monitoring.
8. Blood request creation and management.
9. Request searching and filtering by blood type and status.
10. Hospital request submission through the TCP client.
11. Server-side validation and request processing.
12. Automatic inventory reservation for approved hospital requests.
13. Dashboard information and statistics.
14. PDF report generation and export.
15. Database transaction handling.
16. Asynchronous network communication.
17. Exception handling and error feedback.

---

# B. Technical Documentation

## 1. Main Project Modules & Features

The Visual Studio solution contains three projects.

### 1.1 Blood Managment – Admin Application

The main administrative Windows Forms application.

**Login and Registration**
- Allows users to log in using their username or email.
- Supports account registration.
- Validates required registration information.
- Includes a Forgot Password screen.

**Dashboard**
- Displays donor counts.
- Displays available blood units.
- Shows blood request information.
- Displays low-stock counts and urgent requests.

**Donor Management**
- Adds donor records.
- Searches for donors by donor ID or name.
- Displays donor information.
- Shows the last completed donation date.
- Records donations.

**Blood Inventory Management**
- Displays available, reserved, and total blood units.
- Organizes inventory by blood type.
- Displays stock status labels.
- Monitors low-stock blood types in the background.
- Considers inventory below 10 available units as low stock.

**Blood Requests Management**
- Displays blood request records.
- Supports searching and filtering by blood type and status.
- Allows administrators to create requests with a selected status.

The Admin request creation screen is separate from the automatic hospital TCP request-processing workflow.

**Network Server**
- Starts and stops the TCP server.
- Displays server connection status.
- Shows connected clients.
- Displays server log entries.
- Accepts multiple client connections concurrently.

**Reports and PDF Export**
- Retrieves report information from the database.
- Generates statistics for inventory, donations, and requests.
- Creates charts and tables.
- Exports a multi-page PDF report.

### 1.2 BloodBank.Networking – Shared Networking Library

A shared class library used by the Admin application and Hospital Client.

Its main components include:

- Shared network message models.
- JSON serialization and deserialization.
- Newline-framed TCP communication.
- Message reading and writing.
- Connection handling.
- Request and response identification.

### 1.3 Hospital Client – Hospital Application

A separate Windows Forms application for hospital users.

Its main features include:

- Connecting to the Admin TCP server.
- Displaying connection status.
- Viewing total and approved request counts.
- Displaying recent request information.
- Entering patient and hospital information.
- Selecting blood type, required units, and priority.
- Submitting blood requests.
- Receiving request results from the server.

The Hospital Client does not connect directly to SQL Server. All database operations are handled by the Admin server.

## 2. Technologies Used

| Technology / Library | Purpose |
|---|---|
| C# | Main programming language |
| .NET 10 | Application framework |
| Windows Forms | Desktop graphical user interface |
| Visual Studio | Development environment |
| SQL Server LocalDB | Relational database |
| ADO.NET | Database connectivity and operations |
| Microsoft.Data.SqlClient 8.0.0 | SQL Server communication |
| TCP/IP | Client-server communication |
| TcpListener | Server-side communication |
| TcpClient | Client-side communication |
| System.Text.Json | JSON serialization and deserialization |
| System.Drawing / GDI+ | Graphics and report chart rendering |
| PDFsharp-GDI 6.2.2 | PDF report generation |
| SemaphoreSlim | Synchronization of network write operations |

The shared networking project uses .NET base libraries and does not require additional NuGet package references.

## 3. Build & Run Instructions

### Prerequisites

Before running the project, make sure the following are installed:

- Windows operating system.
- Visual Studio with the .NET desktop development workload.
- .NET 10 SDK.
- SQL Server Express LocalDB.
- Internet access if NuGet packages need to be restored on a fresh machine.

### Step 1: Clone the Repository

Clone the project repository:

```powershell
git clone <repository-url>
```

Open the downloaded project folder.

Replace `<repository-url>` with the actual GitHub repository URL.

### Step 2: Open the Visual Studio Solution

Open the solution file:

`Blood Managment.slnx`

Wait for Visual Studio to load the projects and restore the required dependencies.

### Step 3: Restore NuGet Packages

From the solution directory, execute:

```powershell
dotnet restore "Blood Managment.slnx"
```

### Step 4: Set Up the Database

Follow the database setup instructions in the next section.

### Step 5: Build the Solution

Execute:

```powershell
dotnet build "Blood Managment.slnx"
```

Alternatively, use **Build Solution** from Visual Studio.

### Step 6: Run the Admin Application

1. Set `Blood Managment` as the startup project.
2. Run the application.
3. Register an administrator account if required.
4. Log in.
5. Open the Network Server section when preparing to connect the Hospital Client.

### Step 7: Run the Hospital Client

1. Keep the Admin application running.
2. Start the `Hospital Client` project.
3. Open its Dashboard.
4. Select Connect.
5. Submit a hospital request after a successful connection.

## 4. Database Setup Instructions

### Database Information

The project uses **SQL Server LocalDB**.

| Setting | Value |
|---|---|
| Database Name | `BloodBankDB` |
| SQL Server Instance | `(localdb)\MSSQLLocalDB` |
| Authentication | Windows Integrated Security |

### Database Creation

The database setup script is:

`SQLQuery1.sql`

Follow these steps:

1. Make sure SQL Server LocalDB is installed.
2. Connect to the following LocalDB instance:

   `(localdb)\MSSQLLocalDB`

3. Open `SQLQuery1.sql` using SQL Server Management Studio or another SQL query tool.
4. Execute the script.
5. Confirm that the `BloodBankDB` database and its tables have been created.

The script creates the database and five tables, then initializes the inventory with the eight standard blood types.

The initial available and reserved inventory values are zero.

The script does not create an administrator account or sample donor and request records. Register an account through the application.

### Database Tables

| Table | Description |
|---|---|
| `Users` | Stores administrator account information. |
| `Donors` | Stores donor information, including name, age, blood type, and phone number. |
| `Inventory` | Stores available and reserved blood units for each blood type. |
| `Donations` | Stores donation information, including donor ID, blood type, units, date, and status. |
| `BloodRequests` | Stores patient and hospital requests, including blood type, units, priority, date, and status. |

### Database Connection Configuration

The database connection is configured in:

`Blood Managment/DatabaseConnection.cs`

The application uses Windows Integrated Security and expects:

- SQL Server instance: `(localdb)\MSSQLLocalDB`
- Database: `BloodBankDB`

There is no separate connection configuration screen or external connection-string file.

**Important:** The supplied SQL script uses database and table creation statements without existence checks. Execute it for the initial database setup, not repeatedly against an existing database.

## 5. Server Startup Instructions

The Admin application contains the TCP server used by the Hospital Client.

To start the server:

1. Run the `Blood Managment` application.
2. Log in as an administrator.
3. Open the **Network Server** window.
4. Enter port `5050`.
5. Start the server.
6. Confirm that the server is listening and running.
7. Keep the Admin application open while the Hospital Client is connected.

The server uses `TcpListener` and binds to the available local network interfaces on the selected port.

Make sure the port is not already being used by another application.

## 6. Client Connection Instructions

The Hospital Client communicates with the Admin server through TCP.

To connect:

1. Start the Admin application.
2. Start the TCP server on port `5050`.
3. Run the `Hospital Client` project.
4. Open the Hospital Client Dashboard.
5. Select **Connect**.
6. Wait for the connection status to indicate a successful connection.
7. Enter the patient and hospital information.
8. Select the required blood type, units, and priority.
9. Submit the request.
10. Review the response returned by the server.

The client displays the server's response, including the database request ID and the request status.

The Hospital Client uses a five-second connection timeout.

## 7. Required IP Address & Port Configuration

The current Hospital Client configuration uses the following endpoint:

| Configuration | Value |
|---|---|
| IP Address | `127.0.0.1` |
| Port | `5050` |
| Protocol | TCP |
| Connection Timeout | 5 seconds |

The client endpoint is currently fixed in the Hospital Client source code. There is no user interface setting for changing the server IP address or port.

`127.0.0.1` is the loopback address, which means the client connects to a server running on the same computer.

Therefore, the supplied configuration expects both applications to run on the same computer, with the Admin server listening on port `5050`.

For communication between separate computers, the client endpoint must be changed to the Admin server computer's local network IP address. The required TCP port must also be allowed through the firewall.

## 8. Multithreading & Asynchronous Programming Features

The project uses background and asynchronous operations to support communication and improve application responsiveness.

The main features include:

- Asynchronous TCP connection and communication operations.
- Background receiving of server messages.
- Concurrent handling of multiple client connections by the server.
- Pending request tracking using request identifiers.
- Synchronization of network writes using `SemaphoreSlim`.
- Background monitoring of low-stock inventory.
- Periodic inventory checks every 30 seconds.

These operations allow the applications to handle background work without relying entirely on blocking operations on the Windows Forms interface thread.

## 9. Network Application Features

The project implements a TCP client-server architecture.

### Server-Side Features

- Listens for incoming TCP connections.
- Accepts multiple client connections concurrently.
- Receives hospital request messages.
- Deserializes JSON messages.
- Validates incoming request information.
- Processes requests using SQL database operations.
- Checks available blood inventory.
- Sends responses to connected clients.

### Client-Side Features

- Establishes a TCP connection with the Admin server.
- Sends hospital request information.
- Receives server responses.
- Tracks pending requests using request identifiers.
- Displays request results and status information.

### Communication Format

The shared networking library uses UTF-8 encoded JSON messages with newline delimiters.

Each message is serialized into JSON and terminated with a newline character. This allows the receiving application to identify message boundaries over the TCP stream.

The shared networking library contains the message models and communication utilities used by both applications.

### Hospital Request Processing Workflow

1. The hospital user enters the required request information.
2. The Hospital Client sends the request to the Admin server.
3. The server validates the received information.
4. The server checks the available inventory for the requested blood type.
5. If sufficient units are available, the server reserves the required units and records the request as Approved.
6. If insufficient units are available, the server records the request as Declined without changing the inventory.
7. The server commits the database transaction and sends the result to the Hospital Client.
8. The client displays the request result and refreshes its Dashboard information.

---

# Additional Project Information

## Database Transactions & Data Integrity

The TCP server uses SQL database transactions when processing hospital blood requests.

When sufficient blood units are available:

- Available units are reduced by the requested amount.
- Reserved units are increased by the requested amount.
- An approved request record is inserted into the database.

When sufficient units are not available:

- The inventory remains unchanged.
- The request is recorded with a Declined status.

The related database operations are committed together through a transaction to help maintain data consistency.

The Admin application's separate New Request form allows administrators to create a request with a selected status. It is different from the Hospital Client TCP workflow and does not perform the same automatic inventory reservation logic.

## Reports & PDF Export

The Admin application provides a Reports function that generates a PDF report using current database information.

To export a report:

1. Open the Admin application.
2. Select **Reports** from the sidebar.
3. Choose the destination and filename in the Save File dialog.
4. Save the generated PDF report.

The suggested filename is:

`BloodBank_Report_YYYY-MM-DD.pdf`

### PDF Report Contents

The generated report includes:

- A cover page with the report title and generation time.
- Four key statistics.
- A database summary.
- A blood inventory chart and table for all eight standard blood types.
- A donation-by-blood-type chart and table.
- A monthly completed-donation chart and table for the latest 12 calendar months.
- A request-status chart and table.
- Page footers with page numbers.

Donation statistics count completed donation records, not the number of units donated.

Request statuses are grouped according to the values stored in the database. The summary combines Declined and Rejected for the declined total, while other status values remain visible in the status breakdown.

Charts are rendered using `System.Drawing` / GDI+ and embedded in the PDF using PDFsharp.

## Exception Handling & Reliability

The applications include exception handling for database and network operations.

The system handles situations such as:

- Database connection failures.
- Invalid user input.
- Network connection failures.
- Server disconnection.
- Invalid or unsuccessful requests.
- Database operation errors.
- PDF export errors.

The applications provide feedback when operations fail, helping users understand and respond to errors.

## Project Structure

```text
Blood Managment.slnx
│
├── SQLQuery1.sql
│
├── Blood Managment/
│   ├── Blood Managment.csproj
│   ├── Program.cs
│   ├── DatabaseConnection.cs
│   ├── MainForm.cs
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
│   └── Properties/
│
├── BloodBank.Networking/
│   ├── BloodBank.Networking.csproj
│   ├── FramedJsonConnection.cs
│   └── NetworkMessage.cs
│
└── Hospital Client/
    ├── Hospital Client.csproj
    ├── Program.cs
    ├── dashboard.cs
    ├── mainform.cs
    ├── dashboardPage.cs
    ├── requestBloodPage.cs
    └── HospitalTcpClient.cs
```

Windows Forms Designer files (`.Designer.cs`) and resource files (`.resx`) accompany the relevant forms and controls where present.

## Troubleshooting

| Problem | Possible Solution |
|---|---|
| Database connection fails | Confirm LocalDB is installed and `(localdb)\MSSQLLocalDB` is available. Verify that `BloodBankDB` exists. |
| Database setup script reports an existing database or table | The setup script is intended for initial creation. Do not execute it again against an existing database. |
| Login fails on a new database | Register an administrator account first. The setup script does not create a user account. |
| Hospital Client cannot connect | Start the Admin server on port `5050`. Keep both applications running on the same computer and check that the port is available. |
| Server will not start | Check that the selected port is between 1 and 65535 and is not already occupied. |
| Hospital request is declined | Check whether sufficient available units exist for the selected blood type. A completed donation increases available inventory. |
| NuGet restore or build fails | Confirm that the .NET 10 SDK and Visual Studio .NET desktop development workload are installed. Restore the required packages. |
| PDF export fails | Check that the database is reachable and that the selected destination is writable. Review the error message displayed by the application. |

## Future Improvements

The following are possible future enhancements and are not presented as current features:

- Add configurable server IP address and port settings.
- Add authenticated and encrypted client-server communication.
- Add a dedicated hospital request history page.
- Add role-based administrator permissions.
- Improve the account recovery process with email verification.
- Add automated tests for database transactions, report calculations, and network communication.
- Add deployment and database migration guidance for environments beyond LocalDB.

---
