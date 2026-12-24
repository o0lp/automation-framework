using System.IO;
using System.Security.Cryptography;

namespace Upmc.Automation.Playwright.Auth;

/// <summary>
/// A captured authentication state: Playwright storage-state JSON plus optional sessionStorage JSON.
/// Both values can contain credentials or tokens and must never be logged or committed.
/// </summary>
/// <param name="StorageStateJson">JSON produced by <c>IBrowserContext.StorageStateAsync()</c>.</param>
/// <param name="SessionStorageJson">Optional JSON (<c>{"origin":"...","data":{...}}</c>) captured for sessionStorage, which Playwright storage state does not include.</param>
/// <param name="CapturedUtc">When the state was captured.</param>
public sealed record AuthState(string StorageStateJson, string SessionStorageJson, DateTimeOffset CapturedUtc);

/// <summary>
/// Result of <see cref="AuthStateCache.GetOrCreateAsync"/>.
/// </summary>
/// <param name="State">The valid cached or newly created state.</param>
/// <param name="Created">True when the caller's factory ran (the caller's context is already authenticated).</param>
public sealed record AuthStateResult(AuthState State, bool Created);

/// <summary>
/// Framework-owned, thread-safe cache of authenticated browser state keyed by a caller supplied string
/// (for example <c>user|app|environment</c>). Parallel tests asking for the same key log in only once
/// (single-flight); the others wait and reuse the result.
/// <para>
/// State is kept in memory and, only when <see cref="PlaywrightSettings.AUTH_STATE_PERSIST"/> is enabled, also written to
/// <see cref="PlaywrightSettings.AUTH_STATE_DIRECTORY"/> (default <c>.playwright-auth</c> under the test output folder, git-ignored)
/// so later runs can reuse it until it expires. File names are hashes of the key and contents are never logged.
/// </para>
/// </summary>
public static class AuthStateCache
{
    private static readonly ConcurrentDictionary<string, AuthState> Entries = new();
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> Locks = new();

    /// <summary>
    /// Gets the effective time-to-live used when none is supplied.
    /// </summary>
    public static TimeSpan DefaultTimeToLive => TimeSpan.FromMinutes(Math.Max(1, PlaywrightSettings.AUTH_STATE_TTL_MINUTES));

    /// <summary>
    /// Returns an unexpired state for the key from memory (or disk when persistence is enabled), otherwise false.
    /// </summary>
    /// <param name="key">Cache key.</param>
    /// <param name="state">The cached state when found.</param>
    /// <param name="timeToLive">Optional TTL override.</param>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1021:Avoid out parameters", Justification = "TryGet follows the standard Try pattern and preserves the existing public API.")]
    public static bool TryGet(string key, out AuthState state, TimeSpan? timeToLive = null)
    {
        ValidateKey(key);
        var ttl = timeToLive ?? DefaultTimeToLive;
        if (Entries.TryGetValue(key, out state))
        {
            if (!IsExpired(state, ttl))
            {
                return true;
            }
            Entries.TryRemove(key, out _);
        }

        if (PlaywrightSettings.AUTH_STATE_PERSIST && TryReadFile(key, out state) && !IsExpired(state, ttl))
        {
            Entries[key] = state;
            return true;
        }

        state = null;
        return false;
    }

    /// <summary>
    /// Stores a state for the key, replacing any existing entry.
    /// </summary>
    public static void Set(string key, AuthState state)
    {
        ValidateKey(key);
        ArgumentNullException.ThrowIfNull(state);
        Entries[key] = state;
        if (PlaywrightSettings.AUTH_STATE_PERSIST)
        {
            TryWriteFile(key, state);
        }
    }

    /// <summary>
    /// Removes the key from memory and disk, for example when the application rejects the cached session.
    /// </summary>
    public static void Invalidate(string key)
    {
        ValidateKey(key);
        Entries.TryRemove(key, out _);
        TryDeleteFile(key);
    }

    /// <summary>
    /// Removes every in-memory entry and any persisted files. Call from <c>AssemblyCleanup</c> when files should not outlive the run.
    /// </summary>
    public static void Clear()
    {
        Entries.Clear();
        try
        {
            var directory = GetDirectory();
            if (Directory.Exists(directory))
            {
                foreach (var file in Directory.GetFiles(directory, "*.json"))
                {
                    File.Delete(file);
                }
            }
        } catch (Exception)
        {
            // best effort
        }
    }

    /// <summary>
    /// Returns a valid state for the key, running <paramref name="factory"/> only when none exists or it expired.
    /// Concurrent callers for the same key wait for a single factory execution. A failing factory caches nothing.
    /// </summary>
    /// <param name="key">Cache key such as <c>user|app|environment</c>.</param>
    /// <param name="factory">Performs the login and returns the captured state.</param>
    /// <param name="timeToLive">Optional TTL override; defaults to <see cref="DefaultTimeToLive"/>.</param>
    /// <param name="cancellationToken">Cancels waiting for the lock.</param>
    public static async Task<AuthStateResult> GetOrCreateAsync(
        string key,
        Func<Task<AuthState>> factory,
        TimeSpan? timeToLive = null,
        CancellationToken cancellationToken = default)
    {
        ValidateKey(key);
        ArgumentNullException.ThrowIfNull(factory);

        if (TryGet(key, out var cached, timeToLive))
        {
            return new AuthStateResult(cached, false);
        }

        var gate = Locks.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken);
        try
        {
            if (TryGet(key, out cached, timeToLive))
            {
                return new AuthStateResult(cached, false);
            }

            var created = await factory();
            Set(key, created);
            return new AuthStateResult(created, true);
        } finally
        {
            gate.Release();
        }
    }

    private static bool IsExpired(AuthState state, TimeSpan ttl) => DateTimeOffset.UtcNow - state.CapturedUtc >= ttl;

    private static void ValidateKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new ArgumentException("An auth state key is required.", nameof(key));
        }
    }

    private static string GetDirectory() =>
        string.IsNullOrWhiteSpace(PlaywrightSettings.AUTH_STATE_DIRECTORY)
            ? Path.Combine(AppContext.BaseDirectory, ".playwright-auth")
            : PlaywrightSettings.AUTH_STATE_DIRECTORY;

    private static string GetFilePath(string key)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
        return Path.Combine(GetDirectory(), $"{hash}.json");
    }

    private sealed record FileModel(string StorageStateJson, string SessionStorageJson, DateTimeOffset CapturedUtc);

    private static bool TryReadFile(string key, out AuthState state)
    {
        state = null;
        try
        {
            var path = GetFilePath(key);
            if (!File.Exists(path))
            {
                return false;
            }

            var model = JsonSerializer.Deserialize<FileModel>(File.ReadAllText(path));
            if (model is null || string.IsNullOrEmpty(model.StorageStateJson))
            {
                return false;
            }

            state = new AuthState(model.StorageStateJson, model.SessionStorageJson, model.CapturedUtc);
            return true;
        } catch (Exception)
        {
            return false;
        }
    }

    private static void TryWriteFile(string key, AuthState state)
    {
        try
        {
            Directory.CreateDirectory(GetDirectory());
            var json = JsonSerializer.Serialize(new FileModel(state.StorageStateJson, state.SessionStorageJson, state.CapturedUtc));
            File.WriteAllText(GetFilePath(key), json);
        } catch (Exception)
        {
            // persistence is best effort; the in-memory entry is still valid
        }
    }

    private static void TryDeleteFile(string key)
    {
        try
        {
            var path = GetFilePath(key);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        } catch (Exception)
        {
            // best effort
        }
    }
}
