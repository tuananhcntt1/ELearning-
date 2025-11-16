using ELearningAPI.Domain.Common;

namespace ELearningAPI.Domain.Interfaces.Repositories
{
    public interface IAdminRepository<T, K> : IRepository<T, K>
        where T : BaseEntity<K>
    {

    }
}
