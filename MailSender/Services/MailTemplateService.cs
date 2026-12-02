using MailSender.Data;
using MailSender.Model;
using Microsoft.EntityFrameworkCore;

namespace MailSender.Services
{
    public class MailTemplateService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public MailTemplateService(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddTemplate(MailTemplate mailTemplate)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                if (mailTemplate == null)
                {
                    throw new Exception("Template cannot be empty.");
                }

                await _context.MailTemplates.AddAsync(mailTemplate);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<MailTemplate>> GetTemplates()
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                if (_context.MailTemplates.Count() <= 0)
                {
                    throw new Exception("Mail templates empty.");
                }

                return await _context.MailTemplates.ToListAsync();

            }

        }

        public async Task<MailTemplate> GetTemplateById(int templateId)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                var mailTemplate = _context.MailTemplates.FirstOrDefault(x => x.TemplateId == templateId);
                if(mailTemplate == null)
                {
                    throw new Exception("Mail template not found.");
                }

                return mailTemplate;
            }

        }

        public async Task DeleteTemplate(int templateId)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                var mailTemplate = _context.MailTemplates.FirstOrDefault(x => x.TemplateId == templateId);
                if (mailTemplate != null)
                {
                    _context.MailTemplates.Remove(mailTemplate);
                }

                await _context.SaveChangesAsync();
            }

        }
    }
}
