using Control_Fertilizantes_Backend.Comun.Errores;
using Control_Fertilizantes_Backend.Modulos.Catalogos.Productos.Modelos;
using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace GestorFertilizantes.Backend.Tests;

[Trait("Categoria", "Sql")]
public class SqlPermisosPruebas
{
    private static async Task<SqlConnection> AbrirAsync()
    {
        var cadena = Environment.GetEnvironmentVariable("GF_API_TEST_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(cadena))
            throw new InvalidOperationException("La integracion SQL requiere GF_API_TEST_CONNECTION_STRING.");
        if (!Regex.IsMatch(new SqlConnectionStringBuilder(cadena).InitialCatalog, "^GF_DB_COMPOSE_[a-f0-9]{32}$"))
            throw new InvalidOperationException("La integracion SQL solo admite la base temporal propia de Compose.");
        var conexion = new SqlConnection(cadena);
        await conexion.OpenAsync();
        return conexion;
    }

    [Fact]
    public async Task Usuario_ejecuta_procedimientos_sin_ser_administrador()
    {
        await using var conexion = await AbrirAsync();
        await using var consulta = new SqlCommand(
            "SELECT IS_SRVROLEMEMBER('sysadmin'), IS_MEMBER('db_owner'), IS_MEMBER('rol_gestor_api'), HAS_PERMS_BY_NAME(DB_NAME(),'DATABASE','CONTROL');", conexion);
        await using var lector = await consulta.ExecuteReaderAsync();
        Assert.True(await lector.ReadAsync());
        Assert.Equal(0, lector.GetInt32(0));
        Assert.Equal(0, lector.GetInt32(1));
        Assert.Equal(1, lector.GetInt32(2));
        Assert.Equal(0, lector.GetInt32(3));
        await lector.DisposeAsync();
        await using var procedimiento = new SqlCommand("dbo.usp_UnidadMedida_Listar", conexion)
            { CommandType = CommandType.StoredProcedure };
        await using var unidades = await procedimiento.ExecuteReaderAsync();
        Assert.True(await unidades.ReadAsync());
    }

    [Theory]
    [InlineData("EXEC dbo.usp_Proforma_ComprobarJson N'{}',N'[]';")]
    [InlineData("SELECT TOP(0) * FROM dbo.Productos;")]
    [InlineData("UPDATE dbo.Productos SET Nombre=Nombre WHERE 1=0;")]
    [InlineData("DELETE FROM dbo.Productos WHERE 1=0;")]
    [InlineData("CREATE TABLE dbo.NoDebeCrearse(Id int);")]
    public async Task Acceso_directo_y_ddl_estan_denegados(string sql)
    {
        await using var conexion = await AbrirAsync();
        // Incluso una configuracion incorrecta no debe dejar un objeto de prueba.
        await using var transaccion = (SqlTransaction)await conexion.BeginTransactionAsync();
        try
        {
            await using var comando = new SqlCommand(sql, conexion, transaccion);
            var error = await Assert.ThrowsAsync<SqlException>(() => comando.ExecuteNonQueryAsync());
            Assert.Contains(error.Number, new[] { 229, 262 });
        }
        finally
        {
            await transaccion.RollbackAsync();
        }
    }

    [Fact]
    public async Task Usuario_puede_guardar_catalogos_por_procedimientos_y_revertir_la_prueba()
    {
        await using var conexion = await AbrirAsync();
        await using var transaccion = (SqlTransaction)await conexion.BeginTransactionAsync();
        try
        {
            var sufijo = Guid.NewGuid().ToString("N");
            await using var marca = new SqlCommand("dbo.usp_Marca_Insertar", conexion, transaccion)
                { CommandType = CommandType.StoredProcedure };
            marca.Parameters.Add("@Nombre", SqlDbType.NVarChar, 150).Value = "Marca prueba " + sufijo;
            var idMarca = Convert.ToInt32(await marca.ExecuteScalarAsync());
            await using var baseProducto = new SqlCommand("dbo.usp_ProductoBase_Insertar", conexion, transaccion)
                { CommandType = CommandType.StoredProcedure };
            baseProducto.Parameters.Add("@Codigo", SqlDbType.NVarChar, 40).Value = "T-" + sufijo;
            baseProducto.Parameters.Add("@Nombre", SqlDbType.NVarChar, 150).Value = "Base prueba " + sufijo;
            var idBase = Convert.ToInt32(await baseProducto.ExecuteScalarAsync());
            await using var producto = new SqlCommand("dbo.usp_Producto_Insertar", conexion, transaccion)
                { CommandType = CommandType.StoredProcedure };
            producto.Parameters.Add("@Nombre", SqlDbType.NVarChar, 150).Value = "Producto prueba " + sufijo;
            producto.Parameters.Add("@IdProductoBase", SqlDbType.Int).Value = idBase;
            producto.Parameters.Add("@IdMarca", SqlDbType.Int).Value = idMarca;
            Assert.True(Convert.ToInt32(await producto.ExecuteScalarAsync()) > 0);
        }
        finally { await transaccion.RollbackAsync(); }
    }

    [Theory]
    [InlineData("usp_Compra_Insertar")]
    [InlineData("usp_Compra_Actualizar")]
    [InlineData("usp_Presupuesto_AjustarPartida")]
    [InlineData("usp_ProformaDetalle_ListarPorProforma")]
    [InlineData("usp_Proforma_HistorialCambios")]
    [InlineData("usp_Proforma_ObtenerPorId")]
    public async Task Procedimientos_internos_no_se_ejecutan_desde_la_api(string procedimiento)
    {
        // Solo los llama otro procedimiento; el encadenamiento de propiedad no necesita el GRANT.
        await using var conexion = await AbrirAsync();
        await using var consulta = new SqlCommand("SELECT HAS_PERMS_BY_NAME(@objeto,'OBJECT','EXECUTE');", conexion);
        consulta.Parameters.Add("@objeto", SqlDbType.NVarChar, 256).Value = "dbo." + procedimiento;
        Assert.Equal(0, Convert.ToInt32(await consulta.ExecuteScalarAsync()));
    }

    [Theory]
    [InlineData(52000, 400)]
    [InlineData(52004, 404)]
    [InlineData(52009, 409)]
    [InlineData(52010, 409)]
    [InlineData(51107, 409)]
    [InlineData(51201, 400)]
    [InlineData(51204, 404)]
    [InlineData(51205, 409)]
    public async Task Middleware_muestra_el_mensaje_de_negocio_de_sql(int numero, int estado)
    {
        var (codigo, json) = await EjecutarConMiddlewareAsync($"THROW {numero}, N'Mensaje de negocio para el usuario.', 1;");
        Assert.Equal(estado, codigo);
        Assert.False(json.GetProperty("exito").GetBoolean());
        Assert.Equal("Mensaje de negocio para el usuario.", json.GetProperty("mensaje").GetString());
    }

    [Theory]
    [InlineData("THROW 59999, N'DATO_INTERNO_NO_PUBLICAR', 1;", 500)]
    [InlineData("CREATE TABLE #DATO_INTERNO_NO_PUBLICAR(Id int PRIMARY KEY); INSERT #DATO_INTERNO_NO_PUBLICAR VALUES(1),(1);", 409)]
    [InlineData("SELECT CONVERT(int, N'DATO_INTERNO_NO_PUBLICAR');", 500)]
    public async Task Middleware_oculta_los_errores_del_motor_y_los_numeros_desconocidos(string sql, int estado)
    {
        var (codigo, json) = await EjecutarConMiddlewareAsync(sql);
        Assert.Equal(estado, codigo);
        Assert.False(json.GetProperty("exito").GetBoolean());
        Assert.DoesNotContain("DATO_INTERNO_NO_PUBLICAR", json.ToString());
    }

    private static async Task<(int Codigo, JsonElement Json)> EjecutarConMiddlewareAsync(string sql)
    {
        await using var conexion = await AbrirAsync();
        using var servicios = new ServiceCollection().AddLogging().BuildServiceProvider();
        var contexto = new DefaultHttpContext { RequestServices = servicios };
        await using var cuerpo = new MemoryStream();
        contexto.Response.Body = cuerpo;
        var middleware = new ManejoGlobalExcepcionesMiddleware(async _ =>
        {
            await using var comando = new SqlCommand(sql, conexion);
            await comando.ExecuteNonQueryAsync();
        }, NullLogger<ManejoGlobalExcepcionesMiddleware>.Instance);
        await middleware.InvokeAsync(contexto);
        cuerpo.Position = 0;
        using var json = await JsonDocument.ParseAsync(cuerpo);
        return (contexto.Response.StatusCode, json.RootElement.Clone());
    }
}
