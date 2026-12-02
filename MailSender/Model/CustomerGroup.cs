using System.ComponentModel.DataAnnotations.Schema;

namespace MailSender.Model
{
    public class CustomerGroup
    {
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }
        [ForeignKey("Group")]
        public int GroupId { get; set; }
        public Customer Customer{ get; set; } = null!;
        public Group Group { get; set; } = null!;

    }
}
