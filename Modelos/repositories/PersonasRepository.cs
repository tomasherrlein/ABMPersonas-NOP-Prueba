using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.repositories
{
    public class PersonasRepository
    {
        private readonly AppDbContext _dbContext;
        public PersonasRepository(AppDbContext dbContext) 
        {
            _dbContext = dbContext;   
        }

        public async Task<IEnumerable<Persona>> GetAllAsync()
        {
            return await _dbContext.Personas
                                .Include(pe => pe.Puesto)
                                .ThenInclude(pu => pu.Sector)
                                .ToListAsync();
        }

        public async Task<Persona?> GetByIdAsync(int id)
        {
            var persona = await _dbContext.Personas.FindAsync(id);
            return persona;
        }

        public async Task<bool> CreateAsync(Persona persona)
        {
            if (persona == null) 
            {
                return false;
            }

            await _dbContext.Personas.AddAsync(persona);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var persona = await _dbContext.Personas.FindAsync(id);

            if (persona == null) 
            { 
                return false; 
            }

            _dbContext.Personas.Remove(persona);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(Persona persona)
        {
            var personaEF = await _dbContext.Personas.FindAsync(persona.Id);

            if (personaEF == null)
            {
                return false;
            }

            _dbContext.Entry(personaEF).CurrentValues.SetValues(persona);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
