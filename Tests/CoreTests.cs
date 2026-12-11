using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using Entity;
using Dao;
using Exceptions;
using Services.Analytics;
using Services.InMemory;
using Services.Operations;
using Services.Processing;

public class CoreTests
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

    // Threshold rule testing

    [Theory]
    [InlineData(0, true)]
    [InlineData(9, true)]
    [InlineData(10, true)]
    [InlineData(11, false)]
    [InlineData(20, false)]
    public void TestThresholdTimeWindow(
        int timeDifference, bool expected)
    {
        ThresholdRule rule = CreateThresholdRule();

        List<SecurityEvent> events = new List<SecurityEvent>
        {
            CreateEvent(0),
            CreateEvent(timeDifference)
        };

        bool result = rule.Evaluate(events);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void TestThresholdWithEmptyEvents()
    {
        ThresholdRule rule = CreateThresholdRule();

        List<SecurityEvent> events = new List<SecurityEvent>();

        bool result = rule.Evaluate(events);

        Assert.False(result);
    }

    [Fact]
    public void TestInactiveThresholdRule()
    {
        ThresholdRule rule = CreateThresholdRule(false);

        List<SecurityEvent> events = new List<SecurityEvent>
        {
            CreateEvent(0),
            CreateEvent(1)
        };

        bool result = rule.Evaluate(events);

        Assert.False(result);
    }

    [Fact]
    public void TestThresholdWithDifferentSources()
    {
        ThresholdRule rule = CreateThresholdRule();

        List<SecurityEvent> events = new List<SecurityEvent>
        {
            CreateEvent(0, "FailedLogin", 1),
            CreateEvent(1, "FailedLogin", 2)
        };

        bool result = rule.Evaluate(events);

        Assert.False(result);
    }

    // Sequence rule testing

    [Theory]
    [InlineData(0, true)]
    [InlineData(9, true)]
    [InlineData(10, true)]
    [InlineData(11, false)]
    public void TestSequenceTimeWindow(
        int timeDifference, bool expected)
    {
        SequenceRule rule = CreateSequenceRule();

        List<SecurityEvent> events = new List<SecurityEvent>
        {
            CreateEvent(0, "FailedLogin"),
            CreateEvent(timeDifference, "SuccessfulLogin")
        };

        bool result = rule.Evaluate(events);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void TestSequenceWithEmptyEvents()
    {
        SequenceRule rule = CreateSequenceRule();

        List<SecurityEvent> events = new List<SecurityEvent>();

        bool result = rule.Evaluate(events);

        Assert.False(result);
    }

    [Fact]
    public void TestInactiveSequenceRule()
    {
        SequenceRule rule = CreateSequenceRule(false);

        List<SecurityEvent> events = new List<SecurityEvent>
        {
            CreateEvent(0, "FailedLogin"),
            CreateEvent(1, "SuccessfulLogin")
        };

        bool result = rule.Evaluate(events);

        Assert.False(result);
    }

    [Fact]
    public void TestIncorrectEventSequence()
    {
        SequenceRule rule = CreateSequenceRule();

        List<SecurityEvent> events = new List<SecurityEvent>
        {
            CreateEvent(0, "SuccessfulLogin"),
            CreateEvent(1, "FailedLogin")
        };

        bool result = rule.Evaluate(events);

        Assert.False(result);
    }

    // Polymorphism testing

    [Fact]
    public void TestCorrelationRulePolymorphism()
    {
        List<CorrelationRule> rules = new List<CorrelationRule>
        {
            CreateThresholdRule(),
            CreateSequenceRule()
        };

        List<SecurityEvent> events = new List<SecurityEvent>
        {
            CreateEvent(0)
        };

        foreach (CorrelationRule rule in rules)
        {
            bool result = rule.Evaluate(events);

            Assert.False(result);
        }
    }

    // Event store testing

    [Fact]
    public void TestEventsStoredBySource()
    {
        EventStore eventStore = new EventStore();

        eventStore.AddEvent(CreateEvent(0, "FailedLogin", 1));
        eventStore.AddEvent(CreateEvent(1, "FailedLogin", 2));

        List<SecurityEvent> events = eventStore.GetEvents(1);

        Assert.Single(events);
        Assert.Equal(1, events[0].SourceId);
    }

    [Fact]
    public void TestRemovalOfExpiredEvents()
    {
        EventStore eventStore = new EventStore();

        eventStore.AddEvent(CreateEvent(0));
        eventStore.AddEvent(CreateEvent(10));

        eventStore.RemoveExpiredEvents(
            1, baseTime.AddSeconds(5));

        List<SecurityEvent> events = eventStore.GetEvents(1);

        Assert.Single(events);
    }

    // Correlation state testing

    [Fact]
    public void TestLatestEventTime()
    {
        CorrelationState state = new CorrelationState();

        state.UpdateState(CreateEvent(10));
        state.UpdateState(CreateEvent(0));

        DateTime? lastEventTime = state.GetLastEventTime(1);

        Assert.Equal(baseTime.AddSeconds(10), lastEventTime);
        Assert.Equal(2L, state.GetProcessedEventCount(1));
    }

    [Fact]
    public void TestCorrelationStateSnapshot()
    {
        CorrelationState state = new CorrelationState();

        state.UpdateState(CreateEvent(0));

        Dictionary<int, DateTime> lastEventTimes =
            state.GetLastEventTimes();

        lastEventTimes.Clear();

        Assert.Single(state.GetLastEventTimes());
    }

    // Analytics testing

    [Fact]
    public void TestIncidentCountWithEmptyList()
    {
        GetIncidentCountBySeverityService service =
            new GetIncidentCountBySeverityService();

        List<Incident> incidents = new List<Incident>();

        Dictionary<string, int> result =
            service.GetIncidentCountBySeverity(incidents);

        Assert.Empty(result);
    }

    [Fact]
    public void TestAffectedClientsWithEmptyList()
    {
        GetMostAffectedClientsService service =
            new GetMostAffectedClientsService();

        List<Client> clients = new List<Client>();
        List<Incident> incidents = new List<Incident>();

        List<ClientIncidentSummary> result =
            service.GetMostAffectedClients(
                clients, incidents, 3);

        Assert.Empty(result);
    }

    [Fact]
    public void TestSilentSourceDetection()
    {
        GetSilentSourcesService service =
            new GetSilentSourcesService();

        List<LogSource> sources = new List<LogSource>
        {
            new LogSource(1, 1, "Firewall", "Firewall")
        };

        Dictionary<int, DateTime> lastEventTimes =
            new Dictionary<int, DateTime>();

        lastEventTimes.Add(
            1, DateTime.UtcNow.AddMinutes(-6));

        List<LogSource> result = service.GetSilentSources(
            sources,
            lastEventTimes,
            TimeSpan.FromMinutes(5));

        Assert.Single(result);
    }

    [Fact]
    public void TestActiveSourceIsNotSilent()
    {
        GetSilentSourcesService service =
            new GetSilentSourcesService();

        List<LogSource> sources = new List<LogSource>
        {
            new LogSource(1, 1, "Firewall", "Firewall")
        };

        Dictionary<int, DateTime> lastEventTimes =
            new Dictionary<int, DateTime>();

        lastEventTimes.Add(1, DateTime.UtcNow);

        List<LogSource> result = service.GetSilentSources(
            sources,
            lastEventTimes,
            TimeSpan.FromMinutes(5));

        Assert.Empty(result);
    }

    // Create service using mock DAO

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

    // Custom exception testing

    [Fact]
    public void TestLogSourceNotFoundException()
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

        Assert.Equal(
            "Log source not found",
            exception.Message);
    }

    [Fact]
    public void TestLogSourceOfflineException()
    {
        Mock<ICyberSentinelDao> mockDao =
            new Mock<ICyberSentinelDao>();

        LogSource source = new LogSource(
            1, 1, "Firewall", "Firewall", "Offline");

        mockDao.Setup(d => d.GetLogSourceById(1))
            .Returns(source);

        IngestEventService service =
            CreateIngestService(mockDao);

        LogSourceOfflineException exception =
            Assert.Throws<LogSourceOfflineException>(() =>
                service.IngestEvent(
                    1,
                    "FailedLogin",
                    "Low",
                    "Test event",
                    baseTime));

        Assert.Equal(
            "Log source is offline",
            exception.Message);
    }

    // Batch database operation testing

    [Fact]
    public void TestBatchEventInsertion()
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

        List<SecurityEvent> events = new List<SecurityEvent>
        {
            CreateEvent(0),
            CreateEvent(1)
        };

        int count = service.IngestBatch(events);

        Assert.Equal(2, count);

        mockDao.Verify(
            d => d.InsertSecurityEventsBatch(
                It.Is<List<SecurityEvent>>(
                    list => list.Count == 2)),
            Times.Once());
    }

    // Event queue testing

    [Fact]
    public async Task TestEventQueueProcessing()
    {
        EventQueue queue = new EventQueue(2);

        SecurityEvent securityEvent = CreateEvent(0);

        await queue.EnqueueAsync(
            securityEvent,
            CancellationToken.None);

        queue.Complete();

        int eventCount = 0;

        await foreach (SecurityEvent item in
            queue.ReadAllAsync(CancellationToken.None))
        {
            eventCount++;
        }

        Assert.Equal(1, eventCount);
    }
}