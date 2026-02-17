using ProgressLift.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgressLift.Domain.Interfaces
{
    public interface IRolesRepository
    {
        Task<List<Role>> GetAll();
        Task<Role> GetById(int id);
    }
}
