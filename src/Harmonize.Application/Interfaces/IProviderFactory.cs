using Harmonize.Domain.Interfaces;

namespace Harmonize.Application.Interfaces;

public interface IProviderFactory
{
    IMusicProvider GetProvider(string providerName);
}
