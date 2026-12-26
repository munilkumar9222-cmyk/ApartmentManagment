using ApartmentManagement.Data.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentManagement.Business.DTOs
{
    public class ApartmentInfoDTO
    {

        public int Id { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public decimal Rent { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreateDate { get; set; }

        public ApartmentInfoDTO()
        {
        }
        public  ApartmentInfoDTO(ApartmentInfo ap)
        {
            this.Id = ap.Id;
            this.Name = ap.Name;
            this.Description = ap.Description;
            this.CreateDate = ap.CreateDate;
            this.Rent = ap.Rent;
            this.City = ap.City;
            this.Address = ap.Address;
            this.IsActive = ap.IsActive;
        }

    }
}
