using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multi_App_Des_Dev.Model
{
    public class ActiveCode
    {
        [Key]
        public int Id { get; set; }
        public string Code { get; set; }
        public string SerialNumber { get; set; }
        public bool IsUsed { get; set; }
    }
}
