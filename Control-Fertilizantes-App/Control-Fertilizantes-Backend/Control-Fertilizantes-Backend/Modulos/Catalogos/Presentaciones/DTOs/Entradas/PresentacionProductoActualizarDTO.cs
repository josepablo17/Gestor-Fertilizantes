using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Control_Fertilizantes_Backend.Modulos.Catalogos.Presentaciones.DTOs.Entradas;

// Mismos campos y reglas que el alta, más el identificador del registro.
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class PresentacionProductoActualizarDTO : PresentacionProductoCrearDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "El campo {0} debe ser mayor que cero.")]
    public int IdPresentacionProducto { get; set; }
}
