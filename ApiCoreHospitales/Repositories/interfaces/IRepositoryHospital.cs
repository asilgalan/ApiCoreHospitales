using ApiCoreHospitales.Models;
using System.Reflection.Metadata.Ecma335;

namespace ApiCoreHospitales.Repositories.interfaces
{
    public interface IRepositoryHospital
    {

        public Task<List<Hospital>> GetHospitalsAsync();

        public Task<Hospital> GetHospitalAsync(int idHospital);
    }
}
