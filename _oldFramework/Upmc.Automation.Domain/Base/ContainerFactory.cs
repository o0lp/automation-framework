using System.ComponentModel;

namespace Upmc.Automation.Domain.Base;

/// <summary>
/// Contain methods to manage the StructureMap IoC container.
/// </summary>
public static class ContainerFactory
{
    /// <summary>
    /// container instance
    /// </summary>
    private static readonly Container Container;

    static ContainerFactory() => Container = new Container();

}