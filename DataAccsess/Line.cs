using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccsess
{
    public class Line
    {
        [Key]
        public Guid LineId { get; set; } = Guid.NewGuid();
        [StringLength(50)]
        public String Title { get; set; }
        public String? DriverId { get; set; }

        public Guid SupervisesId { get; set; }
        public Guid BusId { get; set; }

        public virtual ICollection<Stop> Stops { get; set; } =new List<Stop>();
        public virtual ICollection<LinePassenger> LinePassengers { get; set; }=new List<LinePassenger>();
        [ForeignKey("BusId")]
        public virtual Bus? Bus { get; set; }



    }
}
