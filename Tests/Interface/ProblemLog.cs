using Microsoft.Extensions.Logging;

namespace Bleeders.Interface.Tests;

/// <summary>Keeps the warnings and errors logged to it, but for Noesis's notice that it runs without a licence, as tests do.</summary>
internal sealed class ProblemLog : ILogger
{
    private readonly List<string> _problems = [];
    private readonly Lock _gate = new();

    public IReadOnlyList<string> Problems
    {
        get
        {
            lock (_gate)
            {
                return [.. _problems];
            }
        }
    }

    public void Clear()
    {
        lock (_gate)
        {
            _problems.Clear();
        }
    }

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Warning;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
        {
            return;
        }

        string message = formatter(state, exception);
        if (message.Contains("[TRIAL]", StringComparison.Ordinal))
        {
            return;
        }

        lock (_gate)
        {
            _problems.Add(message);
        }
    }
}
