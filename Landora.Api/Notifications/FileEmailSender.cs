using System.Globalization;
using System.Text;

namespace Landora.Api.Notifications;

public sealed class FileEmailSender : IEmailSender
{
    private readonly string _outboxDirectory;
    private readonly ILogger<FileEmailSender> _logger;

    public FileEmailSender(
        string outboxDirectory,
        ILogger<FileEmailSender> logger)
    {
        _outboxDirectory = outboxDirectory;
        _logger = logger;
    }

    public async Task SendAsync(
        EmailMessage message,
        CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_outboxDirectory);

        var id = Guid.NewGuid().ToString("N");
        var safeSubject = string.Join(
            "_",
            message.Subject.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries))
            .Replace(' ', '-');
        if (string.IsNullOrWhiteSpace(safeSubject))
        {
            safeSubject = "email";
        }

        var path = Path.Combine(_outboxDirectory, $"{safeSubject}-{id}.eml");
        var boundary = $"landora-{id}";
        var date = DateTimeOffset.UtcNow.ToString(
            "R",
            CultureInfo.InvariantCulture);
        var text = ConvertToBase64(message.TextBody);
        var html = ConvertToBase64(message.HtmlBody);

        var eml = new StringBuilder()
            .Append("From: Landora <notifications@landora.local>\r\n")
            .Append("To: ").Append(message.To).Append("\r\n")
            .Append("Subject: ").Append(message.Subject).Append("\r\n")
            .Append("Date: ").Append(date).Append("\r\n")
            .Append("MIME-Version: 1.0\r\n")
            .Append("Content-Type: multipart/alternative; boundary=\"")
            .Append(boundary).Append("\"\r\n\r\n")
            .Append("--").Append(boundary).Append("\r\n")
            .Append("Content-Type: text/plain; charset=utf-8\r\n")
            .Append("Content-Transfer-Encoding: base64\r\n\r\n")
            .Append(text).Append("\r\n")
            .Append("--").Append(boundary).Append("\r\n")
            .Append("Content-Type: text/html; charset=utf-8\r\n")
            .Append("Content-Transfer-Encoding: base64\r\n\r\n")
            .Append(html).Append("\r\n")
            .Append("--").Append(boundary).Append("--\r\n");

        await File.WriteAllTextAsync(
            path,
            eml.ToString(),
            new UTF8Encoding(false),
            cancellationToken);

        _logger.LogInformation(
            "Wrote notification email {EmailPath} for {Recipient}",
            path,
            message.To);
    }

    private static string ConvertToBase64(string value) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
}
