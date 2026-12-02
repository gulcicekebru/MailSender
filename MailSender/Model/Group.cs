using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MailSender.Model
{
    public class Group
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GroupId { get; set; }
        public string GroupName { get; set; }

        public ICollection<CustomerGroup> CustomerGroups { get; set; } = new List<CustomerGroup>();

        public Group()
        {
            
        }
        public Group(string groupName)
        {
            this.GroupName = groupName;
        }

    }
}
