namespace TaskMangament_TaskAPI.Models.DTO
{
    public class TaskResponse
    {
        public int Id { get; set; }
        public string Item { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }

    }
}
