using FitnessTracker.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<MuscleGroup> MuscleGroups => Set<MuscleGroup>();

    public DbSet<Exercise> Exercises => Set<Exercise>();

    public DbSet<Workout> Workouts => Set<Workout>();

    public DbSet<WorkoutExercise> WorkoutExercises => Set<WorkoutExercise>();

    public DbSet<WorkoutPlan> WorkoutPlans => Set<WorkoutPlan>();

    public DbSet<WorkoutPlanExercise> WorkoutPlanExercises => Set<WorkoutPlanExercise>();

    public DbSet<Meal> Meals => Set<Meal>();

    public DbSet<WeightLog> WeightLogs => Set<WeightLog>();

    public DbSet<Goal> Goals => Set<Goal>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<MuscleGroup>()
            .HasIndex(m => m.Name)
            .IsUnique();

        builder.Entity<Exercise>()
            .Property(e => e.CaloriesPerMinute)
            .HasPrecision(6, 2);

        builder.Entity<Workout>()
            .Property(w => w.TotalCalories)
            .HasPrecision(8, 2);

        builder.Entity<WorkoutExercise>()
            .Property(we => we.Weight)
            .HasPrecision(6, 2);

        builder.Entity<Meal>()
            .Property(m => m.Protein)
            .HasPrecision(7, 2);

        builder.Entity<Meal>()
            .Property(m => m.Carbs)
            .HasPrecision(7, 2);

        builder.Entity<Meal>()
            .Property(m => m.Fat)
            .HasPrecision(7, 2);

        builder.Entity<WeightLog>()
            .Property(w => w.Weight)
            .HasPrecision(6, 2);

        builder.Entity<ApplicationUser>()
            .Property(u => u.Weight)
            .HasPrecision(6, 2);

        builder.Entity<Goal>()
            .Property(g => g.TargetValue)
            .HasPrecision(8, 2);

        builder.Entity<WeightLog>()
            .HasIndex(w => new { w.UserId, w.Date })
            .IsUnique();

        builder.Entity<Workout>()
            .HasOne(w => w.User)
            .WithMany(u => u.Workouts)
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Meal>()
            .HasOne(m => m.User)
            .WithMany(u => u.Meals)
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<WeightLog>()
            .HasOne(w => w.User)
            .WithMany(u => u.WeightLogs)
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Goal>()
            .HasOne(g => g.User)
            .WithMany(u => u.Goals)
            .HasForeignKey(g => g.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<WorkoutPlan>()
            .HasOne(p => p.User)
            .WithMany(u => u.WorkoutPlans)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Exercise>()
            .HasOne(e => e.MuscleGroup)
            .WithMany(g => g.Exercises)
            .HasForeignKey(e => e.MuscleGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<WorkoutExercise>()
            .HasOne(we => we.Exercise)
            .WithMany(e => e.WorkoutExercises)
            .HasForeignKey(we => we.ExerciseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<WorkoutPlanExercise>()
            .HasOne(pe => pe.Exercise)
            .WithMany(e => e.WorkoutPlanExercises)
            .HasForeignKey(pe => pe.ExerciseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
