using ListToDo.Entity;
using Microsoft.EntityFrameworkCore;
namespace ListToDo.Services
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TodoList> TodoLists => Set<TodoList>();

        public DbSet<TodoItem> TodoItems => Set<TodoItem>();

        public DbSet<User> Users => Set<User>();

        public DbSet<Tag> Tags => Set<Tag>();

        public DbSet<TodoItemTag> TodoItemTags => Set<TodoItemTag>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(user => user.Id);

                entity.Property(user => user.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(user => user.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.HasIndex(user => user.Email).IsUnique();

                entity.HasMany(user => user.TodoLists)
                    .WithOne(list => list.User)
                    .HasForeignKey(list => list.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasData(
                    new User { Id = 1, Name = "Алексей Иванов", Email = "alexey.ivanov@example.com" },
                    new User { Id = 2, Name = "Мария Петрова", Email = "maria.petrova@example.com" },
                    new User { Id = 3, Name = "Дмитрий Сидоров", Email = "dmitry.sidorov@example.com" },
                    new User { Id = 4, Name = "Анна Смирнова", Email = "anna.smirnova@example.com" },
                    new User { Id = 5, Name = "Иван Кузнецов", Email = "ivan.kuznetsov@example.com" });
            });

            modelBuilder.Entity<TodoList>(entity =>
            {
                entity.ToTable("TodoLists");
                entity.HasKey(list => list.Id);

                entity.Property(list => list.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.HasMany(list => list.TodoItems)
                    .WithOne(item => item.TodoList)
                    .HasForeignKey(item => item.TodoListId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasData(
                    new TodoList { Id = 1, Title = "Рабочие задачи", UserId = 1 },
                    new TodoList { Id = 2, Title = "Домашние дела", UserId = 1 },
                    new TodoList { Id = 3, Title = "Учебные проекты", UserId = 2 },
                    new TodoList { Id = 4, Title = "Покупки", UserId = 3 },
                    new TodoList { Id = 5, Title = "Планы на выходные", UserId = 4 });
            });

            modelBuilder.Entity<TodoItem>(entity =>
            {
                entity.ToTable("TodoItems");
                entity.HasKey(item => item.Id);

                entity.Property(item => item.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(item => item.Description)
                    .HasMaxLength(2000);

                entity.HasData(
                    new TodoItem
                    {
                        Id = 1,
                        Title = "Подготовить отчёт",
                        Description = "Собрать результаты за месяц и отправить руководителю.",
                        IsCompleted = false,
                        TodoListId = 1
                    },
                    new TodoItem
                    {
                        Id = 2,
                        Title = "Провести встречу",
                        Description = "Обсудить план работ с командой.",
                        IsCompleted = true,
                        TodoListId = 1
                    },
                    new TodoItem
                    {
                        Id = 3,
                        Title = "Купить продукты",
                        Description = "Молоко, хлеб, овощи и фрукты.",
                        IsCompleted = false,
                        TodoListId = 4
                    },
                    new TodoItem
                    {
                        Id = 4,
                        Title = "Сдать лабораторную работу",
                        Description = "Загрузить отчёт и защитить решение преподавателю.",
                        IsCompleted = false,
                        TodoListId = 3
                    },
                    new TodoItem
                    {
                        Id = 5,
                        Title = "Убраться в комнате",
                        Description = "Пропылесосить и разобрать вещи на столе.",
                        IsCompleted = true,
                        TodoListId = 2
                    });
            });

            modelBuilder.Entity<Tag>(entity =>
            {
                entity.ToTable("Tags");
                entity.HasKey(tag => tag.Id);

                entity.Property(tag => tag.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(tag => tag.Name).IsUnique();

                entity.HasData(
                    new Tag { Id = 1, Name = "Работа" },
                    new Tag { Id = 2, Name = "Личное" },
                    new Tag { Id = 3, Name = "Срочно" },
                    new Tag { Id = 4, Name = "Учёба" },
                    new Tag { Id = 5, Name = "Дом" });
            });

            modelBuilder.Entity<TodoItem>()
                .HasMany(item => item.Tags)
                .WithMany(tag => tag.TodoItems)
                .UsingEntity<TodoItemTag>(
                    right => right
                        .HasOne(join => join.Tag)
                        .WithMany()
                        .HasForeignKey(join => join.TagId)
                        .OnDelete(DeleteBehavior.Cascade),
                    left => left
                        .HasOne(join => join.TodoItem)
                        .WithMany()
                        .HasForeignKey(join => join.TodoItemId)
                        .OnDelete(DeleteBehavior.Cascade),
                    join =>
                    {
                        join.ToTable("TodoItemTags");
                        join.HasKey(link => new { link.TodoItemId, link.TagId });
                        join.HasData(
                            new TodoItemTag { TodoItemId = 1, TagId = 1 },
                            new TodoItemTag { TodoItemId = 1, TagId = 3 },
                            new TodoItemTag { TodoItemId = 2, TagId = 1 },
                            new TodoItemTag { TodoItemId = 3, TagId = 2 },
                            new TodoItemTag { TodoItemId = 4, TagId = 4 },
                            new TodoItemTag { TodoItemId = 4, TagId = 3 },
                            new TodoItemTag { TodoItemId = 5, TagId = 5 },
                            new TodoItemTag { TodoItemId = 5, TagId = 2 });
                    });
        }
    }
}
