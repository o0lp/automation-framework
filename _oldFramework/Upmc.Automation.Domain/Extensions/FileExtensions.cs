namespace Upmc.Automation.Domain.Extensions;

/// <summary>
/// Provides extension methods for file-related operations, such as creating files with specified sizes and types.
/// </summary>
public static class FileExtensions
{
    /// <summary>
    /// Essentially an overload of the CreateFile method. This method takes a
    /// file size parameter of the type integer as well as a value from the
    /// FileExtensionTypes smart enum, and an option string value for that
    /// specifies the path where the file is to be created.
    /// </summary>
    /// <param name="fileSize"></param>
    /// <param name="extensionType"></param>
    /// <param name="dirPath"></param>
    /// <param name="optFileName"></param>
    /// <returns></returns>
    public static string CreateNewFile(
        int fileSize,
        string extensionType,
        string dirPath,
        string optFileName = null)
    {
        var data = new byte[fileSize * 1024];
        var fileName = (optFileName.IsNullOrEmpty()
            ? $"{GeneralExtensions.GetNewGuidAsString()}.{extensionType}"
            : optFileName)!;
        var file = Path.Combine(dirPath, fileName);

        if (!Path.Exists(dirPath))
        {
            CreateNewFolder(dirPath);
        }

        new Random().NextBytes(data);
        File.WriteAllBytes(file, data);
        return file;
    }

    /// <summary>
    /// Create a new file of the specified size and type
    /// </summary>
    /// <param name="size"></param>
    /// <param name="extensionType"></param>
    /// <param name="dirPath"></param>
    /// <param name="optFileName"></param>
    /// <returns></returns>
    public static string CreateNewFile(
        FileSize size,
        string extensionType,
        string dirPath,
        string optFileName = null)
    {
        var data = new byte[(int)size * 1024];
        var fileName = (optFileName.IsNullOrEmpty()
            ? $"{GeneralExtensions.GetNewGuidAsString()}.{extensionType}"
            : optFileName)!;
        var file = Path.Combine(dirPath, fileName);
        var rng = new Random();

        if (!Path.Exists(dirPath))
        {
            CreateNewFolder(dirPath);
        }

        rng.NextBytes(data);
        File.WriteAllBytes(file, data);
        return file;
    }

    /// <summary>
    /// Permanently delete file from specified folder
    /// </summary>
    /// <param name="fileName"></param>
    /// <param name="pathToFile"></param>
    public static void DeleteFile(string fileName, string pathToFile)
    {
        new DirectoryInfo(pathToFile)
            .GetFiles()
            .Where(f => f.Name.HasValue(fileName))
            .ForEach(file => file.Delete());
    }

    /// <summary>
    /// Creates all directories and subdirectories in the specified path unless they already exist.
    /// </summary>
    /// <param name="folderPath"></param>
    private static void CreateNewFolder(string folderPath)
    {
        if (Directory.Exists(folderPath))
        {
            return;
        }

        Directory.CreateDirectory(folderPath!);  // If directory does not exist, create it.
    }
}