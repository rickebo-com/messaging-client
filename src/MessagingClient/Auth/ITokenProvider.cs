using System.Threading;
using System.Threading.Tasks;

namespace MessagingClient;

public interface ITokenProvider
{
    Task<string?> GetAccessTokenAsync(CancellationToken ct = default);
}

