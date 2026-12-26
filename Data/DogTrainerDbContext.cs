using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DogTrainer.Data;

public sealed class DogTrainerDbContext(DbContextOptions<DogTrainerDbContext> options)
    : IdentityUserContext<IdentityUser>(options)
{
}
