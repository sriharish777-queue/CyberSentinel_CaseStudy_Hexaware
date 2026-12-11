# CyberSentinel – Entity Relationship Diagram (ERD)

**Database:** `CyberSentinelDB`  
**Platform:** Microsoft SQL Server  
**Entities:** Client, LogSource, Analyst, SecurityEvent, CorrelationRule, Incident

## 1. ER diagram

The following Mermaid ER diagram represents the six project tables, their attributes, primary keys, unique key, foreign keys, and the five relationships specified in the case study.

```mermaid
erDiagram
    CLIENT ||--o{ LOGSOURCE : owns
    LOGSOURCE ||--o{ SECURITYEVENT : generates
    CLIENT ||--o{ INCIDENT : has
    CORRELATIONRULE ||--o{ INCIDENT : detects
    ANALYST ||--o{ INCIDENT : assigned_to

    CLIENT {
        int ClientID PK
        nvarchar CompanyName
    }

    LOGSOURCE {
        int SourceID PK
        int ClientID FK
        nvarchar SourceName
        nvarchar SourceType
        nvarchar Status
    }

    ANALYST {
        int AnalystID PK
        nvarchar FirstName
        nvarchar LastName
        nvarchar Email UK
    }

    SECURITYEVENT {
        bigint EventID PK
        int SourceID FK
        nvarchar EventType
        nvarchar Severity
        nvarchar RawMessage
        datetime2 OccurredAt
    }

    CORRELATIONRULE {
        int RuleID PK
        nvarchar RuleName
        nvarchar PatternDescription
        int WindowSeconds
        bit Active
    }

    INCIDENT {
        int IncidentID PK
        int ClientID FK
        int RuleID FK
        nvarchar Severity
        datetime2 RaisedAt
        nvarchar Status
        int AssignedAnalystID FK
    }
```

## 2. Entity attributes

### CLIENT

| Attribute | SQL Server type | Key / constraint |
|---|---|---|
| `ClientID` | `INT IDENTITY(1,1)` | PK |
| `CompanyName` | `NVARCHAR(100)` | — |

### LOGSOURCE

| Attribute | SQL Server type | Key / constraint |
|---|---|---|
| `SourceID` | `INT IDENTITY(1,1)` | PK |
| `ClientID` | `INT` | FK → `CLIENT.ClientID` |
| `SourceName` | `NVARCHAR(100)` | — |
| `SourceType` | `NVARCHAR(30)` | — |
| `Status` | `NVARCHAR(20)` | DEFAULT `'Active'` |

### ANALYST

| Attribute | SQL Server type | Key / constraint |
|---|---|---|
| `AnalystID` | `INT IDENTITY(1,1)` | PK |
| `FirstName` | `NVARCHAR(50)` | — |
| `LastName` | `NVARCHAR(50)` | — |
| `Email` | `NVARCHAR(100)` | UNIQUE |

### SECURITYEVENT

| Attribute | SQL Server type | Key / constraint |
|---|---|---|
| `EventID` | `BIGINT IDENTITY(1,1)` | PK |
| `SourceID` | `INT` | FK → `LOGSOURCE.SourceID` |
| `EventType` | `NVARCHAR(50)` | — |
| `Severity` | `NVARCHAR(20)` | — |
| `RawMessage` | `NVARCHAR(500)` | — |
| `OccurredAt` | `DATETIME2(6)` | — |

**Index required:** `(SourceID, OccurredAt)`.

### CORRELATIONRULE

| Attribute | SQL Server type | Key / constraint |
|---|---|---|
| `RuleID` | `INT IDENTITY(1,1)` | PK |
| `RuleName` | `NVARCHAR(100)` | — |
| `PatternDescription` | `NVARCHAR(300)` | — |
| `WindowSeconds` | `INT` | — |
| `Active` | `BIT` | DEFAULT `1` |

### INCIDENT

| Attribute | SQL Server type | Key / constraint |
|---|---|---|
| `IncidentID` | `INT IDENTITY(1,1)` | PK |
| `ClientID` | `INT` | FK → `CLIENT.ClientID` |
| `RuleID` | `INT` | FK → `CORRELATIONRULE.RuleID` |
| `Severity` | `NVARCHAR(20)` | — |
| `RaisedAt` | `DATETIME2(6)` | — |
| `Status` | `NVARCHAR(20)` | DEFAULT `'Open'` |
| `AssignedAnalystID` | `INT` | FK → `ANALYST.AnalystID` |

## 3. Relationship summary

| No. | Parent entity | Child entity | Foreign-key attribute | Cardinality |
|---:|---|---|---|---|
| 1 | CLIENT | LOGSOURCE | `LOGSOURCE.ClientID` | One-to-Many |
| 2 | LOGSOURCE | SECURITYEVENT | `SECURITYEVENT.SourceID` | One-to-Many |
| 3 | CLIENT | INCIDENT | `INCIDENT.ClientID` | One-to-Many |
| 4 | CORRELATIONRULE | INCIDENT | `INCIDENT.RuleID` | One-to-Many |
| 5 | ANALYST | INCIDENT | `INCIDENT.AssignedAnalystID` | One-to-Many |

## 4. ERD notation

| Notation | Meaning |
|---|---|
| `PK` | Primary key — uniquely identifies each row |
| `FK` | Foreign key — references a key in another table |
| `UK` | Unique key — prevents duplicate values |
| `||` | Exactly one |
| `o{` | Zero or many |

For example, `CLIENT ||--o{ LOGSOURCE` means one client can own zero or many log sources, while each log source belongs to exactly one client.

## 5. Notes

- The ERD contains the six entities and five relationships specified in the CyberSentinel case study.
- `INCIDENT` has three foreign keys: `ClientID`, `RuleID`, and `AssignedAnalystID`.
- `SECURITYEVENT` references `LOGSOURCE`; it does not directly reference `CORRELATIONRULE`. The application correlation engine evaluates events against the stored rules.
- The diagram shows the database relationships. The correlation engine's event-matching process is application logic, not a direct foreign-key relationship.
