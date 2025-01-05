using System.IO.Compression;
using System.IO.Hashing;
using System.Security.Cryptography;
using System.Text.Encodings.Web;
using System.Text.Json;
using AssetsTools.NET.Extra;

namespace SynapseZipping;

public static class Utils
{
    public static JsonSerializerOptions PrettyOptions { get; } = new()
    {
        WriteIndented = true
    };

    public static string Md5Hash(this FileInfo file)
    {
        byte[] inputBytes = File.ReadAllBytes(file.FullName);
        byte[] hashBytes = MD5.HashData(inputBytes);

        string hex = Convert.ToHexString(hashBytes);
        return hex.Replace("-", string.Empty).ToLower();
    }

    public static byte[] Minify(this string json)
    {
        JsonWriterOptions options =
            new()
            {
                Indented = false,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        using JsonDocument document = JsonDocument.Parse(json);
        using MemoryStream stream = new();
        using Utf8JsonWriter writer = new(stream, options);
        document.WriteTo(writer);
        writer.Flush();
        return stream.ToArray();
    }

    public static string ReplaceInvalidChars(this string filename)
    {
        string result = string.Join("_", filename.Split(Path.GetInvalidFileNameChars()));
        return result.Replace(" ", "_");
    }

    public static async Task<uint> GetCrc(this FileInfo fileInfo)
    {
        Crc32 crc = new();
        AssetsManager manager = new();
        BundleFileInstance bundleFileInstance = manager.LoadBundleFile(fileInfo.FullName, false);

        if (bundleFileInstance.file.DataIsCompressed)
        {
            bundleFileInstance.file = BundleHelper.UnpackBundle(bundleFileInstance.file);
        }
        else
        {
            Console.WriteLine($"WARNING: [{fileInfo.FullName}] is uncompressed");
        }

        await crc.AppendAsync(bundleFileInstance.BundleStream);
        uint result = crc.GetCurrentHashAsUInt32();
        manager.UnloadAll(true);
        return result;
    }

    public static async Task<bool> ValidateCrc(this FileInfo fileInfo, uint expected)
    {
        string path = Path.Combine(fileInfo.Directory!.Name, fileInfo.Name);
        Console.WriteLine($"Validating CRC for [{path}]");
        uint result = await fileInfo.GetCrc();
        if (result == expected)
        {
            return true;
        }

        Console.WriteLine($"CRC mismatch on [{path}], expected: [{expected}], calculated: [{result}]");
        return false;
    }

    public static FileInfo ZipFiles(string path, IEnumerable<FileInfo> files)
    {
        Console.WriteLine($"Creating [{path}]");
        using FileStream fileStream = new(path, FileMode.CreateNew);
        using ZipArchive archive = new(fileStream, ZipArchiveMode.Create, false);
        foreach (FileInfo file in files)
        {
            archive.CreateEntryFromFile(file.FullName, file.Name, CompressionLevel.SmallestSize);
            /*ZipArchiveEntry zipArchiveEntry = archive.CreateEntry(file.Name, CompressionLevel.SmallestSize);
            using Stream zipStream = zipArchiveEntry.Open();
            byte[] fileBytes;
            if (file.Extension != ".dat")
            {
                fileBytes = File.ReadAllBytes(file.FullName);
            }
            else
            {
                string json = File.ReadAllText(file.FullName);
                fileBytes = json.Minify();
            }

            zipStream.Write(fileBytes, 0, fileBytes.Length);*/
        }

        return new FileInfo(path);
    }
}
