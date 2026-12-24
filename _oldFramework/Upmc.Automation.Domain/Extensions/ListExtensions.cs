#nullable enable
namespace Upmc.Automation.Domain.Extensions;

/// <summary>
/// Provides extension methods for performing asynchronous operations on lists.
/// </summary>
/// <remarks>This static class contains methods that extend the functionality of the
/// generic <see cref="List{T}"/> type, enabling asynchronous processing of list elements. All
/// methods are thread-unsafe and should be used with care in multithreaded scenarios.</remarks>
public static class ListExtensions
{
    /// <summary>
    /// Executes the specified asynchronous action on each element of the collection and
    /// returns a task that completes when all actions have finished.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the collection.</typeparam>
    /// <param name="collection">The list of elements to process. Cannot be null.</param>
    /// <param name="action">The asynchronous action to perform on each element. Cannot be null.</param>
    /// <returns>A task that represents the asynchronous operation. The result contains an enumerable
    /// list of the processed elements.</returns>
    public static async Task<IEnumerable<T>> ForEachAsync<T>(
        this List<T> collection,
        Func<T, Task> action)
    {
        var listOfTasks = collection.Select(DoAsyncResult).ToList();
        return await Task.WhenAll<T>(listOfTasks);
    }

    //Async method to be awaited
    private static Task<T> DoAsyncResult<T>(T item) => Task.FromResult(item);
}