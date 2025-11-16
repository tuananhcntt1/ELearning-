using ELearningAPI.Application.Exceptions;
using ELearningAPI.Domain.Common;
using ELearningAPI.Domain.Interfaces;
using FluentValidation;

namespace ELearningAPI.Application.Validators
{
    public abstract class BaseValidator<T> : AbstractValidator<T>
    {
        protected readonly IUnitOfWork _unitOfWork;

        protected BaseValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        protected async Task<bool> EntityExistsAsync<TEntity>(Guid id, string? entityName = null)
            where TEntity : BaseEntity<Guid>
        {
            var query = await _unitOfWork.GetRepository<TEntity, Guid>().GetQueryAsync();
            var exists = query.Any(e => e.Id == id);

            if (!exists)
            {
                var name = entityName ?? typeof(TEntity).Name;
                throw new BadRequestException($"{name} with ID {id} was not found.");
            }

            return true;
        }
    }
}
