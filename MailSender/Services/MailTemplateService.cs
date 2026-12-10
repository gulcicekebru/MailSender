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

        private readonly PaginationService _paginationService;

        public MailTemplateService(IDbContextFactory<AppDbContext> contextFactory, PaginationService paginationService)
        {
            _contextFactory = contextFactory;
            _paginationService = paginationService;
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


        public async Task UpdateTemplate(MailTemplate mailTemplate)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                if (mailTemplate == null)
                {
                    throw new Exception("Template cannot be empty.");
                }

                var selectedMailTemp = _context.MailTemplates.Include(x => x.MailAttachments).FirstOrDefault(x => x.TemplateId == mailTemplate.TemplateId);

                if(string.IsNullOrEmpty(mailTemplate.TemplateName) || string.IsNullOrEmpty(mailTemplate.TemplateText))
                {
                    throw new Exception("Template Name or Template text cannot be empty.");
                }

                if (selectedMailTemp != null)
                {
                    selectedMailTemp.TemplateName = mailTemplate.TemplateName;
                    selectedMailTemp.TemplateText = mailTemplate.TemplateText;
                    selectedMailTemp.Subject = mailTemplate.Subject;
                    // Kullanıcının çıkardığı dosyaları bul
                    var removedAttachments = selectedMailTemp.MailAttachments
                        .Where(x => !mailTemplate.MailAttachments
                            .Any(y => y.MailAttachmentId == x.MailAttachmentId))
                        .ToList();

                    // Çıkarılan dosyaları sil
                    foreach (var attachment in removedAttachments)
                    {
                        selectedMailTemp.MailAttachments.Remove(attachment);
                        _context.Remove(attachment);
                    }

                    // Yeni eklenen dosyaları bul
                    var newAttachments = mailTemplate.MailAttachments
                        .Where(x => x.MailAttachmentId == 0)
                        .ToList();

                    // Yeni dosyaları ekle
                    foreach (var attachment in newAttachments)
                    {
                        selectedMailTemp.MailAttachments.Add(attachment);
                    }
                    selectedMailTemp.TemplateDelta = mailTemplate.TemplateDelta;
                }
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
                var mailTemplate = _context.MailTemplates.Include(x => x.MailAttachments).FirstOrDefault(x => x.TemplateId == templateId);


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

        public async Task<PaginatedResult<MailTemplate>> FilteringProcesses(string searchText, string filterOption, int pageNumber, int pageSize)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                var tempList = _context.MailTemplates.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    tempList = tempList.Where(x => x.TemplateName.Contains(searchText));
                }
                if (!string.IsNullOrWhiteSpace(filterOption))
                {

                    switch (filterOption)
                    {
                        case "Name0":
                            tempList = tempList.OrderBy(x => x.TemplateName);
                            break;
                        case "Name1":
                            tempList = tempList.OrderByDescending(x => x.TemplateName);
                            break;

                    }

                }

                return await _paginationService.CalculatePagination(tempList, pageNumber, pageSize);

            }
        }
    }
}
