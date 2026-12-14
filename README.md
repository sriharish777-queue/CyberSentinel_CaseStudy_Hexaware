# CyberSentinel – Security Event Monitoring and Incident Management System

## 1. Project Overview

CyberSentinel is a console-based Security Information and Event Management (SIEM) application developed using C#, .NET, ADO.NET and Microsoft SQL Server.

The application collects security events from registered log sources, evaluates correlation rules, detects suspicious activities, generates incidents and provides security analytics.

## 2. Features

- Log source registration and management
- Security event ingestion
- Threshold-based and sequence-based correlation rules
- Automatic incident generation
- Analyst registration and incident assignment
- Incident closure
- Log source suppression and restoration
- In-memory event processing
- Security analytics and reporting
- Concurrent event simulation
- Batch event insertion
- SOC dashboard
- Unit testing using NUnit and Moq

## 3. Technologies Used

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 11 | Application framework |
| ADO.NET | Database connectivity |
| Microsoft SQL Server | Database management |
| LINQ | Data filtering and analytics |
| NUnit | Unit testing |
| Moq | Mocking database dependencies |
| Git and GitHub | Version control |
| Visual Studio Code | Development environment |

## 4. Project Structure

```text
CyberSentinel/
├── Entity/
├── Dao/
├── Services/
│   ├── Operations/
│   ├── Analytics/
│   ├── InMemory/
│   └── Processing/
├── Exceptions/
├── Util/
├── Main/
├── Tests/
├── Program.cs
├── appsettings.json
├── CyberSentinel.csproj
└── README.md
```

### Architecture

The application follows a layered architecture:

- **Entity Layer:** Contains domain models and correlation rule implementations.
- **DAO Layer:** Handles database operations using ADO.NET.
- **Service Layer:** Implements business logic and application operations.
- **Util Layer:** Manages database configuration and connections.
- **Exception Layer:** Contains custom exceptions.
- **Main Layer:** Handles console-based user interaction.
- **Testing Layer:** Contains NUnit and Moq test cases.

## 5. Prerequisites

Ensure the following software is installed:

- .NET 11 SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Visual Studio Code
- C# extension for Visual Studio Code
- Git

Verify the .NET installation:

```bash
dotnet --version
```

Verify the Git installation:

```bash
git --version
```

## 6. Setup Instructions

### Step 1: Clone the Repository

```bash
git clone https://github.com/sriharish777-queue/CyberSentinel_CaseStudy_Hexaware.git
```

Navigate to the cloned repository and open the folder containing `CyberSentinel.csproj` in Visual Studio Code.

```bash
code .
```

### Step 2: Restore NuGet Packages

Open the terminal in the project directory and execute:

```bash
dotnet restore CyberSentinel.csproj
```

This restores the required application dependencies.

### Step 3: Database Setup

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Create the CyberSentinel database using the project's database creation script.
4. Execute the table creation and sample data insertion scripts.

The application uses the following database tables:

- Client
- LogSource
- Analyst
- CorrelationRule
- SecurityEvent
- Incident

### Step 4: Configure Database Connection

Open the `appsettings.json` file and update the existing connection string according to your SQL Server configuration.

Example connection string:

```text
Server=localhost;Database=CyberSentinel;Trusted_Connection=True;TrustServerCertificate=True;
```

Replace the server and database names with the actual values used in your environment.

Do not commit database passwords or other sensitive credentials to GitHub.

### Step 5: Build the Application

```bash
dotnet build CyberSentinel.csproj
```

Ensure the build completes successfully.

## 7. Run Instructions

Execute the following command from the project root directory:

```bash
dotnet run --project CyberSentinel.csproj
```

The application displays an interactive console menu.

Enter the corresponding menu option to perform an operation.

### Application Menu

| Option | Operation |
|---|---|
| 1 | Register Log Source |
| 2 | Update Correlation Rule |
| 3 | Ingest Security Event |
| 4 | Evaluate Correlation |
| 5 | Raise Incident |
| 6 | Assign Incident |
| 7 | Close Incident |
| 8 | Suppress Log Source |
| 9 | Unsuppress Log Source |
| 10 | Register Analyst |
| 11 | Simulate Events |
| 12 | View Clients |
| 13 | View Log Sources |
| 14 | View Analysts |
| 15 | View Correlation Rules |
| 16 | Filter Sources by Status |
| 17 | Incident Count by Severity |
| 18 | View Silent Sources |
| 19 | View Most Affected Clients |
| 20 | Real-Time Event Simulation |
| 21 | Client Threat Summary |
| 22 | SOC Dashboard |
| 0 | Exit |

## 8. Sample Application Workflow

1. View available clients.
2. Register a log source for an existing client.
3. Register a security analyst.
4. Configure a correlation rule.
5. Ingest security events.
6. Evaluate the events against correlation rules.
7. View generated incidents through the dashboard.
8. Assign an incident to an analyst.
9. Close the incident after investigation.

## 9. Running Unit Tests

The application uses NUnit and Moq to test service-layer functionality without requiring a live database connection for mocked unit tests.

Restore the testing dependencies:

```bash
dotnet restore Tests/CyberSentinel.Tests.csproj
```

Execute the test cases:

```bash
dotnet test Tests/CyberSentinel.Tests.csproj
```

To display detailed test results:

```bash
dotnet test Tests/CyberSentinel.Tests.csproj --logger "console;verbosity=detailed"
```

### Current Testing Status

| Description | Count |
|---|---:|
| Total test cases defined | 30 |
| Passed | 28 |
| Failed | 0 |
| Explicit performance tests not executed | 2 |

The test suite covers event ingestion, correlation rules, exception handling, silent source detection, analytics, incident generation, batch insertion and analyst registration.

Full-scale performance testing and database integration testing remain pending.

## 10. Exception Handling

The application uses custom exceptions to handle invalid log source operations:

- `LogSourceNotFoundException`
- `LogSourceOfflineException`

Additional validation prevents invalid input and unsupported operations.

## 11. Troubleshooting

### Database Connection Error

Verify the SQL Server instance name, database name, authentication settings and connection string.

### Missing Dependencies

Run:

```bash
dotnet restore
```

### Application Executable Locked

Stop any running CyberSentinel application before rebuilding or executing unit tests.

### Build Errors

Run:

```bash
dotnet clean CyberSentinel.csproj
dotnet build CyberSentinel.csproj
```

## 12. Conclusion

CyberSentinel demonstrates object-oriented programming, layered architecture, relational database connectivity, security event correlation, concurrent processing, LINQ-based analytics and automated unit testing in C#.

Developed as part of the Hexaware capstone case study.
