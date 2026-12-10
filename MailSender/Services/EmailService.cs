using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MailSender.Model;
using MimeKit;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;


namespace MailSender.Services
{
    public class EmailService
    {
        // SMTP bilgilerinizi appsettings.json'dan da çekebilirsiniz
        private readonly string _smtpServer = "smtp.gmail.com"; // Örn: Gmail veya kendi domaininiz
        private readonly int _smtpPort = 587;
        private readonly string _senderEmail = "gulcicekebru1@gmail.com";
        private readonly string _senderName = "Sistem Bildirimi";
        private readonly string _appPassword = "tfgxjlzzjypcpkvw"; // Normal şifre değil, Uygulama Şifresi

        public async Task<bool> SendBulkEmailAsync(List<string> recipientEmails, string subject, string htmlBody, List<MailAttachment>? attachments =null)
        {
            using var client = new SmtpClient();


        // SMTP sunucusuna bir kez bağlanıyoruz (Performans için önemli)
        await client.ConnectAsync(_smtpServer, _smtpPort, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(_senderEmail, _appPassword);
        string pattern = @"<img[^>]+src=""data:image/(?<type>[^;]+);base64,(?<data>[^""]+)""[^>]*>";
        string tablePattern = @"<table\b[^>]*>(?<tableContent>.*?)</table>";
        var builder = new BodyBuilder();

            string processedHtml = Regex.Replace(htmlBody, pattern, match =>
            {
                string imageType = match.Groups["type"].Value; // örn: jpeg, png
                string base64Data = match.Groups["data"].Value;

                // Base64 string'i byte dizisine çevir
                byte[] imageBytes = Convert.FromBase64String(base64Data);
                var stream = new MemoryStream(imageBytes);

                // Benzersiz bir Content-ID oluştur
                string contentId = Guid.NewGuid().ToString();

                // Resmi e-postanın gömülü kaynaklarına (LinkedResources) ekle
                var imageResource = builder.LinkedResources.Add($"image_{contentId}.{imageType}", stream);
                imageResource.ContentId = contentId;

                // HTML'deki src kısmını cid: referansı ile değiştir
                return match.Value.Replace($"data:image/{imageType};base64,{base64Data}", $"cid:{contentId}");
            });
                processedHtml = Regex.Replace(
                                processedHtml,
                                tablePattern,
                                match =>
                                {
                                string tableContent = match.Groups["tableContent"].Value;

                                tableContent = Regex.Replace(
                                tableContent,
                                @"<temporary\b[^>]*>.*?</temporary>",
                                "",
                                RegexOptions.Singleline
                                );

                        tableContent = Regex.Replace(
                            tableContent,
                            @"<td\b[^>]*>",
                            @"<td style=""border: 1px solid #ccc; padding: 8px;"">"
                        );

                        return @"<table style=""width: 100%; border-collapse: collapse;"">"
                            + tableContent
                            + "</table>";
                    },
                    RegexOptions.Singleline
                    );

                    builder.HtmlBody = processedHtml;

                    if(attachments != null && attachments.Any())
                    {
                        foreach(var attachment in attachments)
                        {
                            builder.Attachments.Add(attachment.FileName, attachment.Content, MimeKit.ContentType.Parse(attachment.ContentType));
                        }
                    }

                    if (recipientEmails.Count == 0) return false;
                    foreach (var email in recipientEmails)
                    {
                        if (string.IsNullOrWhiteSpace(email)) return false;

                        var message = new MimeMessage();
                        message.From.Add(new MailboxAddress(_senderName, _senderEmail));
                        message.To.Add(MailboxAddress.Parse(email.Trim()));
                        message.Subject = subject;

                        message.Body = builder.ToMessageBody();

                        await client.SendAsync(message);
                    }

                    await client.DisconnectAsync(true);
                    return true;
        }
    }
}