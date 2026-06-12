using FitnessTracker.Models.Entities;
using FitnessTracker.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Data;

public static class DbInitializer
{
    public const string AdminEmail = "admin@fitness.local";
    public const string AdminPassword = "Admin123!";
    public const string DemoEmail = "demo@fitness.local";
    public const string DemoPassword = "Demo123!";

    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        await EnsureRoleAsync(roleManager, "Admin");
        await EnsureRoleAsync(roleManager, "User");

        var admin = await EnsureUserAsync(
            userManager,
            AdminEmail,
            AdminPassword,
            "Админ",
            "Потребител",
            Gender.NotSpecified,
            178,
            78,
            FitnessGoal.Maintain);

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var result = await userManager.AddToRoleAsync(admin, "Admin");
            if (!result.Succeeded)
            {
                ThrowSeedRoleError(admin.Email, "Admin", result);
            }
        }

        var demo = await EnsureUserAsync(
            userManager,
            DemoEmail,
            DemoPassword,
            "Демо",
            "Атлет",
            Gender.Male,
            180,
            82,
            FitnessGoal.Lose);

        if (!await userManager.IsInRoleAsync(demo, "User"))
        {
            var result = await userManager.AddToRoleAsync(demo, "User");
            if (!result.Succeeded)
            {
                ThrowSeedRoleError(demo.Email, "User", result);
            }
        }

        await SeedReferenceDataAsync(context);
        await SeedDemoActivityAsync(context, demo.Id);
    }

    private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    private static void ThrowSeedRoleError(string? email, string roleName, IdentityResult result)
    {
        var errors = string.Join("; ", result.Errors.Select(e => e.Description));
        throw new InvalidOperationException($"Could not add seeded user {email} to role {roleName}: {errors}");
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string firstName,
        string lastName,
        Gender gender,
        int height,
        decimal weight,
        FitnessGoal goal)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is not null)
        {
            return user;
        }

        user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = firstName,
            LastName = lastName,
            DateOfBirth = new DateTime(1998, 5, 17),
            Gender = gender,
            Height = height,
            Weight = weight,
            Goal = goal,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Could not seed user {email}: {errors}");
        }

        return user;
    }

    private static async Task SeedReferenceDataAsync(ApplicationDbContext context)
    {
        if (!await context.MuscleGroups.AnyAsync())
        {
            var groups = new[]
            {
                new MuscleGroup { Name = "Chest", Description = "Упражнения за гърди и избутващи движения." },
                new MuscleGroup { Name = "Back", Description = "Упражнения за гръб, дърпащи движения и стойка." },
                new MuscleGroup { Name = "Legs", Description = "Упражнения за бедра и цялостна сила на краката." },
                new MuscleGroup { Name = "Shoulders", Description = "Упражнения за раменен пояс." },
                new MuscleGroup { Name = "Arms", Description = "Упражнения за бицепс, трицепс и предмишници." },
                new MuscleGroup { Name = "Core", Description = "Упражнения за коремна мускулатура и стабилност." },
                new MuscleGroup { Name = "Cardio", Description = "Кардио натоварвания и издръжливост." },
                new MuscleGroup { Name = "Full Body", Description = "Комплексни упражнения за цяло тяло." },
                new MuscleGroup { Name = "Glutes", Description = "Упражнения за седалищна мускулатура." },
                new MuscleGroup { Name = "Calves", Description = "Упражнения за прасци." }
            };

            context.MuscleGroups.AddRange(groups);
            await context.SaveChangesAsync();
        }

        if (await context.Exercises.AnyAsync())
        {
            return;
        }

        var groupIds = await context.MuscleGroups.ToDictionaryAsync(g => g.Name, g => g.Id);

        var exercises = new[]
        {
            Exercise("Push-up", "Класическо упражнение със собствено тегло за гърди, рамене и трицепс.", "Chest", Difficulty.Beginner, 7.0m, "/css/exercise-placeholder.svg"),
            Exercise("Bench Press", "Базово избутващо упражнение с щанга за гърди и трицепс.", "Chest", Difficulty.Intermediate, 8.5m, "/css/exercise-placeholder.svg"),
            Exercise("Incline Dumbbell Press", "Избутване от наклон с дъмбели за горна част на гърдите.", "Chest", Difficulty.Intermediate, 8.0m, null),
            Exercise("Chest Fly", "Изолиращо упражнение за гърди с контролирана амплитуда.", "Chest", Difficulty.Beginner, 5.5m, null),
            Exercise("Pull-up", "Дърпащо упражнение със собствено тегло за гръб и бицепс.", "Back", Difficulty.Advanced, 8.0m, null),
            Exercise("Lat Pulldown", "Дърпане на скрипец за широк гръб.", "Back", Difficulty.Beginner, 6.5m, null),
            Exercise("Barbell Row", "Гребане с щанга за гръб и задно рамо.", "Back", Difficulty.Intermediate, 7.5m, null),
            Exercise("Deadlift", "Комплексно упражнение за гръб, крака и задната верига.", "Back", Difficulty.Advanced, 9.0m, null),
            Exercise("Squat", "Базово упражнение за крака и цялостна сила.", "Legs", Difficulty.Intermediate, 8.5m, null),
            Exercise("Leg Press", "Машинно упражнение за бедра с контролирано натоварване.", "Legs", Difficulty.Beginner, 7.0m, null),
            Exercise("Lunge", "Едностранно упражнение за бедра и баланс.", "Legs", Difficulty.Beginner, 7.0m, null),
            Exercise("Leg Curl", "Изолиращо упражнение за задно бедро.", "Legs", Difficulty.Beginner, 5.5m, null),
            Exercise("Overhead Press", "Избутване над глава за рамене и трицепс.", "Shoulders", Difficulty.Intermediate, 7.5m, null),
            Exercise("Lateral Raise", "Изолиращо упражнение за средно рамо.", "Shoulders", Difficulty.Beginner, 5.0m, null),
            Exercise("Face Pull", "Упражнение за задно рамо и здраве на раменете.", "Shoulders", Difficulty.Beginner, 5.5m, null),
            Exercise("Biceps Curl", "Класическо изолиращо упражнение за бицепс.", "Arms", Difficulty.Beginner, 4.5m, null),
            Exercise("Triceps Pushdown", "Изолиращо упражнение за трицепс на скрипец.", "Arms", Difficulty.Beginner, 4.5m, null),
            Exercise("Hammer Curl", "Вариация за бицепс и предмишница.", "Arms", Difficulty.Beginner, 4.8m, null),
            Exercise("Plank", "Изометрично упражнение за корем и стабилност.", "Core", Difficulty.Beginner, 4.0m, null),
            Exercise("Crunch", "Класическо упражнение за коремна мускулатура.", "Core", Difficulty.Beginner, 4.2m, null),
            Exercise("Russian Twist", "Ротационно упражнение за коси коремни мускули.", "Core", Difficulty.Intermediate, 5.0m, null),
            Exercise("Running", "Бягане със средно темпо за кардио издръжливост.", "Cardio", Difficulty.Intermediate, 11.0m, null),
            Exercise("Cycling", "Колоездене или велоергометър със средна интензивност.", "Cardio", Difficulty.Beginner, 8.0m, null),
            Exercise("Rowing Machine", "Кардио упражнение с участие на цяло тяло.", "Cardio", Difficulty.Intermediate, 9.0m, null),
            Exercise("Burpee", "Високоинтензивно упражнение за цяло тяло.", "Full Body", Difficulty.Advanced, 10.0m, null),
            Exercise("Kettlebell Swing", "Експлозивно упражнение за цяло тяло и ханш.", "Full Body", Difficulty.Intermediate, 9.0m, null),
            Exercise("Mountain Climber", "Динамично упражнение за кардио и core.", "Full Body", Difficulty.Intermediate, 8.5m, null),
            Exercise("Hip Thrust", "Упражнение за седалищна мускулатура и ханш.", "Glutes", Difficulty.Intermediate, 7.0m, null),
            Exercise("Glute Bridge", "Начинаещо упражнение за седалище и стабилност.", "Glutes", Difficulty.Beginner, 5.0m, null),
            Exercise("Standing Calf Raise", "Упражнение за прасци в изправено положение.", "Calves", Difficulty.Beginner, 4.5m, null)
        };

        foreach (var exercise in exercises)
        {
            exercise.MuscleGroupId = groupIds[exercise.MuscleGroup.Name];
            exercise.MuscleGroup = null!;
        }

        context.Exercises.AddRange(exercises);
        await context.SaveChangesAsync();

        Exercise Exercise(string name, string description, string group, Difficulty difficulty, decimal caloriesPerMinute, string? imageUrl)
        {
            return new Exercise
            {
                Name = name,
                Description = description,
                MuscleGroup = new MuscleGroup { Name = group },
                Difficulty = difficulty,
                CaloriesPerMinute = caloriesPerMinute,
                ImageUrl = imageUrl,
                IsPublic = true
            };
        }
    }

    private static async Task SeedDemoActivityAsync(ApplicationDbContext context, string demoUserId)
    {
        if (await context.Workouts.AnyAsync(w => w.UserId == demoUserId))
        {
            return;
        }

        var exercises = await context.Exercises.Take(8).ToListAsync();
        var today = DateTime.Today;

        var workouts = new List<Workout>();
        for (var i = 0; i < 7; i++)
        {
            var duration = 35 + i * 5;
            var exercise = exercises[i % exercises.Count];
            workouts.Add(new Workout
            {
                UserId = demoUserId,
                Date = today.AddDays(-i),
                DurationMinutes = duration,
                Notes = i == 0 ? "Сутрешна тренировка с умерено темпо." : "Демо тренировка за графиките.",
                TotalCalories = Math.Round(exercise.CaloriesPerMinute * duration, 2),
                WorkoutExercises = new List<WorkoutExercise>
                {
                    new()
                    {
                        ExerciseId = exercise.Id,
                        Sets = 3,
                        Reps = 10 + i,
                        Weight = i % 2 == 0 ? 40 + i * 2 : null,
                        DurationMinutes = duration
                    }
                }
            });
        }

        context.Workouts.AddRange(workouts);

        context.Meals.AddRange(
            new Meal { UserId = demoUserId, Date = today, MealType = MealType.Breakfast, FoodName = "Овесени ядки с банан", Calories = 430, Protein = 18, Carbs = 68, Fat = 9 },
            new Meal { UserId = demoUserId, Date = today, MealType = MealType.Lunch, FoodName = "Пилешко с ориз", Calories = 650, Protein = 45, Carbs = 72, Fat = 15 },
            new Meal { UserId = demoUserId, Date = today, MealType = MealType.Dinner, FoodName = "Салата с риба тон", Calories = 380, Protein = 35, Carbs = 20, Fat = 18 });

        context.WeightLogs.AddRange(
            new WeightLog { UserId = demoUserId, Date = today.AddDays(-28), Weight = 84.5m },
            new WeightLog { UserId = demoUserId, Date = today.AddDays(-21), Weight = 83.6m },
            new WeightLog { UserId = demoUserId, Date = today.AddDays(-14), Weight = 82.9m },
            new WeightLog { UserId = demoUserId, Date = today.AddDays(-7), Weight = 82.3m },
            new WeightLog { UserId = demoUserId, Date = today, Weight = 81.8m });

        context.Goals.Add(new Goal
        {
            UserId = demoUserId,
            GoalType = GoalType.WeightLoss,
            TargetValue = 78m,
            StartDate = today.AddDays(-28),
            TargetDate = today.AddDays(60),
            IsAchieved = false
        });

        var plan = new WorkoutPlan
        {
            UserId = demoUserId,
            Name = "Седмичен старт",
            Description = "Балансиран демо план за начинаещи.",
            CreatedAt = DateTime.UtcNow,
            WorkoutPlanExercises = new List<WorkoutPlanExercise>
            {
                new() { ExerciseId = exercises[0].Id, Sets = 3, Reps = 12, DayOfWeek = PlanDayOfWeek.Monday },
                new() { ExerciseId = exercises[4].Id, Sets = 3, Reps = 8, DayOfWeek = PlanDayOfWeek.Wednesday },
                new() { ExerciseId = exercises[6].Id, Sets = 4, Reps = 10, DayOfWeek = PlanDayOfWeek.Friday }
            }
        };
        context.WorkoutPlans.Add(plan);

        await context.SaveChangesAsync();
    }
}
