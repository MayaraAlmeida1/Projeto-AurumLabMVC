using AurumLab.Data;
using AurumLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace AurumLab.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            //* Valida se exuste login realizado
            if(HttpContext.Session.GetInt32("UsuarioId") == null)
            {
                return RedirectToAction("Index", "Login"); // Se não exite login ele redireciona para fazer
            }

            var usuarioId = HttpContext.Session.GetInt32("UsuarioId"); 

            var usuario = _context.Usuarios.FirstOrDefault(usuario => usuario.IdUsuario == usuarioId);// Procura pelo IdUsuario o usuario

            //* TIPOS DISPOSITIVOS - JOIN + AGRUPAMENTO
            //* Consultar a tabela dispositivos através da ViewModel
            //* A variável dispositivosPorTipo recebe o join da tabela Dipsoitivos + TipoDispositivo
            var dispositivosPorTipo = _context.Dispositivos 
            .Join( 
                    _context.TipoDispositivos, 
                    dispositivo => dispositivo.IdTipoDispositivo,
                    TipoDispositivo => TipoDispositivo.IdTipoDispositivo, 
                    (dispositivo, tipoDispositivo) => new {dispositivo, tipoDispositivo.Nome} // Cria  o objeto com todos os atributos de "dispositivo" e apenas o atributo Nome de "TipoDispositivo"

                    //* Explicação desse Join de como seria feito no sql
                    // SELECT * FROM Dispositivos d
                    // JOIN TipoDispositivos td
                    // ON d.IdTipoDispositivo = TempDataAttribute.IdTipoDispositivo
                 )
                        
                 .GroupBy(item =>item.Nome) // item - auxiliar que percorre pelo banco de dados e agrupa pelo nome do item
                 .Select(grupo => new ItemAgrupado // cria uma lista de item agrupado para retornar somente nome e quantidade
                 {
                    Nome = grupo.Key, // grupo.Key retorna o nome do tipo (ex: Computador, teclado) 
                    Quantidade = grupo.Count() // Count() - retorna a quantidae de dippositivos daquele tipo
                 })
                 .ToList(); // executa a consulta no banco e transforma em lista 

                //* Lista de locais
                var locais = _context.LocalDispositivos
                    .OrderBy(local => local.Nome) // ordena locais por nome
                    .ToList(); // buscar os locais cadastrados, ordenar pelo nome e converter para lista

                //* VIEW MODEL
                //* Cria a ViewModel com todas as informações que a página precisa
                DashboardViewModel viewModel = new DashboardViewModel
                {
                    NomeUsuario = usuario?.NomeUsuario ?? "Usuário", // se o usuário não for null pega o NomeUsuario(nome que está no banco de dados), se for null ele apenas escreve "Usuário"
                    FotoUsuario = usuario?.Foto != null 
                        ? $"data:image/*;base64,{Convert.ToBase64String(usuario.Foto)}"
                        : "/assets/img/img-perfil.png",

                    TotalDispositivos = _context.Dispositivos.Count(),
                    TotalAtivos = _context.Dispositivos.Count(dispositivos => dispositivos.SituacaoOperacional == "Operando"), // Calcula total de dispositivos em situaçào operacional "Operando"
                    TotalEmManutencao = _context.Dispositivos.Count(dispositivos => dispositivos.SituacaoOperacional == "Em manutenção"),
                    TotalInoperantes = _context.Dispositivos.Count(dispositivos => dispositivos.SituacaoOperacional == "Inoperante"),

                    DispositivosPorTipo = dispositivosPorTipo,
                    Locais = locais
                };

                return View(viewModel);
        }
    }
}


