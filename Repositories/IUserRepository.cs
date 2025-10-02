using WireframeApi.Models;

namespace WireframeApi.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User> GetByIdAsync(int id);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(int id);
        Task SaveAsync();

        Task<User> GetByICNumberAsync(string icNumber);
        Task<User> GetByPhoneNumberAsync(string phoneNumber);

        Task<User?> GetByEmailAsync(string email);
    }
}