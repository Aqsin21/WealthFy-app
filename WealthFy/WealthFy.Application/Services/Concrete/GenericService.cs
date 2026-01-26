using System.Linq.Expressions;
using WealthFy.Application.Services.Abstract;
using WealthFy.
namespace WealthFy.Application.Services.Concrete
{
    public class GenericService<T> : IGenericService<T> where T : class
    {
        protected readonly IGenericRepository<T> _repository;
        public GenericService(IGenericRepository<T> repository)
        {
            _repository = repository;
        }
        public async Task<T> CreateAsync(T entity)
        {
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
            return entity;
        }
        public async Task<T> UpdateAsync(T entity)
        {
            await _repository.UpdateAsync(entity);
            await _repository.SaveChangesAsync();
            return entity;
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
            return await _repository.SaveChangesAsync() > 0;
        }
        public async Task<IEnumerable<T>> GetAllAsync()
            => await _repository.GetAllAsync();
        public async Task<IEnumerable<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            params Expression<Func<T, object>>[] includes)
            => await _repository.GetAllAsync(filter, includes);

        public async Task<T?> GetByIdAsync(Guid id, params Expression<Func<T, object>>[] includes)
            => await _repository.GetByIdAsync(id, includes);

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
            => await _repository.AnyAsync(predicate);
    }
}
