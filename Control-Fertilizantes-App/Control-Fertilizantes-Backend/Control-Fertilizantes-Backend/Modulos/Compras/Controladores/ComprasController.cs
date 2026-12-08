using System.ComponentModel.DataAnnotations;
using Control_Fertilizantes_Backend.Comun.Respuestas;
using Control_Fertilizantes_Backend.Modulos.Compras.Contratos;
using Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Salidas;
using Microsoft.AspNetCore.Mvc;

namespace Control_Fertilizantes_Backend.Modulos.Compras.Controladores
{
    // Consultas de un renglón de compra. Registrar y editar compras: ComprasDocumentoController.
    [Route("api/Compra")]
    [ApiController]
    public class ComprasController : ControllerBase
    {
        private readonly ICompraServicio _compraServicio;

        public ComprasController(ICompraServicio compraServicio)
        {
            _compraServicio = compraServicio;
        }

        [HttpGet("ObtenerCompra/{idCompra:long}")]
        public async Task<IActionResult> ObtenerPorId(long idCompra)
        {
            var compra = await _compraServicio.ObtenerPorIdAsync(idCompra);

            if (compra == null)
            {
                return NotFound(ApiRespuesta<object>.CrearError("Compra no encontrada."));
            }

            return Ok(ApiRespuesta<CompraDetalleDTO>.CrearExito(
                "Compra obtenida correctamente.",
                compra
            ));
        }

        [HttpGet("ObtenerUltimoPrecio")]
        public async Task<IActionResult> ObtenerUltimoPrecio([FromQuery] int idProducto, [FromQuery] int idPresentacionProducto,
            [FromQuery, Required] string? moneda, [FromQuery] DateOnly? fechaLimite,
            [FromQuery] long? idCompraLimite, CancellationToken cancelacion)
        {
            var ultimoPrecio = await _compraServicio.ObtenerUltimoPrecioAsync(idProducto, idPresentacionProducto,
                moneda, fechaLimite, idCompraLimite, cancelacion);

            if (ultimoPrecio == null)
            {
                return NotFound(ApiRespuesta<object>.CrearError(
                    "No se encontraron compras anteriores para la presentación, moneda y fecha indicadas."
                ));
            }

            return Ok(ApiRespuesta<UltimoPrecioCompraDTO>.CrearExito(
                "Último precio obtenido correctamente.",
                ultimoPrecio
            ));
        }
    }
}
