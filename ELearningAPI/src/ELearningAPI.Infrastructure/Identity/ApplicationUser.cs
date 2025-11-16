using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {

        public virtual DomainUser User { get; set; }

    }
}
