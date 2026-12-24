#nullable enable

#nullable enable
using System.Threading;

namespace Upmc.Automation.Domain.Helpers;

/// <summary>
/// thread local random generator
/// </summary>
public class ThreadLocalRandom
{
    /// <summary>
    /// To avoid creating a lot of Random instances, we wrap Random in a custom type
    /// </summary>
    public static Random Instance => _local ??= GetNewRandom();

    [ThreadStatic]
    private static Random? _local;

    private static Random GetNewRandom()
    {
        var seedCounter = new Random(Guid.NewGuid().GetHashCode()).Next();
        var seed = Interlocked.Increment(ref seedCounter);
        return new Random(seed);
    }
}
