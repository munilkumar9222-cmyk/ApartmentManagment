using ApartmentManagement.Business.DTOs;
using ApartmentManagement.Data.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentManagement.Business.Interfaces
{
    public interface IApartmentService
    {

        public Task<List<ApartmentInfoDTO>> GetAll();

        public Task<ApartmentInfoDTO> Get(int id);

        public Task<ApartmentInfoDTO> Save(ApartmentInfoDTO ap);

    }
}
