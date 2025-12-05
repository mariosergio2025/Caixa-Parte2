using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;

namespace PrimeiraAPI
{
    public class Batatinha : ControllerBase 
    { 
        [HttpGet("/score/12345678921")]

        public ActionResult Principal()
        {
            return new TextResult("<h1>Hello Mundo");
        }



    }
}
