using Microsoft.AspNetCore.Mvc;
using API_Produtos_Desafio.Application.Services;

namespace API_Produtos_Desafio.API.Controllers
{
    /// <summary>
    /// Autenticação e geração de tokens.
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }
        /// <summary>
        /// Realiza login e gera Access Token.
        /// </summary>
        /// <response code="200">Login realizado com sucesso</response>
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult Login()
        {
            // Usuário mockado
            var userId = Guid.NewGuid();

            var token = _authService.GenerateToken(userId);

            return Ok(new
            {
                accessToken = token
            });
        }
    }
}
