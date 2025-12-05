using Microsoft.AspNetCore.Mvc;

namespace Todo.Api
{
    [Route("/api/todo")]
    public class Controller1 : ControllerBase
    {
        // GET /api/todo - listar todas as tarefas

        [HttpGet]
        public ActionResult GetAll()

        {
            return Ok(SimulatedDataBase.Todos);
            //return NotFound("Não deu certo");
        }

        // Get /api/todo/{id} - retorna tarefa especifica
        [HttpGet("{id}")] // colocar a variavel de segmento

        public ActionResult GetById(int id) 
        {
            return Ok($"Lista as tarefas {id} da coleção");
        }

        // Post /api/todo - Cria / insere uma nova tarefa na coleção de tarefas
        [HttpPost]
        public ActionResult Create(TodoItem item)
        {
            return Ok(item);
        }

        // Delete /api/todo/{id} - apaga tarefa especificada
        [HttpDelete("{id}")]
        public ActionResult DeleteById(int id)
        {
            return Ok($"Lista as tarefas {id} deletado da coleção");
        }

        // Put ou Path /api/todo/{id} - atualizar dados da tarefa

        [HttpPut("{id}")]
        public ActionResult Upgrade(int id, TodoItem item)
        {
            return Ok($"Lista as tarefas {id} atualizada da coleção");
        }





    }

}
