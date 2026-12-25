namespace ToDoListApp.ViewModels
{
   
    public class TodoFilterVM
    {
        public DateTime? SearchDeadline { get; set; }
        public int CurrentPage { get; set; } = 1;
    }
}
