namespace Todo.Api
{
    // Static - são coisa que estão amarradas ao tipo e não a instancia
    // tendem a durar na memoria tanto quanto a aplicação rodando
    public static class SimulatedDataBase
    {
        public static List<TodoItem> Todos { get; set; } = new();
    }
}
