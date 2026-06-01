using Microsoft.EntityFrameworkCore;
using PruebaServerless.Data;
using PruebaServerless.Models;

namespace PruebaServerless.Repositories
{
    public class HospitalRepository
    {
        private AppDbContext context;

        public HospitalRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            return await this.context.Departamentos.ToListAsync();
        }

        public async Task<Departamento> FindDepartamentoAsync(int id)
        {
            return await this.context.Departamentos.FirstOrDefaultAsync(d => d.IdDepartamento == id);
        }

        private async Task<int> GetMaxId()
        {
            return await this.context.Departamentos.MaxAsync(d => d.IdDepartamento) + 1;
        }

        public async Task AddDepartamentoAsync(string nombre, string localidad)
        {
            Departamento departamento = new Departamento
            {
                IdDepartamento = await this.GetMaxId(),
                Nombre = nombre,
                Localidad = localidad
            };

            await this.context.Departamentos.AddAsync(departamento);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateDepartamentoAsync(int id, string nombre, string localidad)
        {
            Departamento departamento = await this.FindDepartamentoAsync(id);
            if (departamento != null)
            {
                departamento.Nombre = nombre;
                departamento.Localidad = localidad;
                this.context.Departamentos.Update(departamento);
                await this.context.SaveChangesAsync();
            }
        }

        public async Task DeleteDepartamentoAsync(int id)
        {
            Departamento departamento = await this.FindDepartamentoAsync(id);
            if (departamento != null)
            {
                this.context.Departamentos.Remove(departamento);
                await this.context.SaveChangesAsync();
            }
        }
    }
}