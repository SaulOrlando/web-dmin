using Microsoft.AspNetCore.Authorization;

namespace AdopPlant.Analytics.Security;

/// <summary>Controla si los analistas activos también pueden acceder.</summary>
public sealed class EsAdministradorRequirement(bool soloAdministrador = true) : IAuthorizationRequirement
{
    public bool SoloAdministrador { get; } = soloAdministrador;
}
