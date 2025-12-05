using Microsoft.AspNetCore.Mvc;

namespace PrimeiraAPI
{
    // o que faz a classe ser um controller?
    // Ela herda da classe ControllerBase
    [Route("/api/todo")]
    public class TodoController: ControllerBase
    {
        //Action - para fazer uma action
        // Anota da Rota / Metodo (Verbo): []
        [HttpGet]
        public ActionResult GetAll() 
        {
            return Ok(SimulateDataBase.Todos);
        }
        //variavel de segmentos
        [HttpGet("{id}")]
        public ActionResult GetById(int id)
        {
            return Ok($"Retorna os detalhes da tarefa com ID = {id}");
        }
        [HttpPost]
        public ActionResult Create(TodoItem item) 
        {
            // item 
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteById(int id)
        {
            return Ok($"Deletando a tarefa com ID = {id}");
        }

        [HttpPut("{id}")]
        public ActionResult PostById(int id)
        {
            return Ok($"Deletando a tarefa com ID = {id}");
        }

    }
}
