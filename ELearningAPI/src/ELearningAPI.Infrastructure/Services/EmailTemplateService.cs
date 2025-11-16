using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;

public class EmailTemplateService : IEmailTemplateService
{
    private readonly string _templatePath;

    public EmailTemplateService(IWebHostEnvironment webHostEnvironment)
    {
        _templatePath = Path.Combine(webHostEnvironment.ContentRootPath.Replace("WebAPI", "Infrastructure"), "EmailTemplates");
    }

    public async Task<string> GetConfirmationEmailTemplate(string callbackUrl)
    {
        var template = await LoadTemplate("ConfirmationEmail.html");
        return template
            .Replace("{{CallbackUrl}}", callbackUrl)
            .Replace("{{Year}}", DateTime.UtcNow.Year.ToString());
    }

    public async Task<string> GetPasswordResetTemplate(string callbackUrl)
    {
        var template = await LoadTemplate("ResetPassword.html");
        return template
            .Replace("{{CallbackUrl}}", callbackUrl)
            .Replace("{{Year}}", DateTime.UtcNow.Year.ToString());
    }

    public async Task<string> GetContactFormTemplate(string username, string email, string subject, string message)
    {
        var template = await LoadTemplate("ContactForm.html");
        return template
            .Replace("{{Username}}", username)
            .Replace("{{Email}}", email)
            .Replace("{{Subject}}", subject)
            .Replace("{{Message}}", message)
            .Replace("{{Year}}", DateTime.UtcNow.Year.ToString());
    }

    private async Task<string> LoadTemplate(string templateName)
    {
        var path = Path.Combine(_templatePath, templateName);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Email template not found: {templateName}");
        }
        return await File.ReadAllTextAsync(path);
    }
}