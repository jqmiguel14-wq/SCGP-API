
namespace SCGP.Application.Response
{
    public class RespuestaPaginada<T>
    {
        // La lista de datos (Usuarios, Gastos, etc.)
        public IEnumerable<T> Elementos { get; set; } = Enumerable.Empty<T>();

        // Metadatos de navegación
        public int TotalPaginas { get; set; }
        public int NumeroPagina { get; set; }
        public int TotalElementos { get; set; }
        public int TamanoPagina { get; set; }

        public RespuestaPaginada(IEnumerable<T> elementos, int totalElementos, int numeroPagina, int tamanoPagina)
        {
            Elementos = elementos;
            TotalElementos = totalElementos;

            // Validaciones básicas para evitar valores negativos o cero
            TamanoPagina = tamanoPagina <= 0 ? 10 : tamanoPagina;
            NumeroPagina = numeroPagina <= 0 ? 1 : numeroPagina;

            // Cálculo matemático de páginas totales
            TotalPaginas = (int)Math.Ceiling(totalElementos / (double)TamanoPagina);
        }
    }
}
