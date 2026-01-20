using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccsess
{
    public class Stop
    {
        [Key]
        public Guid StopId { get; set; }
        [StringLength(50)]
        public String Title { get; set; }
        public Guid LineId { get; set; }

        public virtual Line Line { get; set; }

    }
}
