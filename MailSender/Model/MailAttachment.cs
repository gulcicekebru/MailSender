namespace MailSender.Model
{
    public class MailAttachment
    {
        public int MailAttachmentId { get; set; }
        public string FileName{ get; set; } = string.Empty;
        public byte[] Content { get; set; }
        public string ContentType { get; set; } = string.Empty;

        public MailAttachment(string fileName, byte[] content, string contentType)
        {
            this.FileName= fileName;
            this.Content = content;
            this.ContentType = contentType;
        }

        public MailAttachment()
        {
            
        }
    }
}
