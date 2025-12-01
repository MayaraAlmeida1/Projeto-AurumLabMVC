
using AurumLab.Data;
using AurumLab.Models;
using AurumLab.Services;
using Microsoft.AspNetCore.Mvc;

namespace AurumLab.Controllers
{
    public class CadastroController : Controller
    {
        private readonly AppDbContext _context;

        public CadastroController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(string nome, string email, string senha, string confirmar)
        {
            if(string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha) || string.IsNullOrWhiteSpace(confirmar))
            {
                ViewBag.Erro = "Preencha todos os campos!";
                return View("Index");
            }

            if(senha != confirmar)
            {
                ViewBag.Erro = "As senhas não conferem";
                return View("Index");
            }

            //* Verificar se o email já está cadastrado, utilizando o auxiliar que percorre o banco de dados procurando pelo email igual digitado no input
            if(_context.Usuarios.Any(usuario => usuario.Email == email)) //Any() - puxa apenas alguma coisa específica do objeto e não ele inteiro igual o FirstOrDefault faz
            {
                ViewBag.Erro = "E-mail já cadastrado";
                return View("Index");
            }

            byte[] hash = HashService.GerarHashBytes(senha);

            Usuario usuario = new Usuario
            {
                NomeCompleto = nome,
                Email = email, 
                Senha = hash,
                Foto = null,
                RegraId = 1 //entra como aluno por padrão
            };

            //* Salvar no banco
            _context.Usuarios.Add(usuario); //Add é igual ao INSERT no banco
            _context.SaveChanges();

            return RedirectToAction("Index", "Login");
        }
    }
}