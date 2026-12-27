using CryptoSchool.Api.Models.Settings;
using CryptoSchool.Core;
using CryptoSchool.Core.Algorithms;
using CryptoSchool.Core.Interfaces;
using CryptoSchool.Core.Services;
using Microsoft.Extensions.Options;

namespace CryptoSchool.Api.Common;

public static class ServiceExtension
{
    public static IServiceCollection RegisterService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ICipherService, CipherService>();

        services.AddSingleton<ICaesarCipher, CaesarCipher>(provider =>
        {
            var settings = provider.GetRequiredService<IOptions<CaesarCipherSettings>>().Value;
            int shiftBy = AlphabetHelper.GetCharacterIndex(settings.ShiftBy[0]);
            int alphabetLength = AlphabetConsts.AlphabetToIndex.Count;
            return new CaesarCipher(shiftBy, alphabetLength);
        });

        services.AddOptions<CaesarCipherSettings>()
            .Bind(configuration.GetSection(Consts.Config.CaesarCipher.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
}
