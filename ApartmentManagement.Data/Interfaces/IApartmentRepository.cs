using ApartmentManagement.Data.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentManagement.Data.Interfaces
{
    public interface IApartmentRepository
    {


        public Task<List<ApartmentInfo>> GetAll();

        public Task<ApartmentInfo> Get(int id);

        public Task<ApartmentInfo> Save(ApartmentInfo ap);
    }
}
