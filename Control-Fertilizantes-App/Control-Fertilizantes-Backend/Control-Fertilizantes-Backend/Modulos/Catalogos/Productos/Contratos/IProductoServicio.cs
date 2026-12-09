using Control_Fertilizantes_Backend.Modulos.Catalogos.Productos.DTOs.Entradas;
using Control_Fertilizantes_Backend.Modulos.Catalogos.Productos.DTOs.Salidas;
using Control_Fertilizantes_Backend.Modulos.Catalogos.DTOs.Entradas;


namespace Control_Fertilizantes_Backend.Modulos.Catalogos.Productos.Contratos;

public interface IProductoServicio
{
    Task<IEnumerable<ProductoListarDTO>> ListarAsync(bool soloActivos = false, string? buscar = null, int? idProductoBase = null, int? idMarca = null);
    Task<ProductoListarDTO?> ObtenerPorIdAsync(int id);
    Task<int> InsertarAsync(ProductoCrearDTO dto);
    Task ActualizarAsync(ProductoActualizarDTO dto);
    Task CambiarActivoAsync(int id, CambiarEstadoCatalogoDTO dto);
}
