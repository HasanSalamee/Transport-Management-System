using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccsess
{
    public class LinePassenger
    {
        [Key]
        public Guid LinePassengersId { get; set; }
        public string EmpId { get; set; }
        public Guid LineId { get; set; }
        public DateTime RegesterDate { get; set; }
        public bool IsActive { get; set; }

        public virtual Line Line { get; set; }

    }
}
