using System;
using System.Collections.Generic;
using Azure;
using Azure.Communication.Email;

string connectionString = "endpoint=connectionstring from communication service, under settings, keys";
var emailClient = new EmailClient(connectionString);

var emailMessage = new EmailMessage(
    senderAddress: "DoNotReply@domain.co.za",
    content: new EmailContent("Test Email")
    {
        PlainText = "Hello world via email.",
        Html = @"
        <html>
            <body>
                <h1>Hello world via email.</h1>
            </body>
        </html>"
    },
    recipients: new EmailRecipients(new List<EmailAddress> { new EmailAddress("recipient@gmail.com") }));

try
{
    EmailSendOperation emailSendOperation = emailClient.Send(
        WaitUntil.Completed,
        emailMessage);
    
    Console.WriteLine($"Email operation status: {emailSendOperation.Value.Status}");
    Console.WriteLine($"Email operation ID: {emailSendOperation.Id}");
    
    if (emailSendOperation.Value.Status == EmailSendStatus.Succeeded)
    {
        Console.WriteLine("Email sent successfully!");
    }
    else
    {
        Console.WriteLine($"Email send failed with status: {emailSendOperation.Value.Status}");
    // No 'Error' property on EmailSendResult in this SDK version. Error details are available via exceptions.
    }
}
catch (RequestFailedException ex)
{
    Console.WriteLine($"Request failed: {ex.Message}");
    Console.WriteLine($"Error Code: {ex.ErrorCode}");
    Console.WriteLine($"Status: {ex.Status}");
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}