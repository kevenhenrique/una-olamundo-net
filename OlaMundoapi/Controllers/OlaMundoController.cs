using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;


namespace OlaMundoapi.Controllers
{  
    [ApiController]    
    [Route("[Controller]")]
    public class OlaMundoController : ControllerBase
    {
        public string Get()
        {
            return "Olá Mundo!";
        }
    }
}