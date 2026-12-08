using Control_Fertilizantes_Backend.Comun.Errores;
using Control_Fertilizantes_Backend.Modulos.Compras.Contratos;
using Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Salidas;
using Control_Fertilizantes_Backend.Modulos.Compras.Modelos;
using System.Net;
namespace Control_Fertilizantes_Backend.Modulos.Compras.Servicios
{
    public class CompraServicio : ICompraServicio
    {
        private readonly ICompraRepositorio _compraRepositorio;

        public CompraServicio(ICompraRepositorio compraRepositorio)
        {
            _compraRepositorio = compraRepositorio;
        }

        public async Task<CompraDetalleDTO?> ObtenerPorIdAsync(long idCompra)
        {
            ValidarId(idCompra, "El id de la compra no es válido.");

            var compra = await _compraRepositorio.ObtenerPorIdAsync(idCompra);

            if (compra == null)
                return null;

            return MapearCompraDetalleDTO(compra);
        }

        public async Task<UltimoPrecioCompraDTO?> ObtenerUltimoPrecioAsync(int idProducto, int idPresentacionProducto,
            string? moneda, DateOnly? fechaLimite, long? idCompraLimite, CancellationToken cancelacion)
        {
            ValidarId(idProducto, "El id del producto no es válido.");
            ValidarId(idPresentacionProducto, "El id de la presentación no es válido.");

            var monedaConsulta = LimpiarMoneda(moneda);
            if (monedaConsulta is not ("CRC" or "USD"))
                throw new ReglaNegocio("Indique CRC o USD para consultar compras.");
            if (idCompraLimite is <= 0 || (idCompraLimite.HasValue && !fechaLimite.HasValue))
                throw new ReglaNegocio("Para consultar el antecedente de una compra, indique su identificador y fecha.");
            var compra = await _compraRepositorio.ObtenerUltimoPrecioAsync(idProducto, idPresentacionProducto,
                monedaConsulta, fechaLimite, idCompraLimite, cancelacion);

            if (compra == null)
                return null;

            return new UltimoPrecioCompraDTO
            {
                IdCompra = compra.IdCompra,
                FechaCompra = compra.FechaCompra,
                PrecioTotal = compra.PrecioTotal,
                PrecioUnitarioCalculado = compra.PrecioUnitarioCalculado,
                Moneda = compra.Moneda,
                NombreProveedor = compra.NombreProveedor
            };
        }

        private static CompraDetalleDTO MapearCompraDetalleDTO(Compra c)
        {
            return new CompraDetalleDTO
            {
                IdCompra = c.IdCompra,
                IdCompraCabecera = c.IdCompraCabecera,
                IdProducto = c.IdProducto,
                NombreProducto = c.NombreProducto,
                Categoria = c.Categoria,
                Marca = c.Marca,
                IdProveedor = c.IdProveedor,
                NombreProveedor = c.NombreProveedor,
                IdPresentacionProducto = c.IdPresentacionProducto,
                Presentacion = c.NombrePresentacion,
                CantidadPresentacion = c.ContenidoEmpaque,
                UnidadMedida = c.CodigoUnidad,
                FechaCompra = c.FechaCompra,
                CantidadComprada = c.CantidadComprada,
                PrecioTotal = c.PrecioTotal,
                Moneda = c.Moneda,
                PrecioUnitarioCalculado = c.PrecioUnitarioCalculado,
                IdCompraAnterior = c.IdCompraAnterior,
                PrecioUnitarioAnterior = c.PrecioUnitarioAnterior,
                DiferenciaPrecio = c.DiferenciaPrecio,
                PorcentajeCambioPrecio = c.PorcentajeCambioPrecio,
                TendenciaPrecio = c.TendenciaPrecio,
                Observaciones = c.Observaciones,
                FechaCreacion = c.FechaCreacion,
                FechaModificacion = c.FechaModificacion
            };
        }

        private static void ValidarId(long id, string mensaje)
        {
            if (id <= 0)
                throw new ReglaNegocio(mensaje, HttpStatusCode.BadRequest);
        }

        private static string LimpiarMoneda(string? valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? string.Empty : valor.Trim().ToUpper();
        }
    }
}
