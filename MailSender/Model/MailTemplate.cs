using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MailSender.Model
{
    public class MailTemplate
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TemplateId { get; set; }
        public string TemplateName{ get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string TemplateText {  get; set; } = string.Empty;

        public string? TemplateDelta { get; set; }

        public ICollection<MailAttachment> MailAttachments { get; set; } = new List<MailAttachment>();

        public MailTemplate(string templateName, string subject, string templateText)
        {
            this.TemplateName= templateName;
            this.Subject= subject;
            this.TemplateText= templateText;
        }
        public MailTemplate()
        {
            
        }
    }
    
}
