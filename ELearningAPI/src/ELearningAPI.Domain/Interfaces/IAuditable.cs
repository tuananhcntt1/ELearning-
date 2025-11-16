using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningAPI.Domain.Interfaces
{
    public interface IAuditable
    {
        DateTime CreatedDate { get; set; }
        Guid CreatedBy { get; set; }
        DateTime? LastModified { get; set; }
        Guid? LastModifiedBy { get; set; }
    }
}
