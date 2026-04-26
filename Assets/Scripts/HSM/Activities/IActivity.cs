using System.Threading;
using System.Threading.Tasks;

namespace HSM
{
    public interface IActivity
    {
        ActivityMode Mode { get; }
        Task ActivateAsync(CancellationToken ct);
        Task DeactivateAsync(CancellationToken ct);
        
        
    }
}