using AdopPlant.Analytics.Data;
using AdopPlant.Analytics.Security;

namespace AdopPlant.Analytics.Endpoints;

public static class MetricasEndpoints
{
    public static IEndpointRouteBuilder MapMetricasEndpoints(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/metricas")
            .RequireAuthorization(Politicas.VerMetricas)
            .WithTags("Métricas");

        grupo.MapGet("/resumen", async (IMetricasRepository repo, CancellationToken ct) =>
                Results.Ok(await repo.ObtenerResumenAsync(ct)))
            .WithName("ResumenGeneral")
            .WithSummary("Indicadores principales: usuarios, plantas, solicitudes, adopciones y reportes.");

        grupo.MapGet("/evolucion", async (
                IMetricasRepository repo, CancellationToken ct, int meses = 12) =>
            {
                meses = Math.Clamp(meses, 1, 24);
                return Results.Ok(await repo.ObtenerEvolucionMensualAsync(meses, ct));
            })
            .WithName("EvolucionMensual")
            .WithSummary("Publicaciones, solicitudes, adopciones completadas y usuarios nuevos por mes.");

        grupo.MapGet("/plantas-por-categoria", async (IMetricasRepository repo, CancellationToken ct) =>
                Results.Ok(await repo.ObtenerPlantasPorCategoriaAsync(ct)))
            .WithName("PlantasPorCategoria")
            .WithSummary("Publicaciones y adopciones por categoría, con porcentaje de adopción.");

        grupo.MapGet("/embudo", async (IMetricasRepository repo, CancellationToken ct) =>
                Results.Ok(await repo.ObtenerEmbudoAsync(ct)))
            .WithName("EmbudoConversion")
            .WithSummary("Embudo de conversión: publicadas → con solicitud → adoptadas.");

        grupo.MapGet("/usuarios", async (
                IMetricasRepository repo, CancellationToken ct, int limite = 5) =>
            {
                limite = Math.Clamp(limite, 1, 20);
                return Results.Ok(await repo.ObtenerUsuariosDestacadosAsync(limite, ct));
            })
            .WithName("UsuariosDestacados")
            .RequireAuthorization(Politicas.EsAdministrador)
            .WithSummary("Usuarios con más donaciones y más adopciones completadas.");

        grupo.MapGet("/reportes", async (
                IMetricasRepository repo, CancellationToken ct, int limite = 5) =>
            {
                limite = Math.Clamp(limite, 1, 20);
                return Results.Ok(await repo.ObtenerReportesAsync(limite, ct));
            })
            .WithName("ReportesMetricas")
            .RequireAuthorization(Politicas.EsAdministrador)
            .WithSummary("Reportes por estado y usuarios más reportados.");

        return app;
    }
}
