using Harmonize.Application.Interfaces;
using Harmonize.Domain.Interfaces;

namespace Harmonize.Infrastructure.Providers;

public class ProviderFactory(IEnumerable<IMusicProvider> providers) : IProviderFactory
{
    private readonly Dictionary<string, IMusicProvider> _providers =
        providers.ToDictionary(p => p.ProviderName, StringComparer.OrdinalIgnoreCase);

    public IMusicProvider GetProvider(string providerName)
    {
        if (_providers.TryGetValue(providerName, out var provider))
            return provider;

        throw new NotSupportedException($"Provider '{providerName}' is not supported. Available: {string.Join(", ", _providers.Keys)}");
    }
}
