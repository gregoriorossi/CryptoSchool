using CryptoSchool.Core;
using CryptoSchool.Core.Algorithms;
using CryptoSchool.Core.Interfaces;

namespace CryptoSchool.Api.Common;

public static class ServiceExtension
{
    public static IServiceCollection RegisterService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ICaesarCipher, CaesarCipher>(provider =>
        {
            int alphabetLength = AlphabetConsts.AlphabetToIndex.Count;
            return new CaesarCipher(alphabetLength);
        });

        //services.AddOptions<CaesarCipherSettings>()
        //    .Bind(configuration.GetSection(Consts.Config.CaesarCipher.SectionName))
        //    .ValidateDataAnnotations()
        //    .ValidateOnStart();

        return services;
    }
}
