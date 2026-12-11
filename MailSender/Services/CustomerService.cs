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
        private readonly PaginationService _paginationService;

        public CustomerService(IDbContextFactory<AppDbContext> contextFactory, PaginationService paginationService)
        {
            _contextFactory = contextFactory;
            _paginationService = paginationService;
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
        public async Task<List<string>> GetCustomersEmailByGroupId(IReadOnlyCollection<int> groupIds)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                var customers = new List<string>();
                foreach (var group in groupIds) {
                    var isGroupIdExist = await _context.Groups.AnyAsync(x => x.GroupId == group);

                    if (!isGroupIdExist)
                    {
                        throw new Exception("Group cannot be found!");
                    }
                    var records = await _context.CustomerGroups.Where(x => x.GroupId == group).ToListAsync();
                    if (records == null)
                    {
                        throw new Exception("This group have not any members");
                    }

                    foreach (var record in records)
                    {
                        var customer = await _context.Customers.Where(x => x.CustomerId == record.CustomerId).Select(y => y.Email).FirstOrDefaultAsync();
                        customers.Add(customer);
                    }
                }               
                return customers;
            }

        }

        public async Task<List<string>> GetEmailsById(IReadOnlyCollection<int> ids)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                var emails = new List<string>();
                foreach (var customerId in ids){
                    var email =  await _context.Customers.Where(x => x.CustomerId == customerId).Select(y => y.Email).FirstOrDefaultAsync();
                    emails.Add(email);
                }
                return emails;
            }
        }
        
         public async Task<Customer> GetCustomerById(int id)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                var customer =  _context.Customers.Where(x => x.CustomerId == id).FirstOrDefault();
                return customer;
            }
        }

        public async Task<int> GetCustomerCount()
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                return await _context.Customers.CountAsync();

            }
        }
        public async Task DeleteCustomer(int id)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                var customer = _context.Customers.FirstOrDefault(x => x.CustomerId == id);

                if (customer != null)
                {
                    _context.Customers.Remove(customer);
                }
                await _context.SaveChangesAsync();

            }
        }
        public async Task<int> GetEmailCount()
        {
            using (var _context = _contextFactory.CreateDbContext())
            {
                return await _context.Customers.CountAsync();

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

        public async Task<PaginatedResult<Customer>> FilteringProcesses(string searchText, string filterOption, string passedStatus, int pageNumber, int pageSize)
        {
            using (var _context = _contextFactory.CreateDbContext())
            {

                var tempList = _context.Customers
                                .Include(x => x.CustomerGroups)
                                .ThenInclude(x => x.Group)
                                .AsQueryable();
                

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    tempList = tempList.Where(x => x.CustomerName.Contains(searchText) || x.Email.Contains(searchText));
                }
                if (!string.IsNullOrWhiteSpace(filterOption))
                {

                    switch (filterOption)
                    {
                        case "Name0":
                            tempList = tempList.OrderBy(x => x.CustomerName);
                            break;
                        case "Name1":
                            tempList = tempList.OrderByDescending(x => x.CustomerName);
                            break;
                        case "Email0":
                            tempList = tempList.OrderBy(x => x.Email);
                            break;
                        case "Email1":
                            tempList = tempList.OrderByDescending(x => x.Email);
                            break;
                       
                    }

                }


                return await _paginationService.CalculatePagination(tempList, pageNumber, pageSize);
                


            }
        }




    }
}