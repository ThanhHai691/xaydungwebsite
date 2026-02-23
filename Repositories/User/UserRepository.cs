using Doan1.Data;

namespace Doan1.Repositories.User;

public class UserRepository(AppDbContext context): Repository<Entities.User>(context), IUserRepository
{
    
}