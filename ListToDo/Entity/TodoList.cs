namespace ListToDo.Entity
{
    public class TodoList
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public ICollection<TodoItem> TodoItems { get; set; } = new List<TodoItem>();
    }
}
