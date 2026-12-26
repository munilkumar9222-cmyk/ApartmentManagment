using ApartmentManagement.Data.Configrations;
using ApartmentManagement.Data.Data;
using ApartmentManagement.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApartmentManagement.Data.Repositorys
{
    public class ApartmentRepository : IApartmentRepository
    {
        public readonly AppDBContext db;
        public ApartmentRepository(AppDBContext _db)
        {
            db = _db;

        }

        public async Task<List<ApartmentInfo>> GetAll()
        { 
              
           return await db.ApartmentInfo.ToListAsync();
        
        }

        public async Task<ApartmentInfo?> Get(int id)
        {

           return await db.ApartmentInfo.FirstOrDefaultAsync(x => x.Id == id);

        }


        public async Task<ApartmentInfo?> Save(ApartmentInfo ap)
        {

            await db.ApartmentInfo.AddAsync(ap);

            await db.SaveChangesAsync();

            return ap;

        }

    }
}
