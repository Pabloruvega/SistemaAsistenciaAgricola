using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Services;

namespace SAA.Domain.Tests.Services;

public class RecomendacionesCultivoTests
{
    private static TipoCultivo Tomate() =>
        TipoCultivo.Crear("Tomate para industria", 120, 7, 150, 25, 1, TipoRiego.Goteo, 30, 1, null, null, 89_800,
            null, [9, 10, 11]);

    [Fact]
    public void Con_goteo_recomienda_cinta_por_distancia_entre_goteros()
    {
        Assert.Equal("Cinta con goteros cada 30 cm", RecomendacionesCultivo.RecomendarCinta(Tomate(), TipoRiego.Goteo));
        Assert.Null(RecomendacionesCultivo.RecomendarCinta(Tomate(), TipoRiego.Surco));
    }

    [Fact]
    public void Sin_advertencias_cuando_todo_coincide_con_lo_recomendado()
    {
        Assert.Empty(RecomendacionesCultivo.Advertencias(Tomate(), TipoRiego.Goteo, ModalidadSiembra.Trasplante, 10));
    }

    [Fact]
    public void Advierte_riego_distinto_del_recomendado()
    {
        var advertencias = RecomendacionesCultivo.Advertencias(Tomate(), TipoRiego.Surco, ModalidadSiembra.Trasplante);
        Assert.Contains("El riego recomendado para Tomate para industria es por goteo.", advertencias);
    }

    [Fact]
    public void Advierte_mes_fuera_de_temporada_con_los_meses_recomendados()
    {
        var advertencias = RecomendacionesCultivo.Advertencias(Tomate(), TipoRiego.Goteo, ModalidadSiembra.Trasplante, 6);
        Assert.Contains(
            "Junio está fuera de los meses de inicio recomendados para Tomate para industria (septiembre, octubre y noviembre).",
            advertencias);
    }

    [Fact]
    public void Advierte_que_faltan_datos_para_kg_de_semilla_en_siembra_directa()
    {
        var advertencias = RecomendacionesCultivo.Advertencias(Tomate(), TipoRiego.Goteo, ModalidadSiembra.SiembraDirecta);
        Assert.Single(advertencias);
    }
}
