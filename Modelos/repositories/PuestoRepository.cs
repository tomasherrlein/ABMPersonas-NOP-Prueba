using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.repositories
{
    public class PuestosRepository
    {
        private readonly AppDbContext _dbContext;

        public PuestosRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Puesto>> GetAllBySector(int idSector)
        {
            return await _dbContext.Puestos.Where(p => p.SectorId == idSector).ToListAsync();
        }

    }
}
