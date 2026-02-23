using Doan1.Data;

namespace Doan1.Repositories.UserClaims;

public class UserClaimsRepository(AppDbContext context) : Repository<Entities.UsersClaims>(context), IUserClaimsRepository
{
    
}