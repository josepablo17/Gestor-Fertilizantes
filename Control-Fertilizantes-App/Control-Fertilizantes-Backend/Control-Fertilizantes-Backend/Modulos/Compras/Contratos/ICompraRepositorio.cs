using Control_Fertilizantes_Backend.Modulos.Compras.Modelos;
namespace Control_Fertilizantes_Backend.Modulos.Compras.Contratos
{
    public interface ICompraRepositorio
    {
        Task<Compra?> ObtenerPorIdAsync(long idCompra);
        Task<Compra?> ObtenerUltimoPrecioAsync(int idProducto, int idPresentacionProducto,
            string moneda, DateOnly? fechaLimite, long? idCompraLimite, CancellationToken cancelacion);
    }
}
