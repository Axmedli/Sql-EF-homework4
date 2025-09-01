using Microsoft.EntityFrameworkCore;

class AcademyContext :DbContext
{
    public AcademyContext()
    {
        Database.EnsureCreated();
    }

    public DbSet<Groups> Groups { get; set; }
    public DbSet<Departments> Departments { get; set; }
    public DbSet<Faculties> Faculties { get; set; }
    public DbSet<Teachers> Teachers { get; set; }
    public DbSet<Students> students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.
            UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=Academy;Integrated Security=SSPI;Trust Server Certificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Groups
        modelBuilder
            .Entity<Groups>()
            .HasKey(x => x.GroupId);

        modelBuilder
           .Entity<Groups>()
           .Property(x => x.GroupId)
           .HasColumnName("Id")
           .ValueGeneratedOnAdd();

        modelBuilder
            .Entity<Departments>()
            .HasIndex(x => x.Name)
            .IsUnique();

        modelBuilder
            .Entity<Groups>()
            .Property(x => x.Name)
            .HasMaxLength(10);

        modelBuilder
            .Entity<Groups>()
            .ToTable(x => x.HasCheckConstraint("CK_Groups_Name_NotEmpty", "LEN(Name) > 0"));

        modelBuilder
            .Entity<Groups>()
            .ToTable(x => x.HasCheckConstraint("CK_Groups_Rating",
            "Rating >=0 AND Rating <=5"));

        modelBuilder
            .Entity<Groups>()
            .ToTable(x => x.HasCheckConstraint("CK_Groups_Year",
            "Year >=1 AND Year <=4"));

        //Departments
        modelBuilder
            .Entity<Departments>()
            .HasKey(x => x.DepartmentId);

        modelBuilder
           .Entity<Departments>()
           .Property(x => x.DepartmentId)
           .HasColumnName("Id")
           .ValueGeneratedOnAdd();

        modelBuilder
            .Entity<Departments>()
            .Property(x => x.Financing)
            .HasDefaultValue(0);

        modelBuilder
            .Entity<Departments>()
            .ToTable(x => x.HasCheckConstraint("CK_Departments_Financing",
            "Financing >=0"));

        modelBuilder
            .Entity<Departments>()
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        //Faculties
        modelBuilder
            .Entity<Faculties>()
            .HasKey(x => x.FacultyId);

        modelBuilder
           .Entity<Faculties>()
           .Property(x => x.FacultyId)
           .HasColumnName("Id")
           .ValueGeneratedOnAdd();

        modelBuilder
            .Entity<Faculties>()
            .Property(x => x.Name)
            .HasMaxLength(100);

        modelBuilder
            .Entity<Faculties>()
            .ToTable(x => x.HasCheckConstraint("CK_Faculties_Name_NotEmpty", "LEN(Name) > 0"));    

        modelBuilder
            .Entity<Faculties>()
            .HasIndex(x => x.Name)
            .IsUnique();

        //Teachers
        modelBuilder
            .Entity<Teachers>()
            .HasKey(x => x.TeacherId);

        modelBuilder
              .Entity<Teachers>()
              .Property(x => x.TeacherId)
              .HasColumnName("Id")
              .ValueGeneratedOnAdd();

        modelBuilder
            .Entity<Teachers>()
            .ToTable(x => x.HasCheckConstraint("CK_Teachers_EmploymentDate",
             "EmploymentDate >= '1990-01-01'"));

        modelBuilder
            .Entity<Teachers>()
            .ToTable(x => x.HasCheckConstraint("CK_Teachers_FirstName_NotEmpty", "LEN(FirstName) > 0"));

        modelBuilder
            .Entity<Teachers>()
            .Property(x => x.Premium)
            .HasDefaultValue(0);

        modelBuilder
            .Entity<Teachers>()
            .ToTable(x => x.HasCheckConstraint("CK_Teachers_Premium",
            "Premium >=0"));

        modelBuilder
            .Entity<Teachers>()
            .ToTable(x => x.HasCheckConstraint("CK_Teachers_Salary",
            "Salary>0"));

        modelBuilder
            .Entity<Teachers>()
            .ToTable(x => x.HasCheckConstraint("CK_Teachers_LastName_NotEmpty", "LEN(LastName) > 0"));

        //Students
        modelBuilder
            .Entity<Students>()
            .HasKey(x => x.StudentId);

        modelBuilder .Entity<Students>()
              .Property(x => x.StudentId)
              .HasColumnName("Id")
              .ValueGeneratedOnAdd();

        modelBuilder
            .Entity<Students>()
            .ToTable(x=>x.HasCheckConstraint("CK_Student_FirstName_NotEmpty", "LEN(FirstName) > 0"));

        modelBuilder
            .Entity<Students>()
            .ToTable(x => x.HasCheckConstraint("CK_Student_LastName_NotEmpty", "LEN(LastName) > 0"));

    }
}