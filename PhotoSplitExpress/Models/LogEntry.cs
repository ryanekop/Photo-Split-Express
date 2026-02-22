using System;

namespace PhotoSplitExpress.Models;

public enum LogType
{
    Info,
    Success,
    Warning,
    Error
}

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public LogType Type { get; set; }
    public string Message { get; set; }

    public string EmojiIcon => Type switch
    {
        LogType.Success => "✅",
        LogType.Warning => "⚠️",
        LogType.Error => "❌",
        _ => "ℹ️"
    };

    public LogEntry(string message, LogType type)
    {
        Timestamp = DateTime.Now;
        Message = message;
        Type = type;
    }
}
