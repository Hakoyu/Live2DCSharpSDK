using System.Collections.Concurrent;
using System.IO;

namespace Live2DCSharpSDK.WPF;

internal sealed class FileLoggerProvider : ILoggerProvider
{
    private readonly ConcurrentDictionary<string, FileLogger> _loggers = new();
    private readonly string _path;
    private readonly object _syncRoot = new();

    public FileLoggerProvider(string path)
    {
        _path = path;
    }

    public ILogger CreateLogger(string categoryName)
    {
        return _loggers.GetOrAdd(categoryName, category => new FileLogger(
            _path,
            category,
            _syncRoot
        ));
    }

    public void Dispose()
    {
        _loggers.Clear();
    }
}

internal sealed class FileLogger : ILogger
{
    private readonly string _category;
    private readonly string _path;
    private readonly object _syncRoot;

    public FileLogger(string path, string category, object syncRoot)
    {
        _path = path;
        _category = category;
        _syncRoot = syncRoot;
    }

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
    {
        return null;
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return logLevel is not LogLevel.None;
    }

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter
    )
    {
        if (IsEnabled(logLevel) is false)
        {
            return;
        }

        string message =
            $"{DateTimeOffset.Now:O} [{logLevel}] {_category}: {formatter(state, exception)}";
        if (exception is not null)
        {
            message += Environment.NewLine + exception;
        }

        lock (_syncRoot)
        {
            try
            {
                File.AppendAllText(_path, message + Environment.NewLine);
            }
            catch (Exception exceptionToIgnore)
                when (exceptionToIgnore
                        is IOException
                            or UnauthorizedAccessException
                            or ArgumentException
                            or NotSupportedException
                            or System.Security.SecurityException
                )
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Unable to append the log file: {exceptionToIgnore.GetType().Name}"
                );
            }
        }
    }
}
