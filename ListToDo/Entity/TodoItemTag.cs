namespace ListToDo.Entity
{
    /// <summary>
    /// Промежуточная сущность для связи «многие ко многим» между задачами и тегами.
    /// </summary>
    public class TodoItemTag
    {
        public int TodoItemId { get; set; }

        public TodoItem TodoItem { get; set; } = null!;

        public int TagId { get; set; }

        public Tag Tag { get; set; } = null!;
    }
}
