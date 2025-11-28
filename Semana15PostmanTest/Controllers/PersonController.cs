using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Semana15PostmanTest.Models.Response;

// NOTA: Esta clase PersonResponse debería estar en tu carpeta Models/Response o similar


namespace Semana15PostmanTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        public PersonController()
        {
        }

        private List<PersonaResponse> CreatePersonList()
        {
            List<PersonaResponse> personas = new List<PersonaResponse>();
            for (int i = 1; i <= 100; i++)
            {
                PersonaResponse persona = new PersonaResponse();
                persona.FirstName = "Persona" + i;
                persona.LastName = "Apellido" + i;
                personas.Add(persona);
            }
            return personas;
        }

        // Endpoint 1: Requiere Rol "Administrador"
        [Authorize(Roles = "Administrador")]
        [HttpGet("GetAdmin", Name = "GetAdmin")]
        public IEnumerable<PersonaResponse> GetAdmin()
        {
            return CreatePersonList();
        }

        // Endpoint 2: Requiere solo Autenticación (cualquier token válido)
        [Authorize]
        [HttpGet("GetAuth", Name = "GetAuth")]
        public IEnumerable<PersonaResponse> GetAuth()
        {
            return CreatePersonList();
        }

        // Endpoint 3: Requiere Rol "Vendedor" (fallará si se usa token de Admin)
        [Authorize(Roles = "Vendedor")]
        [HttpGet("GetVendedor", Name = "GetVendedor")]
        public IEnumerable<PersonaResponse> GetVendedor()
        {
            return CreatePersonList();
        }
    }
}