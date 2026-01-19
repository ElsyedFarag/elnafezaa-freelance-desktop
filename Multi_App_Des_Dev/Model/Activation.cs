using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multi_App_Des_Dev.Model
{
    public class Activation
    {
        [Key]
        public int Id { get; set; }


        public string SerialNumber { get; set; }
       

        public string ActiveCode { get; set; }
        public bool ActiveSystem { get; set; }

        public string BuyStatus { get; set; } = "تجريبى";
        // تاريخ بدء الفترة التجريبية
        public DateTime? TrialStartDate { get; set; }

        public DateTime? TrialEndDate { get; set; }  // القيمة الافتراضية 30 يومًا

    }
}
