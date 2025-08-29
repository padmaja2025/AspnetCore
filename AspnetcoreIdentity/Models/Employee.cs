using System.ComponentModel.DataAnnotations.Schema;

namespace AspnetcoreIdentity.Models
{
    public class Employee
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public int DeptId { get; set; }

        [ForeignKey("DeptId")]
        public Department Department { get; set; }

    }
}
