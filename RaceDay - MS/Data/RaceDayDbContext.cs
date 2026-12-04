using Microsoft.EntityFrameworkCore;
using RaceDay___MS.Model;


// References
// Lecturer demo project - CampusLibraryiAPI (LibraryDbContext) https://mystudies.iie.edu.za/d2l/le/lessons/95411/topics/7207054
// https://learn.microsoft.com/en-us/ef/core/modeling/relationships
// https://learn.microsoft.com/en-us/ef/core/modeling/indexes
// https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-7.0/breaking-changes#sqlserver-tables-with-triggers

namespace RaceDay___MS.Data
{
    public class RaceDayDbContext : DbContext
    {
        public RaceDayDbContext(
            DbContextOptions<RaceDayDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Location> Locations => Set<Location>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<Result> Results => Set<Result>();


        //This methods maps the model classes  with the tables that already exist in SSMS.
        protected override void OnModelCreating(
        ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //User table structure with all the constraint applied
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users", t => t.HasCheckConstraint("Users_Role", "[Role] IN ('Organizer', 'Participant')"));
                entity.HasKey(u => u.UserId);
                entity.Property(u => u.FullName).HasMaxLength(100).IsRequired();
                entity.Property(u => u.Role).IsRequired();
                entity.Property(u => u.DateOfBirth).HasColumnType("date");
                entity.Property(u => u.Email).HasMaxLength(150).IsRequired();
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.CellNumber);
                entity.Property(u => u.Profile_Pic);
            });

            //Location table structure with all the constraint applied
            modelBuilder.Entity<Location>(entity =>
            {
                entity.ToTable("Location");
                entity.HasKey(l => l.LocationId);
                entity.Property(l => l.LocationName).HasMaxLength(150).IsRequired();
                entity.Property(l => l.Address).HasMaxLength(200);
                entity.Property(l => l.Province).HasMaxLength(100);
                entity.Property(l => l.Coordinates).HasMaxLength(50);
            });

            //Event table structure with all the constraint applied
            modelBuilder.Entity<Event>(entity =>
            {
                entity.ToTable("Event", t => t.HasCheckConstraint("Event_EventType", "[EventType] IN ('Run','Walk','Cycle')"));

                entity.HasKey(e => e.EventId);
                entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
                entity.Property(e => e.EventDate).HasColumnType("datetime");
                entity.Property(e => e.Distance).HasPrecision(5, 2);
                entity.Property(e => e.EventType).HasMaxLength(20).IsRequired();
                entity.Property(e => e.ImageUrl).HasMaxLength(500);

                // 1 - M relationship between location and event
                entity.HasOne(e => e.Location)
                    .WithMany(l => l.Events)
                    .HasForeignKey(e => e.LocationId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 1 - M relationship between user and event
                entity.HasOne(e => e.Organizer)
                    .WithMany(u => u.Events)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            //Category table structure with all the constraint applied
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories", t =>
                {
                    t.HasCheckConstraint("Categories_Type", "[CategoryType] IN ('Age','Distance')");
                    t.HasTrigger("One_CategoryType_PerEvent");
                });

                entity.HasKey(c => c.CategoryId);
                entity.Property(c => c.CategoryType).HasMaxLength(20).IsRequired();
                entity.Property(c => c.CategoryName).HasMaxLength(50).IsRequired();
                entity.HasIndex(c => new { c.EventId, c.CategoryType, c.CategoryName }).IsUnique();

                //  1 - M Categories relationship (Defines) between Event and categories
                entity.HasOne(c => c.Event)
                    .WithMany(e => e.Categories)
                    .HasForeignKey(c => c.EventId);
            });


            //Enrollment table structure with all the constraint applied
            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.ToTable("Enrollment", t => t.HasCheckConstraint("Enrollment_Status", "[Status] IN ('Registered','Cancelled','Completed')"));

                entity.HasKey(e => e.EnrollmentId);
                entity.Property(e => e.EnrollmentDate).HasColumnType("datetime");
                entity.Property(e => e.Status).HasMaxLength(20).IsRequired();

                // A participant can only enrol once per event
                entity.HasIndex(e => new { e.UserId, e.EventId }).IsUnique();

                //  1 - M relationship between categories and Enrollment
                entity.HasOne(e => e.Category)
                    .WithMany(c => c.Enrollments)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 1 - M relationship betweenUsers and Enrollment
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Enrollments)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // 1 - M relationship between event and Enrollment
                entity.HasOne(e => e.Event)
                    .WithMany(ev => ev.Enrollments)
                    .HasForeignKey(e => e.EventId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            //Result table structure with all the constraint applied
            modelBuilder.Entity<Result>(entity =>
            {
                entity.ToTable("Results");
                entity.HasKey(r => r.ResultId);
                entity.Property(r => r.FinishingTime).HasColumnType("time");


                entity.HasOne(r => r.Enrollment)
                    .WithOne(e => e.Result)
                    .HasForeignKey<Result>(r => r.EnrollmentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        }
        }
    }
