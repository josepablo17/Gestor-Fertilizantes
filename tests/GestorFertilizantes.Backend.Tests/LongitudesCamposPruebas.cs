using System.ComponentModel.DataAnnotations;
using Control_Fertilizantes_Backend.Modulos.ComparacionCotizaciones.DTOs.Entradas;
using Control_Fertilizantes_Backend.Modulos.Compras.DTOs.Entradas;
using Control_Fertilizantes_Backend.Modulos.Presupuestos.DTOs.Entradas;
using Control_Fertilizantes_Backend.Modulos.RespuestasCotizacion.DTOs.Entradas;
using Control_Fertilizantes_Backend.Modulos.SolicitudesCotizacion.DTOs.Entradas;

namespace GestorFertilizantes.Backend.Tests;

// Cada concepto (moneda, identificación, dirección, motivo) debe aceptar lo mismo en toda la API.
// La tabla de referencia está en docs/longitudes-campos.md.
public class LongitudesCamposPruebas
{
    public static TheoryData<object> EntradasConMoneda => new()
    {
        new CompraCrearDTO(),
        new CompraActualizarDTO(),
        new CompraDocumentoCrearDTO(),
        new CrearPresupuestoDTO(),
        new RegistrarCompromisoDTO(),
        new CabeceraRespuestaEntradaDTO(),
        new ComparacionSolicitudConsultaDTO(),
    };

    [Theory]
    [MemberData(nameof(EntradasConMoneda))]
    public void Moneda_solo_acepta_CRC_o_USD_en_todas_las_entradas(object entrada)
    {
        Assert.True(Valida(entrada, "Moneda", "CRC"));
        Assert.True(Valida(entrada, "Moneda", "USD"));
        Assert.False(Valida(entrada, "Moneda", "EUR"));
        Assert.False(Valida(entrada, "Moneda", "crc"));
        Assert.False(Valida(entrada, "Moneda", "CRCX"));
    }

    [Fact]
    public void Datos_del_cliente_usan_las_mismas_longitudes_que_el_proveedor()
    {
        var cliente = new ClienteSolicitudDTO();
        Assert.True(Valida(cliente, "Identificacion", new string('1', 50)));
        Assert.False(Valida(cliente, "Identificacion", new string('1', 51)));
        Assert.True(Valida(cliente, "Direccion", new string('x', 250)));
        Assert.False(Valida(cliente, "Direccion", new string('x', 251)));
    }

    [Fact]
    public void Motivos_de_presupuesto_admiten_lo_mismo_que_los_de_respuestas()
    {
        var motivo = new string('m', 1000);
        Assert.True(Valida(new CrearPresupuestoDTO(), "Motivo", motivo));
        Assert.True(Valida(new ImputacionCompraDTO(), "MotivoExceso", motivo));
        Assert.True(Valida(new MotivoRespuestaDTO(), "Motivo", motivo));
        Assert.False(Valida(new CrearPresupuestoDTO(), "Motivo", motivo + "m"));
    }

    private static bool Valida(object entrada, string propiedad, object? valor) =>
        Validator.TryValidateProperty(valor, new ValidationContext(entrada) { MemberName = propiedad }, []);
}
