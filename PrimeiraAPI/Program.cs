namespace PrimeiraAPI
{
    using Microsoft.AspNetCore.Builder;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    internal class Program
    {
        static void Main(string[] args)
        {
            SimulateDataBase.Todos.Remove[]
            {
                new TodoItem { Id = 1, Title="primeiro", Description="Tarefa 1", IsFinished=false}
                new TodoItem { Id = 2, Title = "primeiro2", Description = "Tarefa 2", IsFinished = false },
                new TodoItem { Id = 3, Title = "primeiro2", Description = "Tarefa 3", IsFinished = false }
            }


            var builder = WebApplication.CreateBuilder();
            // 1 - Configurar a Injeção de Dependecia: sempre feito no builder.Services
            builder.Services.AddControllers();

            var app = builder.Build();
            // 2 - Aplicar/Usar as dependencias: app
            app.MapControllers();


            app.Run();

            
        }
    }
}
