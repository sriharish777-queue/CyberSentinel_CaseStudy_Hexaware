using System;
using System.Collections.Generic;
using System.Linq;
using Entity;
using Services;

namespace Main
{
    public class MainModule
    {
        private readonly ICyberSentinelService service;

        public MainModule(ICyberSentinelService service)
        {
            this.service = service;
        }

        // =====================================
        // MAIN MENU
        // =====================================

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n===== CYBERSENTINEL =====");
                Console.WriteLine("1. Client Operations");
                Console.WriteLine("2. Analyst Operations");
                Console.WriteLine("3. Log Source Operations");
                Console.WriteLine("4. Correlation Rule Operations");
                Console.WriteLine("5. Security Event Operations");
                Console.WriteLine("6. Incident Operations");
                Console.WriteLine("7. Analytics");
                Console.WriteLine("8. Real-Time Processing");
                Console.WriteLine("9. SOC Dashboard");
                Console.WriteLine("0. Exit");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            ClientOperations();
                            break;

                        case 2:
                            AnalystOperations();
                            break;

                        case 3:
                            LogSourceOperations();
                            break;

                        case 4:
                            CorrelationRuleOperations();
                            break;

                        case 5:
                            SecurityEventOperations();
                            break;

                        case 6:
                            IncidentOperations();
                            break;

                        case 7:
                            AnalyticsOperations();
                            break;

                        case 8:
                            RealTimeOperations();
                            break;

                        case 9:
                            ViewSocDashboard();
                            break;

                        case 0:
                            Console.WriteLine(
                                "Thank you for using CyberSentinel");
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // CLIENT OPERATIONS MENU
        // =====================================

        private void ClientOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== CLIENT OPERATIONS =====");
                Console.WriteLine("1. Register Client");
                Console.WriteLine("2. View All Clients");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            RegisterClient();
                            break;

                        case 2:
                            ViewClients();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // ANALYST OPERATIONS MENU
        // =====================================

        private void AnalystOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== ANALYST OPERATIONS =====");
                Console.WriteLine("1. Register Analyst");
                Console.WriteLine("2. View All Analysts");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            RegisterAnalyst();
                            break;

                        case 2:
                            ViewAnalysts();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // LOG SOURCE OPERATIONS MENU
        // =====================================

        private void LogSourceOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== LOG SOURCE OPERATIONS =====");
                Console.WriteLine("1. Register Log Source");
                Console.WriteLine("2. View All Log Sources");
                Console.WriteLine("3. Suppress Log Source");
                Console.WriteLine("4. Unsuppress Log Source");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            RegisterLogSource();
                            break;

                        case 2:
                            ViewLogSources();
                            break;

                        case 3:
                            SuppressLogSource();
                            break;

                        case 4:
                            UnsuppressLogSource();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // CORRELATION RULE OPERATIONS MENU
        // =====================================

        private void CorrelationRuleOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== CORRELATION RULE OPERATIONS =====");
                Console.WriteLine("1. Update Correlation Rule");
                Console.WriteLine("2. View Correlation Rules");
                Console.WriteLine("3. Evaluate Correlation");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            UpdateCorrelationRule();
                            break;

                        case 2:
                            ViewCorrelationRules();
                            break;

                        case 3:
                            EvaluateCorrelation();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // SECURITY EVENT OPERATIONS MENU
        // =====================================

        private void SecurityEventOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== SECURITY EVENT OPERATIONS =====");
                Console.WriteLine("1. Ingest Security Event");
                Console.WriteLine("2. Simulate Security Events");
                Console.WriteLine("3. View All Security Events");
                Console.WriteLine("4. View Events By Source ID");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            IngestEvent();
                            break;

                        case 2:
                            SimulateEvents();
                            break;

                        case 3:
                            ViewSecurityEvents();
                            break;

                        case 4:
                            ViewEventsBySource();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // INCIDENT OPERATIONS MENU
        // =====================================

        private void IncidentOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== INCIDENT OPERATIONS =====");
                Console.WriteLine("1. Raise Incident");
                Console.WriteLine("2. Assign Incident");
                Console.WriteLine("3. Close Incident");
                Console.WriteLine("4. View All Incidents");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            RaiseIncident();
                            break;

                        case 2:
                            AssignIncident();
                            break;

                        case 3:
                            CloseIncident();
                            break;

                        case 4:
                            DisplayIncidents();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // ANALYTICS MENU
        // =====================================

        private void AnalyticsOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== ANALYTICS =====");
                Console.WriteLine("1. Get Sources By Status");
                Console.WriteLine("2. Incident Count By Severity");
                Console.WriteLine("3. Get Silent Sources");
                Console.WriteLine("4. Most Affected Clients");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            GetSourcesByStatus();
                            break;

                        case 2:
                            GetIncidentCountBySeverity();
                            break;

                        case 3:
                            GetSilentSources();
                            break;

                        case 4:
                            GetMostAffectedClients();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // REAL-TIME PROCESSING MENU
        // =====================================

        private void RealTimeOperations()
        {
            while (true)
            {
                Console.WriteLine("\n===== REAL-TIME PROCESSING =====");
                Console.WriteLine("1. Real-Time Event Simulation");
                Console.WriteLine("2. Client Threat Summary");
                Console.WriteLine("0. Back to Main Menu");

                Console.Write("Enter your choice: ");

                string? input = Console.ReadLine();

                if (input == null)
                    return;

                try
                {
                    int choice = int.Parse(input);

                    switch (choice)
                    {
                        case 1:
                            RunRealTimeSimulation();
                            break;

                        case 2:
                            ViewClientThreatSummary();
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // =====================================
        // REGISTER CLIENT
        // =====================================

        private void RegisterClient()
        {
            Console.WriteLine("\n===== REGISTER CLIENT =====");

            Console.Write("Enter Company Name: ");
            string companyName = Console.ReadLine() ?? "";

            Client client = new Client
            {
                CompanyName = companyName
            };

            int clientId = service.RegisterClient(client);

            Console.WriteLine("Client registered successfully.");
            Console.WriteLine($"Client ID: {clientId}");
            Console.WriteLine($"Company Name: {client.CompanyName}");
        }

        // =====================================
        // VIEW ALL CLIENTS
        // =====================================

        private void ViewClients()
        {
            List<Client> clients = service.ViewClients();

            Console.WriteLine("\n===== CLIENTS =====");

            if (clients.Count == 0)
            {
                Console.WriteLine("No clients available");
                return;
            }

            foreach (Client client in clients)
            {
                Console.WriteLine(
                    $"Client ID: {client.ClientId} | " +
                    $"Company: {client.CompanyName}");
            }
        }

        // =====================================
        // REGISTER ANALYST
        // =====================================

        private void RegisterAnalyst()
        {
            Console.Write("Enter First Name: ");
            string firstName = Console.ReadLine()!;

            Console.Write("Enter Last Name: ");
            string lastName = Console.ReadLine()!;

            Console.Write("Enter Email: ");
            string email = Console.ReadLine()!;

            Analyst analyst = new Analyst
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email
            };

            int analystId = service.RegisterAnalyst(analyst);

            Console.WriteLine("Analyst registered successfully");
            Console.WriteLine("Generated Analyst ID: " + analystId);
        }

        // =====================================
        // VIEW ALL ANALYSTS
        // =====================================

        private void ViewAnalysts()
        {
            List<Analyst> analysts = service.ViewAnalysts();

            Console.WriteLine("\n===== ANALYSTS =====");

            if (analysts.Count == 0)
            {
                Console.WriteLine("No analysts available");
                return;
            }

            foreach (Analyst analyst in analysts)
            {
                Console.WriteLine(
                    $"Analyst ID: {analyst.AnalystId} | " +
                    $"Name: {analyst.FirstName} {analyst.LastName} | " +
                    $"Email: {analyst.Email}");
            }
        }

        // =====================================
        // REGISTER LOG SOURCE
        // =====================================

        private void RegisterLogSource()
        {
            ViewClients();

            Console.Write("Enter Client ID: ");
            int clientId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Source Name: ");
            string sourceName = Console.ReadLine()!;

            Console.Write("Enter Source Type: ");
            string sourceType = Console.ReadLine()!;

            LogSource source = new LogSource
            {
                ClientId = clientId,
                SourceName = sourceName,
                SourceType = sourceType,
                Status = "Active"
            };

            int sourceId = service.RegisterLogSource(source);

            Console.WriteLine("Log source registered successfully");
            Console.WriteLine("Generated Source ID: " + sourceId);
        }

        // =====================================
        // VIEW ALL LOG SOURCES
        // =====================================

        private void ViewLogSources()
        {
            List<LogSource> sources = service.ViewLogSources();

            Console.WriteLine("\n===== LOG SOURCES =====");

            DisplaySources(sources);
        }

        // =====================================
        // SUPPRESS LOG SOURCE
        // =====================================

        private void SuppressLogSource()
        {
            ViewLogSources();

            Console.Write("Enter Source ID: ");
            int sourceId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Suppression Reason: ");
            string reason = Console.ReadLine()!;

            service.SuppressLogSource(sourceId, reason);

            Console.WriteLine("Log source suppressed successfully");
        }

        // =====================================
        // UNSUPPRESS LOG SOURCE
        // =====================================

        private void UnsuppressLogSource()
        {
            ViewLogSources();

            Console.Write("Enter Source ID: ");
            int sourceId = Convert.ToInt32(Console.ReadLine());

            service.UnsuppressLogSource(sourceId);

            Console.WriteLine("Log source activated successfully");
        }

        // =====================================
        // UPDATE CORRELATION RULE
        // =====================================

        private void UpdateCorrelationRule()
        {
            List<CorrelationRule> rules =
                service.ViewCorrelationRules();

            if (rules.Count == 0)
            {
                Console.WriteLine("No correlation rules available");
                return;
            }

            foreach (CorrelationRule item in rules)
            {
                Console.WriteLine(
                    $"{item.RuleId} - {item.RuleName}");
            }

            Console.Write("Enter Rule ID: ");
            int ruleId = Convert.ToInt32(Console.ReadLine());

            CorrelationRule? rule =
                rules.FirstOrDefault(r => r.RuleId == ruleId);

            if (rule == null)
            {
                Console.WriteLine("Rule not found");
                return;
            }

            Console.WriteLine("Current Rule Name: " + rule.RuleName);
            Console.WriteLine("Current Window: " + rule.WindowSeconds);

            Console.Write("Enter New Window Seconds: ");
            int windowSeconds = Convert.ToInt32(Console.ReadLine());

            if (windowSeconds <= 0)
            {
                Console.WriteLine("Invalid window duration");
                return;
            }

            Console.Write("Is Rule Active (true/false): ");
            bool active = Convert.ToBoolean(Console.ReadLine());

            rule.WindowSeconds = windowSeconds;
            rule.Active = active;

            service.UpdateCorrelationRule(rule);

            Console.WriteLine("Correlation rule updated successfully");
        }

        // =====================================
        // VIEW CORRELATION RULES
        // =====================================

        private void ViewCorrelationRules()
        {
            List<CorrelationRule> rules =
                service.ViewCorrelationRules();

            Console.WriteLine("\n===== CORRELATION RULES =====");

            if (rules.Count == 0)
            {
                Console.WriteLine("No correlation rules available");
                return;
            }

            foreach (CorrelationRule rule in rules)
            {
                Console.WriteLine(
                    $"Rule ID: {rule.RuleId} | " +
                    $"Name: {rule.RuleName} | " +
                    $"Type: {rule.GetType().Name} | " +
                    $"Description: {rule.PatternDescription} | " +
                    $"Window: {rule.WindowSeconds}s | " +
                    $"Active: {rule.Active}");
            }
        }

        // =====================================
        // EVALUATE CORRELATION
        // =====================================

        private void EvaluateCorrelation()
        {
            ViewLogSources();

            Console.Write("Enter Source ID: ");
            int sourceId = Convert.ToInt32(Console.ReadLine());

            string result = service.EvaluateCorrelation(sourceId);

            Console.WriteLine(result);
        }

        // =====================================
        // INGEST SECURITY EVENT
        // =====================================

        private void IngestEvent()
        {
            ViewLogSources();

            Console.Write("Enter Source ID: ");
            int sourceId = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\nAvailable Event Types:");

            Console.WriteLine("FailedLogin");
            Console.WriteLine("SuccessfulLogin");
            Console.WriteLine("UnauthorizedAccess");
            Console.WriteLine("FileAccess");
            Console.WriteLine("DataTransfer");
            Console.WriteLine("MalwareDetected");
            Console.WriteLine("PrivilegeEscalation");

            Console.Write("Enter Event Type: ");
            string eventType = Console.ReadLine()!;

            Console.Write("Enter Severity (Low/Medium/High/Critical): ");
            string severity = Console.ReadLine()!;

            Console.Write("Enter Raw Message: ");
            string rawMessage = Console.ReadLine()!;

            service.IngestEvent(
                sourceId,
                eventType,
                severity,
                rawMessage,
                DateTime.UtcNow);

            Console.WriteLine("Event ingestion request completed");
        }

        // =====================================
        // SIMULATE SECURITY EVENTS
        // =====================================

        private void SimulateEvents()
        {
            Console.WriteLine("Simulating security events...");

            int count = service.SimulateEvents();

            Console.WriteLine("Simulation completed successfully");
            Console.WriteLine("Total Events Generated: " + count);
        }

        // =====================================
        // VIEW ALL SECURITY EVENTS
        // =====================================

        private void ViewSecurityEvents()
        {
            List<SecurityEvent> events =
                service.ViewSecurityEvents();

            DisplaySecurityEvents(events);
        }

        // =====================================
        // VIEW EVENTS BY SOURCE ID
        // =====================================

        private void ViewEventsBySource()
        {
            ViewLogSources();

            Console.Write("Enter Source ID: ");
            int sourceId = Convert.ToInt32(Console.ReadLine());

            List<SecurityEvent> events =
                service.ViewEventsBySource(sourceId);

            Console.WriteLine(
                $"\nSecurity Events for Source ID: {sourceId}");

            DisplaySecurityEvents(events);
        }

        // =====================================
        // RAISE INCIDENT
        // =====================================

        private void RaiseIncident()
        {
            ViewClients();
            ViewCorrelationRules();

            Console.Write("Enter Client ID: ");
            int clientId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Rule ID: ");
            int ruleId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Severity (Low/Medium/High/Critical): ");
            string severity = Console.ReadLine()!;

            int incidentId = service.RaiseIncident(
                clientId,
                ruleId,
                severity);

            Console.WriteLine("Incident raised successfully");
            Console.WriteLine("Generated Incident ID: " + incidentId);
        }

        // =====================================
        // ASSIGN INCIDENT
        // =====================================

        private void AssignIncident()
        {
            DisplayIncidents();
            ViewAnalysts();

            Console.Write("Enter Incident ID: ");
            int incidentId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Analyst ID: ");
            int analystId = Convert.ToInt32(Console.ReadLine());

            service.AssignIncident(incidentId, analystId);

            Console.WriteLine("Incident assigned successfully");
        }

        // =====================================
        // CLOSE INCIDENT
        // =====================================

        private void CloseIncident()
        {
            DisplayIncidents();

            Console.Write("Enter Incident ID: ");
            int incidentId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Resolution Notes: ");
            string resolutionNotes = Console.ReadLine()!;

            service.CloseIncident(
                incidentId,
                resolutionNotes);

            Console.WriteLine("Incident closed successfully");
        }

        // =====================================
        // GET SOURCES BY STATUS
        // =====================================

        private void GetSourcesByStatus()
        {
            Console.Write("Enter Status (Active/Offline/Suppressed): ");

            string status = Console.ReadLine()!.Trim();

            if (status.Equals(
                "Active",
                StringComparison.OrdinalIgnoreCase))
            {
                status = "Active";
            }
            else if (status.Equals(
                "Offline",
                StringComparison.OrdinalIgnoreCase))
            {
                status = "Offline";
            }
            else if (status.Equals(
                "Suppressed",
                StringComparison.OrdinalIgnoreCase))
            {
                status = "Suppressed";
            }
            else
            {
                Console.WriteLine("Invalid status");
                return;
            }

            List<LogSource> sources =
                service.ViewLogSources();

            List<LogSource> result =
                service.GetSourcesByStatus(sources, status);

            Console.WriteLine(
                $"\n===== {status.ToUpper()} SOURCES =====");

            DisplaySources(result);

            Console.WriteLine(
                "Total matching sources: " + result.Count);
        }

        // =====================================
        // INCIDENT COUNT BY SEVERITY
        // =====================================

        private void GetIncidentCountBySeverity()
        {
            List<Incident> incidents =
                service.ViewIncidents();

            Dictionary<string, int> result =
                service.GetIncidentCountBySeverity(incidents);

            Console.WriteLine(
                "\n===== INCIDENT COUNT BY SEVERITY =====");

            if (result.Count == 0)
            {
                Console.WriteLine("No incidents available");
                return;
            }

            foreach (var item in result)
            {
                Console.WriteLine(
                    $"{item.Key} : {item.Value}");
            }

            Console.WriteLine(
                "Total Incidents: " + incidents.Count);
        }

        // =====================================
        // GET SILENT SOURCES
        // =====================================

        private void GetSilentSources()
        {
            List<LogSource> sources =
                service.ViewLogSources();

            Dictionary<int, DateTime> lastEventTime =
                service.GetLastEventTimes();

            TimeSpan staleAfter =
                TimeSpan.FromMinutes(5);

            List<LogSource> result =
                service.GetSilentSources(
                    sources,
                    lastEventTime,
                    staleAfter);

            Console.WriteLine("\n===== SILENT SOURCES =====");

            if (result.Count == 0)
            {
                Console.WriteLine("No silent sources found");
                return;
            }

            foreach (LogSource source in result)
            {
                string lastTime =
                    lastEventTime.TryGetValue(
                        source.SourceId,
                        out DateTime time)
                    ? time.ToString("yyyy-MM-dd HH:mm:ss")
                    : "Not available";

                Console.WriteLine(
                    $"Source ID: {source.SourceId} | " +
                    $"Name: {source.SourceName} | " +
                    $"Status: {source.Status} | " +
                    $"Last Event: {lastTime}");
            }

            Console.WriteLine(
                "Total Silent Sources: " + result.Count);
        }

        // =====================================
        // MOST AFFECTED CLIENTS
        // =====================================

        private void GetMostAffectedClients()
        {
            Console.Write("Enter Top N Clients: ");

            if (!int.TryParse(
                Console.ReadLine(),
                out int topN) || topN <= 0)
            {
                Console.WriteLine("Enter a positive number");
                return;
            }

            List<Client> clients =
                service.ViewClients();

            List<Incident> incidents =
                service.ViewIncidents();

            List<ClientIncidentSummary> result =
                service.GetMostAffectedClients(
                    clients,
                    incidents,
                    topN);

            Console.WriteLine("\n===== MOST AFFECTED CLIENTS =====");

            if (result.Count == 0)
            {
                Console.WriteLine("No clients with open incidents");
                return;
            }

            int rank = 1;

            foreach (ClientIncidentSummary item in result)
            {
                Console.WriteLine(
                    $"{rank}. " +
                    $"Client ID: {item.ClientId} | " +
                    $"Company: {item.CompanyName} | " +
                    $"Open Incidents: {item.IncidentCount}");

                rank++;
            }
        }

        // =====================================
        // REAL-TIME EVENT SIMULATION
        // =====================================

        private void RunRealTimeSimulation()
        {
            Console.Write("Enter simulation duration in seconds: ");

            if (!int.TryParse(
                Console.ReadLine(),
                out int duration) || duration <= 0)
            {
                Console.WriteLine("Enter a valid positive duration");
                return;
            }

            Console.Write("Enter number of workers: ");

            if (!int.TryParse(
                Console.ReadLine(),
                out int workers) || workers <= 0)
            {
                Console.WriteLine("Enter a valid positive worker count");
                return;
            }

            service.RunSimulationAsync(duration, workers)
                .GetAwaiter()
                .GetResult();
        }

        // =====================================
        // CLIENT THREAT SUMMARY
        // =====================================

        private void ViewClientThreatSummary()
        {
            Console.WriteLine(
                "\nCalculating client threat summaries...");

            List<ClientThreatSummary> summaries =
                service.GetClientThreatSummariesAsync()
                    .GetAwaiter()
                    .GetResult();

            Console.WriteLine(
                "\n===== CLIENT THREAT SUMMARY =====");

            if (summaries.Count == 0)
            {
                Console.WriteLine("No clients available");
                return;
            }

            foreach (ClientThreatSummary summary in summaries)
            {
                Console.WriteLine(
                    $"Client ID: {summary.ClientId}");

                Console.WriteLine(
                    $"Company: {summary.CompanyName}");

                Console.WriteLine(
                    $"Open Incidents: {summary.OpenIncidentCount}");

                Console.WriteLine(
                    $"Critical Incidents: {summary.CriticalIncidentCount}");

                Console.WriteLine(
                    $"Total Events: {summary.TotalEventCount}");

                Console.WriteLine(
                    $"Active Sources: {summary.ActiveSourceCount}");

                Console.WriteLine(
                    $"Offline Sources: {summary.OfflineSourceCount}");

                Console.WriteLine(
                    "------------------------------------------");
            }

            Console.WriteLine(
                $"Total Clients: {summaries.Count}");

            Console.WriteLine(
                $"Total Security Events: " +
                summaries.Sum(s => s.TotalEventCount));

            Console.WriteLine(
                $"Total Open Incidents: " +
                summaries.Sum(s => s.OpenIncidentCount));
        }

        // =====================================
        // SOC DASHBOARD
        // =====================================

        private void ViewSocDashboard()
        {
            var summaries =
                service.GetClientThreatSummariesAsync()
                    .GetAwaiter()
                    .GetResult();

            var incidents = service.ViewIncidents();

            Console.WriteLine("\n===== SOC DASHBOARD (UTC) =====");

            Console.WriteLine(
                $"Average events/sec (last minute): " +
                $"{summaries.Sum(s => s.EventsLastMinute) / 60.0:F2}");

            Console.WriteLine("\n===== CLIENT SUMMARIES =====");

            foreach (var s in summaries)
            {
                Console.WriteLine(
                    $"{s.CompanyName}: " +
                    $"open={s.OpenIncidentCount}, " +
                    $"total events={s.TotalEventCount}, " +
                    $"last minute={s.EventsLastMinute}");
            }

            Console.WriteLine("\nFive latest incidents:");

            foreach (var i in incidents
                .OrderByDescending(i => i.RaisedAt)
                .Take(5))
            {
                Console.WriteLine(
                    $"#{i.IncidentId} | " +
                    $"{i.Severity} | " +
                    $"{i.Status} | " +
                    $"{i.RaisedAt:u}");
            }

            Console.WriteLine("\nUnassigned open incidents (age):");

            foreach (var i in incidents.Where(
                i => i.Status == "Open" &&
                     i.AssignedAnalystId == null))
            {
                Console.WriteLine(
                    $"#{i.IncidentId}: " +
                    $"{Math.Max(0, (DateTime.UtcNow - i.RaisedAt).TotalMinutes):F1} minutes");
            }

            Console.WriteLine(
                "\nUse Incident Operations to assign or close incidents.");

            Console.WriteLine(
                "Select SOC Dashboard again to refresh.");
        }

        // =====================================
        // DISPLAY LOG SOURCES
        // =====================================

        private void DisplaySources(List<LogSource> sources)
        {
            if (sources.Count == 0)
            {
                Console.WriteLine("No log sources available");
                return;
            }

            foreach (LogSource source in sources)
            {
                Console.WriteLine(
                    $"Source ID: {source.SourceId} | " +
                    $"Client ID: {source.ClientId} | " +
                    $"Name: {source.SourceName} | " +
                    $"Type: {source.SourceType} | " +
                    $"Status: {source.Status}");
            }
        }

        // =====================================
        // DISPLAY SECURITY EVENTS
        // =====================================

        private void DisplaySecurityEvents(
            List<SecurityEvent> events)
        {
            Console.WriteLine("\n===== SECURITY EVENTS =====");

            if (events.Count == 0)
            {
                Console.WriteLine("No security events found.");
                return;
            }

            foreach (SecurityEvent securityEvent in events)
            {
                Console.WriteLine(
                    $"Event ID    : {securityEvent.EventId}");

                Console.WriteLine(
                    $"Source ID   : {securityEvent.SourceId}");

                Console.WriteLine(
                    $"Event Type  : {securityEvent.EventType}");

                Console.WriteLine(
                    $"Severity    : {securityEvent.Severity}");

                Console.WriteLine(
                    $"Raw Message : {securityEvent.RawMessage}");

                Console.WriteLine(
                    $"Occurred At : {securityEvent.OccurredAt:u}");

                Console.WriteLine(
                    "------------------------------------");
            }

            Console.WriteLine($"Total Events: {events.Count}");
        }

        // =====================================
        // DISPLAY INCIDENTS
        // =====================================

        private void DisplayIncidents()
        {
            List<Incident> incidents =
                service.ViewIncidents();

            Console.WriteLine("\n===== INCIDENTS =====");

            if (incidents.Count == 0)
            {
                Console.WriteLine("No incidents available");
                return;
            }

            foreach (Incident incident in incidents)
            {
                Console.WriteLine(
                    $"Incident ID: {incident.IncidentId} | " +
                    $"Client ID: {incident.ClientId} | " +
                    $"Rule ID: {incident.RuleId} | " +
                    $"Severity: {incident.Severity} | " +
                    $"Status: {incident.Status} | " +
                    $"Assigned Analyst: " +
                    $"{incident.AssignedAnalystId?.ToString() ?? "Unassigned"}");
            }
        }
    }
}