using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MailSender.Model
{
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }

        public ICollection<CustomerGroup> CustomerGroups { get; set; } = new List<CustomerGroup>();


        public Customer()
        {
                
        }
        public Customer(string customerName, string email)
        {
               this.CustomerName = customerName;
               this.Email = email;
        }


    }
}
