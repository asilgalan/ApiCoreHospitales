using ApiCoreHospitales.Models;
using ApiCoreHospitales.Repositories;
using ApiCoreHospitales.Repositories.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiCoreHospitales.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HospitalController : ControllerBase
    {

        private readonly IRepositoryHospital repository;

        public HospitalController(IRepositoryHospital repository)
        {
            this.repository = repository;
        }


        [HttpGet("all")]
        public async Task<ActionResult<List<Hospital>>> GetHospitales()
        {

            return await this.repository.GetHospitalsAsync();
        }
        [HttpGet("find/{id}")]
        public async Task<ActionResult<Hospital>> GetHospital(int id)
        {
            return await this.repository.GetHospitalAsync(id);
        }

    }
}
