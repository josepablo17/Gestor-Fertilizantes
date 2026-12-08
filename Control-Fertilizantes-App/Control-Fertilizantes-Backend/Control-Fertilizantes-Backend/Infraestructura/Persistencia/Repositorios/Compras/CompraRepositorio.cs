using Control_Fertilizantes_Backend.Modulos.Compras.Contratos;
using Control_Fertilizantes_Backend.Modulos.Compras.Modelos;
using Dapper;
using System.Data;

namespace Control_Fertilizantes_Backend.Infraestructura.Persistencia.Repositorios.Compras
{
    public class CompraRepositorio : ICompraRepositorio
    {
        private readonly IConexionBD _conexionBD;

        public CompraRepositorio(IConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        public async Task<Compra?> ObtenerPorIdAsync(long idCompra)
        {
            using var conexion = _conexionBD.ObtenerConexion();

            var parametros = new DynamicParameters();
            parametros.Add("@IdCompra", idCompra);

            var resultado = await conexion.QueryFirstOrDefaultAsync<Compra>(
                "usp_Compra_ObtenerPorId",
                parametros,
                commandType: CommandType.StoredProcedure
            );

            return resultado;
        }

        public async Task<Compra?> ObtenerUltimoPrecioAsync(int idProducto, int idPresentacionProducto,
            string moneda, DateOnly? fechaLimite, long? idCompraLimite, CancellationToken cancelacion)
        {
            using var conexion = _conexionBD.ObtenerConexion();

            var parametros = new DynamicParameters();
            parametros.Add("@IdProducto", idProducto);
            parametros.Add("@IdPresentacionProducto", idPresentacionProducto);
            parametros.Add("@Moneda", moneda);
            parametros.Add("@FechaLimite", fechaLimite?.ToDateTime(TimeOnly.MinValue), DbType.Date);
            parametros.Add("@IdCompraLimite", idCompraLimite);

            return await conexion.QueryFirstOrDefaultAsync<Compra>(new CommandDefinition(
                "usp_Compra_UltimoPrecio", parametros, commandType: CommandType.StoredProcedure, cancellationToken: cancelacion));
        }
    }
}
