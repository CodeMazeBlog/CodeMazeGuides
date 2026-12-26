using System.Net;
using System.Text.RegularExpressions;
using EmailService;
using Microsoft.AspNetCore.WebUtilities;

namespace CompanyEmployees.Tests;

// Stands in for the mail server.
public class RecordingEmailSender : IEmailSender
{
    public List<Message> Messages { get; } = [];

    public Task SendEmailAsync(Message message)
    {
        Messages.Add(message);

        return Task.CompletedTask;
    }

    // What the browser gets when the user clicks the link in the last email.
    public Uri LastLink() =>
        new(WebUtility.HtmlDecode(Regex.Match(Messages.Last().Content, "http[^\"<]+").Value));

    public string LastToken() => QueryHelpers.ParseQuery(LastLink().Query)["token"].ToString();
}
