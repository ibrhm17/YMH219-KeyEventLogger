namespace YMH219.KeyEventLogger.Models;

public sealed record KeyEventEntry(int Sequence, DateTime Timestamp, string KeyName);
