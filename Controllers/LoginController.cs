

using Microsoft.AspNetCore.Mvc;
using Sistema_Login.Data;
using Sistema_Login.Services;

namespace Sistema_Login.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Entrar(string email, string senha)
        {
            // IsNullOrWhiteSpace - verifica se existe espacos em branco ou se esta vazio
            if(string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                ViewBag.Erro = "Email ou senha incorretos";
                return View("Index");
            }

            // hash da senha digitada
            byte[] senhaDigitadaHash = HashService.GerarHashBytes(senha);

            // Buscar Usuario pelo email
            // FirstOrDefault -> procura o usuario pelo email, se nao encontrar retorna null
            var usuario = _context.Usuarios.FirstOrDefault(usuario => 
            usuario.Email == email);

            if(usuario == null)
            {
                ViewBag.Erro = "E-mail ou senha incorretos";
                return View("Index");
            }

            //comparar byte a byte da senha
            //SequenceEqual -> retorna false se qualquer byte estiver diferente
            if(!usuario.SenhaHash.SequenceEqual(senhaDigitadaHash))
            {
                ViewBag.Erro = "E-mail ou senha incorretos.";
                return View("Index");
            }

            //Login estiver OK -> salva na sessao
            HttpContext.Session.SetString("UsuarioNome", usuario.NomeCompleto);
            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);

            // retorna para a index da home, nao da login
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Sair()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");            
        }
    }
}