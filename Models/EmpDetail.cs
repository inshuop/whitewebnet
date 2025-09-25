using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Whiteweb6.Models
{
    public class EmpDetail
    {
        public int EmpId { get; set; }
        public string EmpCode { get; set; }
        public string Position { get; set; }
    }

}
