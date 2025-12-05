namespace Todo.Api
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var todos = new TodoItem[]
            {
                new TodoItem {Id=1,Title="Primeiro",Description="Este é o 1",IsFinished=false },
                new TodoItem {Id=2,Title="Segundo",Description="Este é o 2",IsFinished=false },
                new TodoItem {Id=3,Title="Terceiro",Description="Este é o 3",IsFinished=false }

            }; 

            SimulatedDataBase.Todos.AddRange(todos);

            var builder = WebApplication.CreateBuilder();
            //1
            builder.Services.AddControllers();

            var app = builder.Build();
            //2
            app.MapControllers();

            app.Run();

           
        }
    }
}
