
namespace AurumLab.Models
{
    public class DashboardViewModel
    { //* Atributos que não vão ficar no banco, porém vai fazer o cálculo e mostrar na tela
        public int TotalDispositivos {get; set; }

        public int TotalAtivos { get; set; }

        public int TotalEmManutencao { get; set; }

        public int TotalInoperantes { get; set; }

        //* Usuário
        public string NomeUsuario { get; set; }

        public string FotoUsuario { get; set; }

        //* Lista de agrupamento
        public List<ItemAgrupado> DispositivosPorTipo {get; set;}

        public List<LocalDispositivo> Locais {get; set;}


    }
}