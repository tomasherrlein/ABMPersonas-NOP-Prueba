using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.repositories
{
    public class SectoresRepository
    {
        private readonly AppDbContext _dbContext;

        public SectoresRepository(AppDbContext dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Sector>> GetAll()
        {
            return await _dbContext.Sectores.ToListAsync();
        }

    }
}
