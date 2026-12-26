using CryptoSchool.Api.Models.Settings;
using CryptoSchool.Core.Interfaces;
using CryptoSchool.Core.Services;

namespace CryptoSchool.Api.Common;

public static class ServiceExtension
{
    public static IServiceCollection RegisterService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ICipherService, CipherService>();

        services.Configure<CaesarCipherSettings>(configuration.GetSection(Consts.Config.CaesarCipher.SectionName));

        return services;
    }
}
