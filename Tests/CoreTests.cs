using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using Moq;
using Entity;
using Dao;
using Exceptions;
using Services.Analytics;
using Services.InMemory;
using Services.Operations;
using Services.Processing;

namespace CyberSentinel.Tests;

[TestFixture]
public class CyberSentinelTestCases
{
    private readonly DateTime baseTime =
        new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private SecurityEvent CreateEvent(
        int seconds,
        string eventType = "FailedLogin",
        int sourceId = 1)
    {
        return new SecurityEvent
        {
            SourceId = sourceId,
            EventType = eventType,
            OccurredAt = baseTime.AddSeconds(seconds),
            RawMessage = "Test security event",
            Severity = "Low"
        };
    }

    private ThresholdRule CreateThresholdRule(bool active = true)
    {
        return new ThresholdRule(
            1,
            "Failed Login Detection",
            "Detect repeated failed login attempts",
            10,
            active,
            "FailedLogin",
            2);
    }

    private SequenceRule CreateSequenceRule(bool active = true)
    {
        List<string> eventSequence = new List<string>
        {
            "FailedLogin",
            "SuccessfulLogin"
        };

        return new SequenceRule(
            2,
            "Login Sequence Detection",
            "Failed login followed by successful login",
            10,
            active,
            eventSequence);
    }

    private IngestEventService CreateIngestService(
        Mock<ICyberSentinelDao> mockDao)
    {
        EventStore eventStore = new EventStore();

        CorrelationState state = new CorrelationState();

        RaiseIncidentService raiseIncidentService =
            new RaiseIncidentService(mockDao.Object);

        EvaluateCorrelationService correlationService =
            new EvaluateCorrelationService(
                mockDao.Object,
                raiseIncidentService,
                eventStore,
                state);

        return new IngestEventService(
            mockDao.Object,
            correlationService,
            eventStore,
            state);
    }

    private Mock<ICyberSentinelDao> CreateActiveDao()
    {
        var mock = new Mock<ICyberSentinelDao>();

        mock.Setup(d => d.GetLogSourceById(1))
            .Returns(new LogSource(
                1, 1, "Firewall", "Firewall"));

        mock.Setup(d => d.GetEventsBySource(1))
            .Returns(new List<SecurityEvent>());

        mock.Setup(d => d.GetAllCorrelationRules())
            .Returns(new List<CorrelationRule>
            {
                CreateSequenceRule()
            });

        mock.Setup(d => d.ClientExists(1))
            .Returns(true);

        mock.Setup(d => d.CorrelationRuleExists(2))
            .Returns(true);

        mock.Setup(d =>
            d.InsertSecurityEvent(It.IsAny<SecurityEvent>()))
            .Returns(1L);

        mock.Setup(d =>
            d.InsertIncident(It.IsAny<Incident>()))
            .Returns(1);

        return mock;
    }


    // TC01: Benign event ingestion

    [Test]
    public void TC01_BenignEvent_ShouldPersistWithoutIncident()
    {
        var mock = CreateActiveDao();

        IngestEventService service =
            CreateIngestService(mock);

        Assert.DoesNotThrow(() =>
            service.IngestEvent(
                1,
                "FileAccess",
                "Low",
                "Benign event",
                DateTime.UtcNow));

        mock.Verify(
            d => d.InsertSecurityEvent(
                It.IsAny<SecurityEvent>()),
            Times.Once());

        mock.Verify(
            d => d.InsertIncident(
                It.IsAny<Incident>()),
            Times.Never());
    }

    [Test]
    public void TC01_EmptyEventType_ShouldRejectIngestion()
    {
        var mock = CreateActiveDao();

        var service = CreateIngestService(mock);

        Assert.Throws<ArgumentException>(() =>
            service.IngestEvent(
                1,
                "",
                "Low",
                "Test",
                DateTime.UtcNow));

        mock.Verify(
            d => d.InsertSecurityEvent(
                It.IsAny<SecurityEvent>()),
            Times.Never());
    }


    // TC02: Attack sequence detection

    [Test]
    public void TC02_CorrectSequence_ShouldRaiseIncident()
    {
        var mock = CreateActiveDao();

        var service = CreateIngestService(mock);

        DateTime time = DateTime.UtcNow;

        service.IngestEvent(
            1, "FailedLogin", "High", "Test", time);

        service.IngestEvent(
            1, "SuccessfulLogin", "High",
            "Test", time.AddSeconds(1));

        mock.Verify(
            d => d.InsertIncident(
                It.IsAny<Incident>()),
            Times.Once());
    }

    [Test]
    public void TC02_ReversedSequence_ShouldNotRaiseIncident()
    {
        var mock = CreateActiveDao();

        var service = CreateIngestService(mock);

        DateTime time = DateTime.UtcNow;

        service.IngestEvent(
            1, "SuccessfulLogin", "High", "Test", time);

        service.IngestEvent(
            1, "FailedLogin", "High",
            "Test", time.AddSeconds(1));

        mock.Verify(
            d => d.InsertIncident(
                It.IsAny<Incident>()),
            Times.Never());
    }


    // TC03: Time window boundary testing

    [Test]
    public void TC03_AtWindowBoundary_ShouldRaiseIncident()
    {
        var mock = CreateActiveDao();

        var service = CreateIngestService(mock);

        DateTime time = DateTime.UtcNow;

        service.IngestEvent(
            1, "FailedLogin", "High", "Test", time);

        service.IngestEvent(
            1, "SuccessfulLogin", "High",
            "Test", time.AddSeconds(10));

        mock.Verify(
            d => d.InsertIncident(
                It.IsAny<Incident>()),
            Times.Once());
    }

    [Test]
    public void TC03_OutsideWindow_ShouldNotRaiseIncident()
    {
        var mock = CreateActiveDao();

        var service = CreateIngestService(mock);

        DateTime time = DateTime.UtcNow;

        service.IngestEvent(
            1, "FailedLogin", "High", "Test", time);

        service.IngestEvent(
            1, "SuccessfulLogin", "High",
            "Test", time.AddSeconds(11));

        mock.Verify(
            d => d.InsertIncident(
                It.IsAny<Incident>()),
            Times.Never());
    }


    // TC04: Silent source monitoring

    [Test]
    public void TC04_SilentSource_ShouldRaiseAlert()
    {
        var mock = CreateActiveDao();

        var source = new LogSource(
            1, 1, "Firewall", "Firewall");

        var rule = new ThresholdRule(
            2,
            "Silent Source Detection",
            "Silent source",
            300,
            false,
            "SourceSilent",
            1);

        mock.Setup(d => d.GetAllLogSources())
            .Returns(new List<LogSource> { source });

        mock.Setup(d => d.GetAllCorrelationRules())
            .Returns(new List<CorrelationRule> { rule });

        var e = CreateEvent(0);

        e.OccurredAt = DateTime.UtcNow.AddMinutes(-6);

        mock.Setup(d => d.GetEventsBySource(1))
            .Returns(new List<SecurityEvent> { e });

        var state = new CorrelationState();

        var raise = new RaiseIncidentService(mock.Object);

        var evaluate = new EvaluateCorrelationService(
            mock.Object,
            raise,
            new EventStore(),
            state);

        var monitor = new SilentSourceMonitor(
            mock.Object,
            state,
            evaluate,
            raise);

        monitor.SweepSilentSources();

        mock.Verify(
            d => d.InsertIncident(
                It.IsAny<Incident>()),
            Times.Once());

        mock.Verify(
            d => d.UpdateLogSourceStatus(1, "Offline"),
            Times.Once());
    }

    [Test]
    public void TC04_RecentSource_ShouldNotRaiseAlert()
    {
        var mock = CreateActiveDao();

        var source = new LogSource(
            1, 1, "Firewall", "Firewall");

        var rule = new ThresholdRule(
            2,
            "Silent Source Detection",
            "Silent source",
            300,
            false,
            "SourceSilent",
            1);

        mock.Setup(d => d.GetAllLogSources())
            .Returns(new List<LogSource> { source });

        mock.Setup(d => d.GetAllCorrelationRules())
            .Returns(new List<CorrelationRule> { rule });

        var e = CreateEvent(0);

        e.OccurredAt = DateTime.UtcNow.AddMinutes(-1);

        mock.Setup(d => d.GetEventsBySource(1))
            .Returns(new List<SecurityEvent> { e });

        var state = new CorrelationState();

        var raise = new RaiseIncidentService(mock.Object);

        var evaluate = new EvaluateCorrelationService(
            mock.Object,
            raise,
            new EventStore(),
            state);

        var monitor = new SilentSourceMonitor(
            mock.Object,
            state,
            evaluate,
            raise);

        monitor.SweepSilentSources();

        mock.Verify(
            d => d.InsertIncident(
                It.IsAny<Incident>()),
            Times.Never());

        mock.Verify(
            d => d.UpdateLogSourceStatus(1, "Offline"),
            Times.Never());
    }


    // TC05: Log source existence validation

    [Test]
    public void TC05_ExistingSource_ShouldAcceptEvent()
    {
        var mock = CreateActiveDao();

        Assert.DoesNotThrow(() =>
            CreateIngestService(mock).IngestEvent(
                1,
                "FileAccess",
                "Low",
                "Test",
                DateTime.UtcNow));

        mock.Verify(
            d => d.InsertSecurityEvent(
                It.IsAny<SecurityEvent>()),
            Times.Once());
    }

    [Test]
    public void TC05_MissingSource_ShouldThrowCorrectException()
    {
        Mock<ICyberSentinelDao> mockDao =
            new Mock<ICyberSentinelDao>();

        mockDao.Setup(d => d.GetLogSourceById(1))
            .Returns((LogSource?)null);

        IngestEventService service =
            CreateIngestService(mockDao);

        LogSourceNotFoundException exception =
            Assert.Throws<LogSourceNotFoundException>(() =>
                service.IngestEvent(
                    1,
                    "FailedLogin",
                    "Low",
                    "Test event",
                    baseTime));

        Assert.That(
            exception.Message,
            Is.EqualTo("Log source not found"));
    }


    // TC06: Offline source exception

    [Test]
    public void TC06_ActiveCorrelation_ShouldNotThrow()
    {
        var mock = CreateActiveDao();

        var service = new EvaluateCorrelationService(
            mock.Object,
            new RaiseIncidentService(mock.Object),
            new EventStore(),
            new CorrelationState());

        Assert.DoesNotThrow(() =>
            service.EvaluateCorrelation(1));
    }

    [Test]
    public void TC06_OfflineCorrelation_ShouldThrowCorrectException()
    {
        var mock = CreateActiveDao();

        mock.Setup(d => d.GetLogSourceById(1))
            .Returns(new LogSource(
                1, 1, "Firewall", "Firewall", "Offline"));

        var service = new EvaluateCorrelationService(
            mock.Object,
            new RaiseIncidentService(mock.Object),
            new EventStore(),
            new CorrelationState());

        var exception =
            Assert.Throws<LogSourceOfflineException>(
                () => service.EvaluateCorrelation(1));

        Assert.That(
            exception!.Message,
            Is.EqualTo("Log source is offline"));
    }


    // TC07: Polymorphism testing

    [Test]
    public void TC07_MixedRules_ShouldApplyDifferentLogic()
    {
        List<CorrelationRule> rules = new()
        {
            CreateThresholdRule(),
            CreateSequenceRule()
        };

        List<SecurityEvent> events = new()
        {
            CreateEvent(0),
            CreateEvent(1, "SuccessfulLogin")
        };

        Assert.That(
            rules[0].Evaluate(events),
            Is.False);

        Assert.That(
            rules[1].Evaluate(events),
            Is.True);
    }

    [Test]
    public void TC07_MixedRules_ShouldRejectSingleEvent()
    {
        List<CorrelationRule> rules =
            new List<CorrelationRule>
            {
                CreateThresholdRule(),
                CreateSequenceRule()
            };

        List<SecurityEvent> events =
            new List<SecurityEvent>
            {
                CreateEvent(0)
            };

        foreach (CorrelationRule rule in rules)
        {
            bool result = rule.Evaluate(events);

            Assert.That(result, Is.False);
        }
    }


    // TC08: Analytics testing

    [Test]
    public void TC08_NormalAnalytics_ShouldReturnCountsAndRanking()
    {
        var incidents = new List<Incident>
        {
            new Incident
            {
                ClientId = 2,
                Severity = "High",
                Status = "Open"
            },

            new Incident
            {
                ClientId = 1,
                Severity = "High",
                Status = "Open"
            }
        };

        var clients = new List<Client>
        {
            new Client(2, "B"),
            new Client(1, "A")
        };

        Assert.That(
            new GetIncidentCountBySeverityService()
                .GetIncidentCountBySeverity(incidents)["High"],
            Is.EqualTo(2));

        var ranking =
            new GetMostAffectedClientsService()
                .GetMostAffectedClients(
                    clients, incidents, 2);

        Assert.That(ranking, Has.Count.EqualTo(2));

        Assert.That(
            ranking[0].ClientId,
            Is.EqualTo(1));

        var sources = new List<LogSource>
        {
            new LogSource(1, 1, "Firewall", "Firewall")
        };

        Assert.That(
            new GetSilentSourcesService()
                .GetSilentSources(
                    sources,
                    new Dictionary<int, DateTime>
                    {
                        { 1, DateTime.UtcNow.AddMinutes(-6) }
                    },
                    TimeSpan.FromMinutes(5)),
            Has.Count.EqualTo(1));
    }

    [Test]
    public void TC08_EmptyAnalytics_ShouldReturnEmptyResults()
    {
        Assert.That(
            new GetIncidentCountBySeverityService()
                .GetIncidentCountBySeverity(
                    new List<Incident>()),
            Is.Empty);

        Assert.That(
            new GetMostAffectedClientsService()
                .GetMostAffectedClients(
                    new List<Client>(),
                    new List<Incident>(),
                    2),
            Is.Empty);

        Assert.That(
            new GetSilentSourcesService()
                .GetSilentSources(
                    new List<LogSource>(),
                    new Dictionary<int, DateTime>(),
                    TimeSpan.FromMinutes(5)),
            Is.Empty);
    }


    // TC09: Mock DAO incident creation

    [Test]
    public void TC09_RaiseIncident_ShouldCallMockedDaoExactlyOnce()
    {
        var mock = CreateActiveDao();

        var service = new RaiseIncidentService(mock.Object);

        int id = service.RaiseIncident(
            1, 2, "High");

        Assert.That(id, Is.EqualTo(1));

        mock.Verify(
            d => d.InsertIncident(
                It.Is<Incident>(i =>
                    i.ClientId == 1 &&
                    i.RuleId == 2 &&
                    i.Severity == "High" &&
                    i.Status == "Open" &&
                    i.AssignedAnalystId == null)),
            Times.Once());
    }

    [Test]
    public void TC09_InvalidClient_ShouldNotPersistIncident()
    {
        var mock = new Mock<ICyberSentinelDao>();

        var service = new RaiseIncidentService(mock.Object);

        Assert.Throws<Exception>(
            () => service.RaiseIncident(1, 2, "High"));

        mock.Verify(
            d => d.InsertIncident(
                It.IsAny<Incident>()),
            Times.Never());
    }


    // TC10: Performance and latency testing
    // Pending implementation of full load-testing harness

    [Test]
    [Category("Performance")]
    [Explicit("Full pipeline load harness not implemented")]
    public void TC10_RequiredLoad_ShouldRaiseIncidentWithinTenSeconds()
    {
        Assert.Inconclusive(
            "Requires measured full pipeline load of " +
            "5000 events/sec across 200 sources and " +
            "a persisted incident timestamp.");
    }

    [Test]
    [Category("Performance")]
    [Explicit("Full pipeline load harness not implemented")]
    public void TC10_RequiredLoad_LatencyBreachShouldBeDetected()
    {
        Assert.Inconclusive(
            "Requires measured full pipeline load of " +
            "5000 events/sec across 200 sources and " +
            "a persisted incident timestamp.");
    }


    // Additional test cases

    // TC11: Threshold rule validation

    [Test]
    public void TC11_ThresholdReached_ShouldMatch()
    {
        Assert.That(
            CreateThresholdRule(true).Evaluate(
                new List<SecurityEvent>
                {
                    CreateEvent(0),
                    CreateEvent(1)
                }),
            Is.True);
    }

    [Test]
    public void TC11_ThresholdNotReached_ShouldNotMatch()
    {
        Assert.That(
            CreateThresholdRule(true).Evaluate(
                new List<SecurityEvent>
                {
                    CreateEvent(0)
                }),
            Is.False);
    }


    // TC12: Enabled and disabled correlation rules

    [Test]
    public void TC12_EnabledRule_ShouldMatch()
    {
        Assert.That(
            CreateThresholdRule(true).Evaluate(
                new List<SecurityEvent>
                {
                    CreateEvent(0),
                    CreateEvent(1)
                }),
            Is.True);
    }

    [Test]
    public void TC12_DisabledRule_ShouldNotMatch()
    {
        Assert.That(
            CreateThresholdRule(false).Evaluate(
                new List<SecurityEvent>
                {
                    CreateEvent(0),
                    CreateEvent(1)
                }),
            Is.False);
    }


    // TC13: Source suppression testing

    [Test]
    public void TC13_ActiveSource_ShouldPersistEvent()
    {
        var mock = CreateActiveDao();

        mock.Setup(d => d.GetLogSourceById(1))
            .Returns(new LogSource(
                1, 1, "Firewall", "Firewall", "Active"));

        CreateIngestService(mock).IngestEvent(
            1,
            "FileAccess",
            "Low",
            "Test",
            DateTime.UtcNow);

        mock.Verify(
            d => d.InsertSecurityEvent(
                It.IsAny<SecurityEvent>()),
            Times.Once());
    }

    [Test]
    public void TC13_SuppressedSource_ShouldIgnoreEvent()
    {
        var mock = CreateActiveDao();

        mock.Setup(d => d.GetLogSourceById(1))
            .Returns(new LogSource(
                1, 1, "Firewall", "Firewall", "Suppressed"));

        CreateIngestService(mock).IngestEvent(
            1,
            "FileAccess",
            "Low",
            "Test",
            DateTime.UtcNow);

        mock.Verify(
            d => d.InsertSecurityEvent(
                It.IsAny<SecurityEvent>()),
            Times.Never());
    }


    // TC14: Batch insertion testing

    [Test]
    public void TC14_ValidBatch_ShouldPersistOnce()
    {
        Mock<ICyberSentinelDao> mockDao =
            new Mock<ICyberSentinelDao>();

        LogSource source = new LogSource(
            1, 1, "Firewall", "Firewall");

        mockDao.Setup(d => d.GetLogSourceById(1))
            .Returns(source);

        mockDao.Setup(d => d.GetEventsBySource(1))
            .Returns(new List<SecurityEvent>());

        mockDao.Setup(d => d.GetAllCorrelationRules())
            .Returns(new List<CorrelationRule>());

        IngestEventService service =
            CreateIngestService(mockDao);

        List<SecurityEvent> events =
            new List<SecurityEvent>
            {
                CreateEvent(0),
                CreateEvent(1)
            };

        int count = service.IngestBatch(events);

        Assert.That(count, Is.EqualTo(2));

        mockDao.Verify(
            d => d.InsertSecurityEventsBatch(
                It.Is<List<SecurityEvent>>(
                    list => list.Count == 2)),
            Times.Once());
    }

    [Test]
    public void TC14_OversizedBatch_ShouldBeRejected()
    {
        var events = new List<SecurityEvent>();

        for (int i = 0; i < 101; i++)
        {
            events.Add(CreateEvent(i));
        }

        var dao = new CyberSentinelDao();

        Assert.Throws<ArgumentException>(
            () => dao.InsertSecurityEventsBatch(events));
    }


    // TC15: Analyst registration testing

    [Test]
    public void TC15_UniqueEmail_ShouldRegisterAnalyst()
    {
        var mock = new Mock<ICyberSentinelDao>();

        var analyst = new Analyst(
            0,
            "Test",
            "Analyst",
            "test@example.com");

        mock.Setup(d => d.AnalystEmailExists(analyst.Email))
            .Returns(false);

        mock.Setup(d => d.InsertAnalyst(analyst))
            .Returns(1);

        var service = new RegisterAnalystService(mock.Object);

        Assert.That(
            service.RegisterAnalyst(analyst),
            Is.EqualTo(1));

        mock.Verify(
            d => d.InsertAnalyst(
                It.IsAny<Analyst>()),
            Times.Once());
    }

    [Test]
    public void TC15_DuplicateEmail_ShouldRejectAnalyst()
    {
        var mock = new Mock<ICyberSentinelDao>();

        var analyst = new Analyst(
            0,
            "Test",
            "Analyst",
            "test@example.com");

        mock.Setup(d => d.AnalystEmailExists(analyst.Email))
            .Returns(true);

        mock.Setup(d => d.InsertAnalyst(analyst))
            .Returns(1);

        var service = new RegisterAnalystService(mock.Object);

        Assert.That(
            Assert.Catch<Exception>(
                () => service.RegisterAnalyst(analyst))!.Message,
            Is.EqualTo("Email already exists"));

        mock.Verify(
            d => d.InsertAnalyst(
                It.IsAny<Analyst>()),
            Times.Never());
    }
}