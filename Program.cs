<<<<<<< HEAD
﻿using Dao;
using Services;
using Main;

ICyberSentinelDao dao = new CyberSentinelDao();

ICyberSentinelService service =
    new CyberSentinelService(dao);

MainModule mainModule = new MainModule(service);

mainModule.Run();
=======
﻿using System;
using System.Collections.Generic;
using System.Linq;
using Entity;
using Dao;

ICyberSentinelService service =
    new CyberSentinelServiceImpl();

string[] eventTypes =
{
    "FailedLogin",
    "SuccessfulLogin",
    "UnauthorizedAccess",
    "FileAccess",
    "DataTransfer",
    "MalwareDetected",
    "PrivilegeEscalation"
};

string[] severities =
{
    "Low",
    "Medium",
    "High",
    "Critical"
};

Random random = new Random(42);

// ==========================================
// INITIAL DATABASE SUMMARY
// ==========================================

Console.WriteLine("==================================");
Console.WriteLine("     CYBERSENTINEL APPLICATION");
Console.WriteLine("==================================");

try
{
    Console.WriteLine(
        $"Clients: {service.GetAllClients().Count}");

    Console.WriteLine(
        $"Log Sources: {service.GetAllLogSources().Count}");

    Console.WriteLine(
        $"Analysts: {service.GetAllAnalysts().Count}");

    Console.WriteLine(
        $"Configured Rules: {service.GetAllRules().Count}");

    Console.WriteLine("Database records loaded successfully");
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
    return;
}

// ==========================================
// MAIN MENU
// ==========================================

while (true)
{
    Console.WriteLine("\n==================================");
    Console.WriteLine("       CYBERSENTINEL MENU");
    Console.WriteLine("==================================");

    Console.WriteLine("1. Register Log Source");
    Console.WriteLine("2. Add or Update Correlation Rule");
    Console.WriteLine("3. Ingest Security Event");
    Console.WriteLine("4. Evaluate Correlation");
    Console.WriteLine("5. Raise Incident");
    Console.WriteLine("6. Assign Incident");
    Console.WriteLine("7. Close Incident");
    Console.WriteLine("8. Suppress Log Source");
    Console.WriteLine("9. Unsuppress Log Source");
    Console.WriteLine("10. Register Analyst");
    Console.WriteLine("11. Simulate Security Events");
    Console.WriteLine("12. View All Clients");
    Console.WriteLine("13. View All Log Sources");
    Console.WriteLine("14. View All Analysts");
    Console.WriteLine("15. View All Correlation Rules");
    Console.WriteLine("16. View All Security Events");
    Console.WriteLine("17. View All Incidents");
    Console.WriteLine("18. View Dashboard Summary");
    Console.WriteLine("0. Exit");

    Console.Write("\nEnter your choice: ");

    string? input = Console.ReadLine();

    if (input == null)
    {
        return;
    }

    if (!int.TryParse(input, out int choice))
    {
        Console.WriteLine("Enter a valid number");
        continue;
    }

    try
    {
        switch (choice)
        {
            // ==========================================
            // CASE 1: REGISTER LOG SOURCE
            // ==========================================

            case 1:
            {
                Console.WriteLine("\nAvailable Clients:");

                foreach (Client client in service.GetAllClients())
                {
                    Console.WriteLine(
                        $"{client.ClientId} - {client.CompanyName}");
                }

                Console.Write("Enter Client ID: ");
                int clientId = int.Parse(Console.ReadLine()!);

                bool clientExists = service.GetAllClients()
                    .Any(c => c.ClientId == clientId);

                if (!clientExists)
                {
                    Console.WriteLine("Client not found");
                    break;
                }

                Console.Write("Enter Source Name: ");
                string sourceName = Console.ReadLine()!;

                Console.Write("Enter Source Type: ");
                string sourceType = Console.ReadLine()!;

                LogSource source = new LogSource(
                    1,
                    clientId,
                    sourceName,
                    sourceType);

                source.Status = "Active";

                service.RegisterLogSource(source);

                break;
            }

            // ==========================================
            // CASE 2: ADD OR UPDATE CORRELATION RULE
            // ==========================================

            case 2:
            {
                Console.WriteLine("1. Add New Rule");
                Console.WriteLine("2. Update Existing Rule");

                Console.Write("Enter operation: ");
                int operation = int.Parse(Console.ReadLine()!);

                int ruleId;

                if (operation == 1)
                {
                    // ID 0 tells the service to insert a new rule.
                    ruleId = 0;
                }
                else if (operation == 2)
                {
                    Console.Write("Enter Existing Rule ID: ");
                    ruleId = int.Parse(Console.ReadLine()!);

                    if (ruleId <= 0)
                    {
                        Console.WriteLine("Invalid Rule ID");
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid operation");
                    break;
                }

                Console.WriteLine("1. Threshold Rule");
                Console.WriteLine("2. Sequence Rule");

                Console.Write("Enter Rule Type: ");
                int ruleType = int.Parse(Console.ReadLine()!);

                Console.Write("Enter Rule Name: ");
                string ruleName = Console.ReadLine()!;

                Console.Write("Enter Pattern Description: ");
                string description = Console.ReadLine()!;

                Console.Write("Enter Window Seconds: ");
                int windowSeconds =
                    int.Parse(Console.ReadLine()!);

                Console.Write("Is Active (true/false): ");
                bool active = bool.Parse(Console.ReadLine()!);

                if (ruleType == 1)
                {
                    Console.Write("Enter Event Type: ");
                    string eventType = Console.ReadLine()!;

                    Console.Write("Enter Threshold: ");
                    int threshold =
                        int.Parse(Console.ReadLine()!);

                    ThresholdRule rule = new ThresholdRule(
                        ruleId,
                        ruleName,
                        description,
                        windowSeconds,
                        active,
                        eventType,
                        threshold);

                    service.UpdateCorrelationRule(rule);
                }
                else if (ruleType == 2)
                {
                    Console.Write("Enter Number of Events: ");
                    int count = int.Parse(Console.ReadLine()!);

                    if (count <= 0)
                    {
                        Console.WriteLine("Invalid event count");
                        break;
                    }

                    List<string> eventSequence = new();

                    for (int i = 0; i < count; i++)
                    {
                        Console.Write($"Enter Event {i + 1}: ");

                        eventSequence.Add(
                            Console.ReadLine()!);
                    }

                    SequenceRule rule = new SequenceRule(
                        ruleId,
                        ruleName,
                        description,
                        windowSeconds,
                        active,
                        eventSequence);

                    service.UpdateCorrelationRule(rule);
                }
                else
                {
                    Console.WriteLine("Invalid rule type");
                }

                break;
            }

            // ==========================================
            // CASE 3: INGEST SECURITY EVENT
            // ==========================================

            case 3:
            {
                Console.Write("Enter Source ID: ");
                int sourceId = int.Parse(Console.ReadLine()!);

                Console.WriteLine("\nAvailable Event Types:");

                foreach (string type in eventTypes)
                {
                    Console.WriteLine(type);
                }

                Console.Write("Enter Event Type: ");
                string eventType = Console.ReadLine()!;

                Console.WriteLine("Low / Medium / High / Critical");

                Console.Write("Enter Severity: ");
                string severity = Console.ReadLine()!;

                Console.Write("Enter Raw Message: ");
                string rawMessage = Console.ReadLine()!;

                service.IngestEvent(
                    sourceId,
                    eventType,
                    severity,
                    rawMessage,
                    DateTime.UtcNow);

                Console.WriteLine(
                    "Security event ingested successfully");

                break;
            }

            // ==========================================
            // CASE 4: EVALUATE CORRELATION
            // ==========================================

            case 4:
            {
                Console.Write("Enter Source ID: ");
                int sourceId = int.Parse(Console.ReadLine()!);

                service.EvaluateCorrelation(sourceId);

                Console.WriteLine(
                    "Correlation evaluation completed");

                break;
            }

            // ==========================================
            // CASE 5: RAISE INCIDENT
            // ==========================================

            case 5:
            {
                Console.Write("Enter Client ID: ");
                int clientId = int.Parse(Console.ReadLine()!);

                Console.Write("Enter Rule ID: ");
                int ruleId = int.Parse(Console.ReadLine()!);

                Console.Write("Enter Severity: ");
                string severity = Console.ReadLine()!;

                bool clientExists = service.GetAllClients()
                    .Any(c => c.ClientId == clientId);

                bool ruleExists = service.GetAllRules()
                    .Any(r => r.RuleId == ruleId);

                if (!clientExists)
                {
                    Console.WriteLine("Client not found");
                    break;
                }

                if (!ruleExists)
                {
                    Console.WriteLine(
                        "Rule not found or not configured");
                    break;
                }

                service.RaiseIncident(
                    clientId,
                    ruleId,
                    severity);

                break;
            }

            // ==========================================
            // CASE 6: ASSIGN INCIDENT
            // ==========================================

            case 6:
            {
                Console.Write("Enter Incident ID: ");
                int incidentId =
                    int.Parse(Console.ReadLine()!);

                Console.WriteLine("\nAvailable Analysts:");

                foreach (Analyst analyst in service.GetAllAnalysts())
                {
                    Console.WriteLine(
                        $"{analyst.AnalystId} - " +
                        $"{analyst.FirstName} {analyst.LastName}");
                }

                Console.Write("Enter Analyst ID: ");
                int analystId =
                    int.Parse(Console.ReadLine()!);

                service.AssignIncident(
                    incidentId,
                    analystId);

                break;
            }

            // ==========================================
            // CASE 7: CLOSE INCIDENT
            // ==========================================

            case 7:
            {
                Console.Write("Enter Incident ID: ");
                int incidentId =
                    int.Parse(Console.ReadLine()!);

                Console.Write("Enter Resolution Notes: ");
                string resolutionNotes =
                    Console.ReadLine()!;

                service.CloseIncident(
                    incidentId,
                    resolutionNotes);

                break;
            }

            // ==========================================
            // CASE 8: SUPPRESS LOG SOURCE
            // ==========================================

            case 8:
            {
                Console.Write("Enter Source ID: ");
                int sourceId =
                    int.Parse(Console.ReadLine()!);

                Console.Write("Enter Suppression Reason: ");
                string reason = Console.ReadLine()!;

                service.SuppressLogSource(
                    sourceId,
                    reason);

                break;
            }

            // ==========================================
            // CASE 9: UNSUPPRESS LOG SOURCE
            // ==========================================

            case 9:
            {
                Console.Write("Enter Source ID: ");
                int sourceId =
                    int.Parse(Console.ReadLine()!);

                service.UnsuppressLogSource(sourceId);

                break;
            }

            // ==========================================
            // CASE 10: REGISTER ANALYST
            // ==========================================

            case 10:
            {
                Console.Write("Enter First Name: ");
                string firstName = Console.ReadLine()!;

                Console.Write("Enter Last Name: ");
                string lastName = Console.ReadLine()!;

                Console.Write("Enter Email: ");
                string email = Console.ReadLine()!;

                Analyst analyst = new Analyst(
                    1,
                    firstName,
                    lastName,
                    email);

                service.RegisterAnalyst(analyst);

                break;
            }

            // ==========================================
            // CASE 11: SIMULATE SECURITY EVENTS
            // ==========================================

            case 11:
            {
                List<LogSource> sources =
                    service.GetAllLogSources();

                DateTime time =
                    DateTime.UtcNow.AddSeconds(-19);

                int generatedCount = 0;

                foreach (LogSource source in sources)
                {
                    if (source.Status == "Offline")
                    {
                        continue;
                    }

                    // Generate 13 random security events.

                    for (int i = 0; i < 13; i++)
                    {
                        string eventType =
                            eventTypes[
                                random.Next(eventTypes.Length)];

                        string severity =
                            severities[
                                random.Next(severities.Length)];

                        service.IngestEvent(
                            source.SourceId,
                            eventType,
                            severity,
                            eventType + " event detected",
                            time.AddSeconds(i));

                        generatedCount++;
                    }

                    // Generate 5 failed login events.

                    for (int i = 0; i < 5; i++)
                    {
                        service.IngestEvent(
                            source.SourceId,
                            "FailedLogin",
                            "High",
                            "Invalid password",
                            time.AddSeconds(13 + i));

                        generatedCount++;
                    }

                    // Generate successful login.

                    service.IngestEvent(
                        source.SourceId,
                        "SuccessfulLogin",
                        "Medium",
                        "Login successful",
                        time.AddSeconds(18));

                    generatedCount++;

                    // Generate privilege escalation.

                    service.IngestEvent(
                        source.SourceId,
                        "PrivilegeEscalation",
                        "Critical",
                        "Privilege changed",
                        time.AddSeconds(19));

                    generatedCount++;
                }

                Console.WriteLine(
                    "\nSimulation completed successfully");

                Console.WriteLine(
                    $"Total Generated Events: {generatedCount}");

                break;
            }

            // ==========================================
            // CASE 12: VIEW ALL CLIENTS
            // ==========================================

            case 12:
            {
                List<Client> clients =
                    service.GetAllClients();

                Console.WriteLine("\n===== CLIENTS =====");

                foreach (Client client in clients)
                {
                    Console.WriteLine(
                        $"Client ID: {client.ClientId} | " +
                        $"Company: {client.CompanyName}");
                }

                Console.WriteLine(
                    $"Total Clients: {clients.Count}");

                break;
            }

            // ==========================================
            // CASE 13: VIEW ALL LOG SOURCES
            // ==========================================

            case 13:
            {
                List<LogSource> sources =
                    service.GetAllLogSources();

                Console.WriteLine("\n===== LOG SOURCES =====");

                foreach (LogSource source in sources)
                {
                    Console.WriteLine(
                        $"Source ID: {source.SourceId} | " +
                        $"Client ID: {source.ClientId} | " +
                        $"Name: {source.SourceName} | " +
                        $"Type: {source.SourceType} | " +
                        $"Status: {source.Status}");
                }

                Console.WriteLine(
                    $"Total Log Sources: {sources.Count}");

                break;
            }

            // ==========================================
            // CASE 14: VIEW ALL ANALYSTS
            // ==========================================

            case 14:
            {
                List<Analyst> analysts =
                    service.GetAllAnalysts();

                Console.WriteLine("\n===== ANALYSTS =====");

                foreach (Analyst analyst in analysts)
                {
                    Console.WriteLine(
                        $"Analyst ID: {analyst.AnalystId} | " +
                        $"Name: {analyst.FirstName} " +
                        $"{analyst.LastName} | " +
                        $"Email: {analyst.Email}");
                }

                Console.WriteLine(
                    $"Total Analysts: {analysts.Count}");

                break;
            }

            // ==========================================
            // CASE 15: VIEW ALL CORRELATION RULES
            // ==========================================

            case 15:
            {
                List<CorrelationRule> rules =
                    service.GetAllRules();

                Console.WriteLine(
                    "\n===== CORRELATION RULES =====");

                foreach (CorrelationRule rule in rules)
                {
                    Console.WriteLine(
                        $"Rule ID: {rule.RuleId} | " +
                        $"Name: {rule.RuleName} | " +
                        $"Window: {rule.WindowSeconds} seconds | " +
                        $"Active: {rule.Active}");

                    Console.WriteLine(
                        $"Description: {rule.PatternDescription}");

                    if (rule is ThresholdRule tr)
                    {
                        Console.WriteLine("Type: Threshold");

                        Console.WriteLine(
                            $"Event Type: {tr.EventType}");

                        Console.WriteLine(
                            $"Threshold: {tr.Threshold}");
                    }
                    else if (rule is SequenceRule sr)
                    {
                        Console.WriteLine("Type: Sequence");

                        Console.WriteLine(
                            "Sequence: " +
                            string.Join(" -> ", sr.EventSequence));
                    }

                    Console.WriteLine("-----------------------");
                }

                Console.WriteLine(
                    $"Total Configured Rules: {rules.Count}");

                break;
            }

            // ==========================================
            // CASE 16: VIEW ALL SECURITY EVENTS
            // ==========================================

            case 16:
            {
                List<SecurityEvent> events =
                    service.GetAllEvents();

                Console.WriteLine(
                    "\n===== SECURITY EVENTS =====");

                if (events.Count == 0)
                {
                    Console.WriteLine("No security events found");
                    break;
                }

                foreach (SecurityEvent e in events)
                {
                    Console.WriteLine(
                        $"Event ID: {e.EventId} | " +
                        $"Source ID: {e.SourceId} | " +
                        $"Type: {e.EventType} | " +
                        $"Severity: {e.Severity} | " +
                        $"Time: {e.OccurredAt:yyyy-MM-dd HH:mm:ss}");
                }

                Console.WriteLine(
                    $"Total Security Events: {events.Count}");

                break;
            }

            // ==========================================
            // CASE 17: VIEW ALL INCIDENTS
            // ==========================================

            case 17:
            {
                List<Incident> incidents =
                    service.GetAllIncidents();

                Console.WriteLine("\n===== INCIDENTS =====");

                if (incidents.Count == 0)
                {
                    Console.WriteLine("No incidents found");
                    break;
                }

                foreach (Incident incident in incidents)
                {
                    Console.WriteLine(
                        $"Incident ID: {incident.IncidentId} | " +
                        $"Client ID: {incident.ClientId} | " +
                        $"Rule ID: {incident.RuleId} | " +
                        $"Severity: {incident.Severity} | " +
                        $"Status: {incident.Status} | " +
                        $"Analyst ID: " +
                        $"{incident.AssignedAnalystId?.ToString()
                            ?? "Not Assigned"}");
                }

                Console.WriteLine(
                    $"Total Incidents: {incidents.Count}");

                break;
            }

            // ==========================================
            // CASE 18: DASHBOARD SUMMARY
            // ==========================================

            case 18:
            {
                List<Client> clients =
                    service.GetAllClients();

                List<LogSource> sources =
                    service.GetAllLogSources();

                List<Analyst> analysts =
                    service.GetAllAnalysts();

                List<CorrelationRule> rules =
                    service.GetAllRules();

                List<SecurityEvent> events =
                    service.GetAllEvents();

                List<Incident> incidents =
                    service.GetAllIncidents();

                Console.WriteLine("\n==================================");
                Console.WriteLine("       CYBERSENTINEL DASHBOARD");
                Console.WriteLine("==================================");

                Console.WriteLine(
                    $"Total Clients: {clients.Count}");

                Console.WriteLine(
                    $"Total Log Sources: {sources.Count}");

                Console.WriteLine(
                    $"Active Sources: " +
                    $"{sources.Count(s => s.Status == "Active")}");

                Console.WriteLine(
                    $"Offline Sources: " +
                    $"{sources.Count(s => s.Status == "Offline")}");

                Console.WriteLine(
                    $"Total Analysts: {analysts.Count}");

                Console.WriteLine(
                    $"Configured Rules: {rules.Count}");

                Console.WriteLine(
                    $"Active Rules: " +
                    $"{rules.Count(r => r.Active)}");

                Console.WriteLine(
                    $"Total Security Events: {events.Count}");

                Console.WriteLine(
                    $"Total Incidents: {incidents.Count}");

                Console.WriteLine(
                    $"Open Incidents: " +
                    $"{incidents.Count(i => i.Status == "Open")}");

                Console.WriteLine(
                    $"Assigned Incidents: " +
                    $"{incidents.Count(i => i.Status == "Assigned")}");

                Console.WriteLine(
                    $"Closed Incidents: " +
                    $"{incidents.Count(i => i.Status == "Closed")}");

                Console.WriteLine(
                    $"Critical Unresolved Incidents: " +
                    $"{incidents.Count(i =>
                        i.Severity == "Critical" &&
                        i.Status != "Closed")}");

                break;
            }

            // ==========================================
            // CASE 0: EXIT
            // ==========================================

            case 0:
            {
                Console.WriteLine("Exiting CyberSentinel...");
                return;
            }

            default:
            {
                Console.WriteLine("Invalid menu choice");
                break;
            }
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("Invalid input format");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
}
>>>>>>> 42710c81d00045ea25c82fd43ea711dac493d3b4
