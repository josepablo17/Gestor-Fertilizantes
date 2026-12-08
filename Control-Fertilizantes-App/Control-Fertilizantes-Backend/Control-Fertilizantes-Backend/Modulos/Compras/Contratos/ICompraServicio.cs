using Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Salidas;
namespace Control_Fertilizantes_Backend.Modulos.Compras.Contratos
{
    // Consultas de un renglón de compra. Registrar y editar compras se hace con ComprasDocumentoController.
    public interface ICompraServicio
    {
        Task<CompraDetalleDTO?> ObtenerPorIdAsync(long idCompra);
        Task<UltimoPrecioCompraDTO?> ObtenerUltimoPrecioAsync(int idProducto, int idPresentacionProducto,
            string? moneda, DateOnly? fechaLimite, long? idCompraLimite, CancellationToken cancelacion);
    }
}
