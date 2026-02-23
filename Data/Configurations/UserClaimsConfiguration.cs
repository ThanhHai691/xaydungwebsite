using Doan1.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Doan1.Data;

public class UserClaimsConfiguration: IEntityTypeConfiguration<UsersClaims>
{
    public void Configure(EntityTypeBuilder<UsersClaims> builder)
    {
        builder.HasOne(user => user.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);
            
    }
}