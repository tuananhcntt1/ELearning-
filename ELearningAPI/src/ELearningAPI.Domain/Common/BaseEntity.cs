using ELearningAPI.Domain.Interfaces;

namespace ELearningAPI.Domain.Common
{
    public class BaseEntity<T> 
    {
        public T Id { get; set; } = default!;
    }
}
