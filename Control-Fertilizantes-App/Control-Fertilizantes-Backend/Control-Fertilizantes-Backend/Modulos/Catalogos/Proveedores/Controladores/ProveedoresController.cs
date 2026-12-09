using Microsoft.AspNetCore.Mvc;
using Control_Fertilizantes_Backend.Comun.Respuestas;
using Control_Fertilizantes_Backend.Modulos.Catalogos.Proveedores.Contratos;
using Control_Fertilizantes_Backend.Modulos.Catalogos.Proveedores.DTOs.Entradas;
using Control_Fertilizantes_Backend.Modulos.Catalogos.Proveedores.DTOs.Salidas;
using Control_Fertilizantes_Backend.Modulos.Catalogos.DTOs.Entradas;


namespace Control_Fertilizantes_Backend.Modulos.Catalogos.Proveedores.Controladores;

[ApiController]
[Route("api/Proveedor")]
public class ProveedoresController(IProveedorServicio servicio) : ControllerBase
{
    [HttpGet("ListarProveedor")]
    public async Task<ActionResult<ApiRespuesta<IEnumerable<ProveedorListarDTO>>>> Listar([FromQuery] bool soloActivos = false, [FromQuery] string? buscar = null) =>
        Ok(ApiRespuesta<IEnumerable<ProveedorListarDTO>>.CrearExito("Registros obtenidos correctamente.", await servicio.ListarAsync(soloActivos, buscar)));

    [HttpGet("ObtenerProveedor/{idProveedor}")]
    public async Task<ActionResult<ApiRespuesta<ProveedorListarDTO>>> ObtenerPorId(int idProveedor)
    {
        var datos = await servicio.ObtenerPorIdAsync(idProveedor);
        if (datos is null) return NotFound(ApiRespuesta<object>.CrearError("El recurso solicitado no existe."));
        return Ok(ApiRespuesta<ProveedorListarDTO>.CrearExito("Registro obtenido correctamente.", datos));
    }

    [HttpPost("InsertarProveedor")]
    public async Task<ActionResult<ApiRespuesta<object>>> Insertar([FromBody] ProveedorCrearDTO dto)
    {
        var idProveedor = await servicio.InsertarAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { idProveedor },
            ApiRespuesta<object>.CrearExito("Registro creado correctamente.", new { idProveedor }));
    }

    [HttpPut("ActualizarProveedor")]
    public async Task<ActionResult<ApiRespuesta<object>>> Actualizar([FromBody] ProveedorActualizarDTO dto)
    {
        await servicio.ActualizarAsync(dto);
        return Ok(ApiRespuesta<object>.CrearExito("Registro actualizado correctamente."));
    }

    [HttpPut("CambiarActivo/{idProveedor}")]
    public async Task<ActionResult<ApiRespuesta<object>>> CambiarActivo(int idProveedor, [FromBody] CambiarEstadoCatalogoDTO dto)
    {
        await servicio.CambiarActivoAsync(idProveedor, dto);
        return Ok(ApiRespuesta<object>.CrearExito("Estado actualizado correctamente."));
    }

}
