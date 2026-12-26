using ApartmentManagement.Business.DTOs;
using ApartmentManagement.Business.Interfaces;
using ApartmentManagement.Data.Data;
using ApartmentManagement.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentManagement.Business.Services
{
    public class ApartmentService : IApartmentService
    {
        private readonly IApartmentRepository apartmentRepository;
        public ApartmentService(IApartmentRepository _apartmentRepository)
        {
            apartmentRepository = _apartmentRepository;

        }


        public async Task<List<ApartmentInfoDTO>> GetAll()
        {
            var result = await apartmentRepository.GetAll();

            return result.Select(x => new ApartmentInfoDTO(x)).ToList();

        }

        public async Task<ApartmentInfoDTO> Get(int id)
        {
            var result = await apartmentRepository.Get(id);

            return new ApartmentInfoDTO(result);

        }

        public async Task<ApartmentInfoDTO> Save(ApartmentInfoDTO ap)
        {

            var Model = new ApartmentInfo();
            Model.Address = ap.Address;
            Model.City = ap.City;
            Model.Name = ap.Name;
            Model.Description = ap.Description;
            Model.Rent = ap.Rent;
            Model.CreateDate = DateTime.Now;
            Model.IsActive = ap.IsActive;
            var result = await apartmentRepository.Save(Model);

            return new ApartmentInfoDTO(result);

        }
    }
}
