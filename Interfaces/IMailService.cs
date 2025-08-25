using System;

namespace MyWebApplication.Interfaces;

public interface IMailService
{
    public Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true);
  
}
