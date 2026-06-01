using Microsoft.AspNetCore.Mvc;
using PruebaServerless.Models;
using PruebaServerless.Repositories;

namespace PruebaServerless.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HospitalController : ControllerBase
    {
        private HospitalRepository repo;

        public HospitalController(HospitalRepository repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartamentos()
        {
            List<Departamento> departamentos = await this.repo.GetDepartamentosAsync();
            return Ok(departamentos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartamento(int id)
        {
            Departamento departamento = await this.repo.FindDepartamentoAsync(id);
            if (departamento == null)
            {
                return NotFound();
            }
            return Ok(departamento);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDepartamento(Departamento departamento)
        {
            await this.repo.AddDepartamentoAsync(departamento.Nombre, departamento.Localidad);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateDepartamento(Departamento departamento)
        {
            await this.repo.UpdateDepartamentoAsync(departamento.IdDepartamento, departamento.Nombre, departamento.Localidad);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartamento(int id)
        {
            await this.repo.DeleteDepartamentoAsync(id);
            return Ok();
        }
    }
}