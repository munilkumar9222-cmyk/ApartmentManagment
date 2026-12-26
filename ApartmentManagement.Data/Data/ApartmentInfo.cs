using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentManagement.Data.Data
{
    public class ApartmentInfo
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public decimal Rent { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreateDate { get; set; }

    }
}
