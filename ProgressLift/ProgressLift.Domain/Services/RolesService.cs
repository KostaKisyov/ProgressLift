using ProgressLift.Domain.Interfaces;
using ProgressLift.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgressLift.Domain.Services
{
    public class RolesService : IRolesService
    {
        public IRolesRepository _rolesRepository;

        public RolesService(IRolesRepository rolesRepository)
        {
            _rolesRepository = rolesRepository;
        }

        public async Task<List<Role>> GetAll()
        {
            return await _rolesRepository.GetAll();
        }

        public async Task<Role> GetById(int userId)
        {
            return await _rolesRepository.GetById(userId);
        }
    }
}

