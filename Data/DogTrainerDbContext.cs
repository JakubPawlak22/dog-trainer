using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DogTrainer.Data;

public sealed class DogTrainerDbContext(DbContextOptions<DogTrainerDbContext> options)
    : IdentityUserContext<IdentityUser>(options)
{
    public DbSet<Exercise> Exercises => Set<Exercise>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        var exercise = builder.Entity<Exercise>();
        exercise.Property(e => e.Name).HasMaxLength(Exercise.MaxNameLength);
        exercise.Property(e => e.Description).HasMaxLength(Exercise.MaxDescriptionLength);
        exercise.HasIndex(e => e.NormalizedName).IsUnique();
    }
}
