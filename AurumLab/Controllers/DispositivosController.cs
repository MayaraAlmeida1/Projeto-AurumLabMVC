using AurumLab.Data;
using AurumLab.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AurumLab.Controllers
{
    public class DispositivosController : Controller
    {
        private readonly AppDbContext _context;

        public DispositivosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? busca = null, int? tipoId = null, int? localId = null)// sinal de interrogação permite parâmeTros nulos
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if(usuarioId == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var usuario = _context.Usuarios.FirstOrDefault(u => u.IdUsuario == usuarioId); // u -> auxiliar que representa usuário no banco

            //* Bloqueia o acesso se não for professor (regra 2)
            if(usuario.RegraId != 2) // Se não for regra 2 -> não deixa o usuário acessar e retorna para a tela de dashboard
            {
                TempData["Erro"] = "Acesso permitido somente para professores.";
                return RedirectToAction("Dashboard", "Dashboard");
            }

            //* Select dentro de dispositivos
            var selectBusca = _context.Dispositivos
            .Include(dispositivo => dispositivo.IdTipoDispositivoNavigation) // .Include -> funciona como join, mas de forma mais simples, uso o join quando quer criar agrupamentod de itens(GroupBy)
            .Include(dispositivo => dispositivo.IdLocalNavigation)
            .AsQueryable(); // .AsQueryable -> deixa a consulta aberta para continuar sendo montado, podendo colocar where(ex)

            //* Filtros
            if(!String.IsNullOrWhiteSpace(busca))
            {
                // select de busca vai armazer o valor agora buscado no banco
                // where verifica se existe dispositivos com o nome digitado na busca
                // Contais - verifica se contém esse valor no banco
                selectBusca = selectBusca.Where(dispositivo => dispositivo.Nome.Contains(busca));
            }

            //* Verifica se existe algum valor dentro do tipoId
            if(tipoId.HasValue)
            {
                // verifica se o Id do tipo do select seleceionado é igual ao tipo cadastrado no banco para o dispositivo
                selectBusca = selectBusca.Where(dispositivo => dispositivo.IdTipoDispositivo == tipoId.Value);
            }

            if(localId.HasValue)
            {
                selectBusca = selectBusca.Where(dispositivo => dispositivo.IdLocal == localId.Value);
            }

            DispositivosViewModel viewModel = new DispositivosViewModel
            {
                NomeUsuario = usuario.NomeUsuario ?? "Usuário", // Se não exister o nome do usuário no banco ele apenas coloca "Usuário"
                FotoUsuario = usuario.Foto != null
                    ? $"data:image/*;base64,{Convert.ToBase64String(usuario.Foto)}"
                    : "/assets/img/img-perfil.png",

                // puxa os dispositivos da model dispositivos (todos os dispositivos do banco) e mostra na tela de axordo com o selectBusca
                Dispositivos = selectBusca.ToList(),

                // lista todos os tipos e locais que existem na tabela de tipos e locais do banco para mostrar dentro dos selects
                Tipos = _context.TipoDispositivos.ToList(),
                Locais = _context.LocalDispositivos.ToList(),

                Busca = busca,
                TipoIdSelecionado = tipoId,
                LocalIdSelecionado = localId
            };

            return View(viewModel);
        }
        [HttpGet] // Mostra somente a visualização do dispositivo pelo id 
        public IActionResult Editar (int id)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if(usuarioId == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var dispositivo = _context.Dispositivos.FirstOrDefault(d => d.IdDispositivo == id);

            if(dispositivo == null)
            {
                return NotFound(); // retorna não encontrado
            }

            EditarDispositivoViewModel vm = new EditarDispositivoViewModel
            {
                IdDispositivo = dispositivo.IdDispositivo,
                Nome = dispositivo.Nome,
                IdTipoDispositivo = dispositivo.IdTipoDispositivo,
                IdLocal = dispositivo.IdLocal,
                DataUltimaManutencao = dispositivo.DataUltimaManutencao,

                Tipos = _context.TipoDispositivos.ToList(),
                Locais = _context.LocalDispositivos.ToList()
            };

            return View("Editar", vm);
        }

        //* Editar dispositivo de acordo com o dispositivo puxado da view Model
        [HttpPost]
        public IActionResult Editar(EditarDispositivoViewModel vm)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if(usuarioId == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var dispositivo = _context.Dispositivos.FirstOrDefault(d => d.IdDispositivo == vm.IdDispositivo);

            if(dispositivo == null)
            {
                return NotFound();
            }

            dispositivo.Nome = vm.Nome;
            dispositivo.IdTipoDispositivo = vm.IdTipoDispositivo;
            dispositivo.IdLocal = vm.IdLocal;
            dispositivo.DataUltimaManutencao = vm.DataUltimaManutencao;

            _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Excluir(int id)
        {
            var dispositivo = _context.Dispositivos.FirstOrDefault(d => d.IdDispositivo == id);

            if(dispositivo == null)
            {
                return NotFound();
            }

            _context.Dispositivos.Remove(dispositivo); // se existir o dispositivo ele remove do banco
            _context.SaveChangesAsync();

            TempData["Sucesso"] = "Dispositivo excluído com sucesso!";
            return RedirectToAction("Index");
        }
    }
}