using ApiCoreHospitales.Data;
using ApiCoreHospitales.Models;
using ApiCoreHospitales.Repositories.interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiCoreHospitales.Repositories
{
    public class RepositoryHospitalImpl:IRepositoryHospital
    {

        private readonly HospitalContext context;

        public RepositoryHospitalImpl(HospitalContext context)
        {
            this.context = context;
        }


        public async Task<List<Hospital>> GetHospitalsAsync()
        {

            return await this.context.hospitals.ToListAsync();
        }

        public async Task<Hospital> GetHospitalAsync(int idHospital)
        {

            return await this.context.hospitals.Where(x => x.IdHospital == idHospital).FirstOrDefaultAsync();
        }
    }
}
