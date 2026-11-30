using CommunityToolkit.Mvvm.Messaging;
using DotPudica.Core.Logging;
using DotPudica.Core.Messaging;
using DotPudica.Core.Runtime;

namespace DotPudica.Tests;

[Collection(FrameworkStaticCollection.Name)]
public class FrameworkRuntimeTests
{
    public FrameworkRuntimeTests()
    {
        FrameworkRuntime.Reset();
    }

    [Fact]
    public void LogManager_Reset_RestoresDefaultFactory()
    {
        LogManager.Initialize(new CountingLogFactory());
        Assert.IsType<CountingLog>(LogManager.GetLogger("x"));

        LogManager.Reset();
        var logger = LogManager.GetLogger("x");
        Assert.False(logger is CountingLog);
    }

    [Fact]
    public void MessageBus_Reset_ClearsStrongRegistrations()
    {
        var recipient = new object();
        var received = 0;
        StrongReferenceMessenger.Default.Register<TestMessage>(recipient, (_, message) =>
        {
            _ = message;
            received++;
        });
        StrongReferenceMessenger.Default.Send(new TestMessage());
        Assert.Equal(1, received);

        MessageBus.Reset();
        StrongReferenceMessenger.Default.Send(new TestMessage());
        Assert.Equal(1, received);
    }

    private sealed class TestMessage;

    private sealed class CountingLogFactory : ILogFactory
    {
        public ILog GetLogger(Type type) => new CountingLog();
        public ILog GetLogger(string name) => new CountingLog();
    }

    private sealed class CountingLog : ILog
    {
        public bool IsDebugEnabled => false;
        public bool IsInfoEnabled => false;
        public bool IsWarnEnabled => false;
        public bool IsErrorEnabled => false;
        public void Debug(string message) { }
        public void Debug(string format, params object[] args) { }
        public void Info(string message) { }
        public void Info(string format, params object[] args) { }
        public void Warn(string message) { }
        public void Warn(string format, params object[] args) { }
        public void Error(string message) { }
        public void Error(string message, Exception exception) { }
        public void Error(string format, params object[] args) { }
        public void Fatal(string message) { }
        public void Fatal(string message, Exception exception) { }
    }
}
