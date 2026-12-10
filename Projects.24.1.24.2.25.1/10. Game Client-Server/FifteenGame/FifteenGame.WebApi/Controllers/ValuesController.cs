using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace FifteenGame.WebApi.Controllers
{
    public class ValuesController : ApiController
    {

        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

public string Get(int id)
        {
            return "value";
        }

public object Post([FromBody] string value)
        {
            return new { Text = value, Length = value.Length };
        }

        [HttpPost]
        [Route("api/values/greeting")]
        public string Greeting([FromBody] string name)
        {
            return string.IsNullOrEmpty(name) ? "Здравствуй, незнакомец!" : $"Приветствую вас, {name}!";
        }

public void Put(int id, [FromBody] string value)
        {
        }

public void Delete(int id)
        {
        }
    }
}
