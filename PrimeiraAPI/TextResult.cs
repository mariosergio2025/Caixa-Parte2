using Microsoft.AspNetCore.Mvc;

namespace PrimeiraAPI
{
    internal class TextResult : ActionResult
    {
        private string v;

        public TextResult(string v)
        {
            this.v = v;
        }
    }
}