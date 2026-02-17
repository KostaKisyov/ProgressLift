using Microsoft.EntityFrameworkCore;

namespace ProgressLift.Infrastructure.EntityModel
{
    public class ProgressLiftDbContext : DbContext
    {
        public ProgressLiftDbContext(DbContextOptions<ProgressLiftDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<UserEntity> Users { get; set; } = null!;
        public virtual DbSet<ExerciseEntity> Exercises { get; set; } = null!;
        public virtual DbSet<MealEntity> Meals { get; set; } = null!;
        public DbSet<RoleEntity> Roles { get; set; }
        public DbSet<UserRoleEntity> UserRoles { get; set; }
        public DbSet<ExerciseTypeEntity> ExerciseType { get; set; } = null!;

        public DbSet<ScheduleEntity> Schedules { get; set; } = null!;
        public DbSet<ScheduleTemplateEntity> ScheduleTemplates { get; set; } = null!;

        public DbSet<ScheduleTrainingDayEntity> ScheduleTrainingDays { get; set; } = null!;
        public DbSet<ScheduleTemplateTrainingDayEntity> ScheduleTemplateTrainingDays { get; set; } = null!;

        public DbSet<ScheduleTrainingDaysExercisesEntity> ScheduleTrainingDaysExercises { get; set; } = null!;
        public DbSet<ScheduleTemplateTrainingDayExerciseTypeEntity> ScheduleTemplateTrainingDayExerciseTypes { get; set; } = null!;



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserEntity>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.Email).HasMaxLength(100).IsRequired();

                entity.Property(e => e.PasswordHash).HasMaxLength(256).IsRequired();

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("getdate()");
            });

            modelBuilder.Entity<ExerciseTypeEntity>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(e => e.Description)
                      .HasMaxLength(250);

                entity.Property(e => e.MuscleGroup)
                      .HasMaxLength(50);

                entity.Property(e => e.DifficultyLevel)
                      .HasMaxLength(50);

                entity.HasOne(e => e.Trainer)
                      .WithMany()
                      .HasForeignKey(e => e.TrainerId);

            });

            modelBuilder.Entity<ExerciseEntity>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.ExerciseName)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Sets)
                        .IsRequired();

                entity.Property(e => e.Reps)
                        .IsRequired();

                entity.Property(e => e.Weight)
                        .IsRequired();

                entity.HasOne(entity => entity.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId);

            });

            modelBuilder.Entity<MealEntity>(entity =>
            {
                entity.ToTable("Meals");

                entity.HasKey(m => m.Id);

                entity.Property(m => m.MealName)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(m => m.Calories)
                      .IsRequired();

                entity.Property(m => m.Protein)
                      .IsRequired();

                entity.Property(m => m.Carbohydrates)
                      .IsRequired();

                entity.Property(m => m.Fats)
                      .IsRequired();

                entity.HasOne<UserEntity>()
                      .WithMany()
                      .HasForeignKey(m => m.UserId);
            });

            modelBuilder.Entity<RoleEntity>(entity =>
            {
                entity.HasKey(r => r.Id);

                entity.Property(r => r.Name)
                      .HasMaxLength(50)
                      .IsRequired();
            });


            modelBuilder.Entity<UserRoleEntity>(entity =>
            {
                entity.HasKey(ur => new { ur.UserId, ur.RoleId });

                entity.HasOne(ur => ur.User)
                        .WithMany(u => u.UserRoles)
                        .HasForeignKey(ur => ur.UserId);

                entity.HasOne(ur => ur.Role)
                      .WithMany()
                      .HasForeignKey(ur => ur.RoleId);
            });

            modelBuilder.Entity<RoleEntity>().HasData(
                new RoleEntity { Id = 1, Name = "Trainer" },
                new RoleEntity { Id = 2, Name = "Trainee" }
            );

            modelBuilder.Entity<ScheduleEntity>(entity =>
            {
                entity.HasKey(s => s.Id);

                entity.Property(s => s.Name)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.HasOne(s => s.User)
                      .WithMany()
                      .HasForeignKey(s => s.UserId);

                entity.HasMany(s => s.ScheduleTrainingDays)
                      .WithOne(std => std.Schedule)
                      .HasForeignKey(std => std.ScheduleId);
            });

            modelBuilder.Entity<ScheduleTemplateEntity>(entity =>
            {
                entity.HasKey(st => st.Id);

                entity.Property(st => st.Name)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.HasOne(st => st.User)
                      .WithMany()
                      .HasForeignKey(st => st.UserId);

                entity.HasMany(st => st.ScheduleTemplateTrainingDays)
                      .WithOne(td => td.ScheduleTemplate)
                      .HasForeignKey(td => td.ScheduleTemplateId);
            });

            modelBuilder.Entity<ScheduleTrainingDayEntity>(entity =>
            {
                entity.HasKey(td => td.Id);

                entity.Property(td => td.DayName)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.HasOne(td => td.Schedule)
                        .WithMany(s => s.ScheduleTrainingDays)
                        .HasForeignKey(td => td.ScheduleId);

                entity.HasMany(td => td.ScheduleTrainingDaysExercises)
                        .WithOne(e => e.ScheduleTrainingDay)
                        .HasForeignKey(e => e.ScheduleTrainingDayId);
            });

            modelBuilder.Entity<ScheduleTemplateTrainingDayEntity>(entity =>
            {
                entity.HasKey(td => td.Id);

                entity.Property(td => td.DayName)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.HasOne(td => td.ScheduleTemplate)
                        .WithMany(st => st.ScheduleTemplateTrainingDays)
                        .HasForeignKey(td => td.ScheduleTemplateId);

                entity.HasMany(td => td.ScheduleTemplateTrainingDaysExerciseTypes)
                      .WithOne(e => e.ScheduleTemplateTrainingDay)
                      .HasForeignKey(e => e.ScheduleTemplateTrainingDayId);
            });

            modelBuilder.Entity<ScheduleTrainingDaysExercisesEntity>(entity =>
            {
                entity.HasKey(e => new { e.ScheduleTrainingDayId, e.ExerciseId });

                entity.HasOne(e => e.ScheduleTrainingDay)
                      .WithMany(td => td.ScheduleTrainingDaysExercises)
                      .HasForeignKey(e => e.ScheduleTrainingDayId)
                 .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Exercise)
                      .WithMany()
                      .HasForeignKey(e => e.ExerciseId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ScheduleTemplateTrainingDayExerciseTypeEntity>(entity =>
            {
                entity.HasKey(e => new { e.ScheduleTemplateTrainingDayId, e.ExerciseTypeId });

                entity.HasOne(e => e.ScheduleTemplateTrainingDay)
                      .WithMany(td => td.ScheduleTemplateTrainingDaysExerciseTypes)
                      .HasForeignKey(e => e.ScheduleTemplateTrainingDayId)
                       .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ExerciseType)
                      .WithMany()
                      .HasForeignKey(e => e.ExerciseTypeId)
                       .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
