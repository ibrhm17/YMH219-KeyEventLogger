using System.Text;
using YMH219.KeyEventLogger.Models;

namespace YMH219.KeyEventLogger.Services;

public static class KeyLogExporter
{
    public static string Format(IReadOnlyList<KeyEventEntry> entries)
    {
        var text = new StringBuilder();
        text.AppendLine("YMH219 Key Event Logger - egitsel oturum kaydi");
        text.AppendLine("Kayit yalnizca uygulama penceresi odaktayken olusan tus adlarini icerir.");
        text.AppendLine("Saklanan metin icerigi yoktur; dosya kullanicinin secimiyle olusturulmustur.");
        text.AppendLine();
        text.AppendLine("No\tZaman\tTuş");

        foreach (var entry in entries)
        {
            text.Append(entry.Sequence)
                .Append('\t')
                .Append(entry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff"))
                .Append('\t')
                .AppendLine(entry.KeyName);
        }

        return text.ToString();
    }
}
