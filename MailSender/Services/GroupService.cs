using MailSender.Data;
using MailSender.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace MailSender.Services
{
    public class GroupService
    {
            private readonly IDbContextFactory<AppDbContext> _contextFactory;

            public GroupService(IDbContextFactory<AppDbContext> contextFactory)
            {
                _contextFactory = contextFactory;
            }
            public async Task AddGroup(Group group)
            {
                using (var _context = _contextFactory.CreateDbContext())
                {

                    if (string.IsNullOrEmpty(group.GroupName))
                    {
                        throw new Exception("Group name cannot be empty.");
                    }


                    await _context.Groups.AddAsync(group);
                    await _context.SaveChangesAsync();

                }
            }

        public async Task<List<Group>> GetGroupsAsync()
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                return await _context.Groups.ToListAsync();
            }
        }

        public async Task<int> GetGroupCount()
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                return await (_context.Groups.CountAsync());
            }
        }

        public async Task<Group> GetGroupById(int groupId)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                var group =  _context.Groups.Where(x => x.GroupId == groupId).FirstOrDefault();
                return group;
            }
        }

        public async Task<List<string>> GetGroupsNameById(int customerId)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {

                return await _context.CustomerGroups
                    .Where(x => x.CustomerId == customerId)
                    .Select(x => x.Group.GroupName)
                    .ToListAsync();
            }
        }


        public async Task DeleteGroup(int groupId)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                var group = _context.Groups.Where(x => x.GroupId == groupId).FirstOrDefault();
                if(group != null)
                {
                    _context.Groups.Remove(group);
                }
                await _context.SaveChangesAsync();               
            }
        }
    }
}
