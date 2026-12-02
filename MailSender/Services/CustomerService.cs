using MailSender.Data;
using MailSender.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace MailSender.Services
{
    public class CustomerService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public CustomerService(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }


        public async Task AddCustomer(Customer customer)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {

                if (string.IsNullOrEmpty(customer.CustomerName) || string.IsNullOrEmpty(customer.Email))
                {
                    throw new Exception("Name or lastname cannot be empty.");
                }


                await _context.Customers.AddAsync(customer);
                await _context.SaveChangesAsync();

            }
        }

        public async Task<List<Customer>> GetCustomersAsync()
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                return await _context.Customers.ToListAsync();
            }
        }

        public async Task EnrollCustomerAsync(int customerId, int groupId)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                var isCustomerIdExist = await _context.Customers.AnyAsync(x => x.CustomerId == customerId);
                var isGroupIdExist = await _context.Groups.AnyAsync(x => x.GroupId == groupId);

                if (!isCustomerIdExist || !isGroupIdExist)
                {
                    throw new Exception("Customer or group cannot be found!");
                }

                var record = await _context.CustomerGroups.AnyAsync(x => (x.CustomerId == customerId && x.GroupId == groupId));

                if (record)
                {
                    throw new Exception("Customer already added this group!");
                }
                var customerGroup = new CustomerGroup
                {
                    CustomerId = customerId,
                    GroupId = groupId
                };
                await _context.CustomerGroups.AddAsync(customerGroup);
                await _context.SaveChangesAsync();


            }

        }
        public async Task<List<Customer>> GetCustomersByGroupId(int groupId)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                var isGroupIdExist = await _context.Groups.AnyAsync(x => x.GroupId == groupId);

                if (isGroupIdExist)
                {
                    throw new Exception("Group cannot be found!");
                }

                var records = await _context.CustomerGroups.Where(x => x.GroupId == groupId).ToListAsync();

                if (records == null)
                {
                    throw new Exception("Customer already added this group!");
                }

                var customers = new List<Customer>();

                foreach (var record in records)
                {
                    customers = await _context.Customers.Where(x => x.CustomerId == record.CustomerId).ToListAsync();
                }


                return customers;
            }

        }

        public async Task<List<string>> GetEmailsById(int id)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                var emails = await _context.Customers.Where(x => x.CustomerId == id).Select(y => y.Email).ToListAsync();

                return emails;
            }
        }



        public async Task<List<CustomerGroup>> GetEnrollmentsAsync()
        {
            using (var _context = _contextFactory.CreateDbContext())
            {

                return await _context.CustomerGroups.
                    Include(x => x.Customer)
                    .Include(x => x.Group)
                    .ToListAsync();
            }
        }

        public async Task<List<string>> GetCustomerNames()
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                return await _context.Customers.Select(x => x.CustomerName).ToListAsync();

            }
        }
    }
}