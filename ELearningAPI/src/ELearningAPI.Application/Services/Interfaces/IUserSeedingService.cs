using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface IUserSeedingService
    {
        /// <summary>
        /// Seeding users from json file.
        /// </summary>
        Task SeedUsersFromJsonAsync();
    }
}
