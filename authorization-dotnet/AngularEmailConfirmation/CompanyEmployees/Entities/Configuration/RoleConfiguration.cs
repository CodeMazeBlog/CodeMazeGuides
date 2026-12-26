using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CompanyEmployees.Entities.Configuration;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            new IdentityRole
            {
                Id = "5b0e4c1f-3d6a-4e0b-9f57-0a7c2d9e4b61",
                ConcurrencyStamp = "d2a6f0b8-7c35-4b1e-8a94-6e1f3c5d7a20",
                Name = "Viewer",
                NormalizedName = "VIEWER"
            },
            new IdentityRole
            {
                Id = "c81f7a35-92be-4d48-b6a3-1e5d8f0c7b92",
                ConcurrencyStamp = "0f9d3e7a-5b14-4c86-a2d0-8b6e4f1c9d53",
                Name = "Administrator",
                NormalizedName = "ADMINISTRATOR"
            }
        );
    }
}
