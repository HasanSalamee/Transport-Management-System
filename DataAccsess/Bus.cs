using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccsess
{
    public class Bus
    {
        // Models/Bus.cs
        
            [Key]
            public Guid BusId { get; set; }

            [Required]
            public String? DriverId { get; set; }

            public int Capacity { get; set; }

            [StringLength(50)]
            public string Model { get; set; }

            public int Year { get; set; }

            [StringLength(20)]
            public string Status { get; set; }

            public virtual Line? Line { get; set; }




    }
}
