using TaskFlow.Models;

namespace TaskFlow.Data
{
    // Early-stage in-memory store. Planned next step: EF Core + SQL Server.
    public static class InMemoryDB
    {
        public static List<TodoItem> Tasks { get; } = new()
        {
            new TodoItem { Id = 1, Title = "Learn ASP.NET Core basics", Priority = 1 },
            new TodoItem { Id = 2, Title = "Build TaskFlow API", Priority = 2 }
        };
    }
}
