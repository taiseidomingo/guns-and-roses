using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using GunsAndRoses.EditorTools;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Entry point for Unity Build Automation. Set "Pre-Export Method" to CloudBuildHooks.PreExport.
/// Unity's documentation asks for this class to be in Assets/Editor.
/// </summary>
public static class CloudBuildHooks
{
    private const string LogPrefix = "GNR-EXPORT";
    private const int LogChunkLength = 1000;

    public static void PreExport()
    {
        ProjectSetup.Apply();
        AssetDatabase.Refresh();
        ExportGeneratedFiles();
    }

    /// <summary>
    /// Nobody opens this project in a local editor, so the settings and .meta files that Unity
    /// generates exist only on the build machine. This prints them to the build log as a
    /// base64 zip, so they can be recovered and committed.
    /// </summary>
    private static void ExportGeneratedFiles()
    {
        byte[] zip = ZipFiles(FindGeneratedFiles());
        string text = Convert.ToBase64String(zip);

        string hash;
        using (SHA256 sha = SHA256.Create())
        {
            hash = BitConverter.ToString(sha.ComputeHash(zip)).Replace("-", string.Empty);
        }

        int count = (text.Length + LogChunkLength - 1) / LogChunkLength;
        Log("BEGIN " + count + " " + hash);
        for (int i = 0; i < count; i++)
        {
            int start = i * LogChunkLength;
            Log(i + " " + text.Substring(start, Math.Min(LogChunkLength, text.Length - start)));
        }

        Log("END");
    }

    private static IEnumerable<string> FindGeneratedFiles()
    {
        var files = new List<string>();
        files.AddRange(Directory.GetFiles("ProjectSettings", "*", SearchOption.AllDirectories));
        files.AddRange(Directory.GetFiles("Assets", "*.meta", SearchOption.AllDirectories));
        files.AddRange(Directory.GetFiles("Assets/_Project/Settings", "*.asset", SearchOption.AllDirectories));
        // URP creates its global settings and default volume profile directly in Assets.
        files.AddRange(Directory.GetFiles("Assets", "*.asset", SearchOption.TopDirectoryOnly));
        files.Add("Packages/packages-lock.json");
        return files.Where(File.Exists).Select(path => path.Replace('\\', '/')).Distinct();
    }

    private static byte[] ZipFiles(IEnumerable<string> paths)
    {
        using (var stream = new MemoryStream())
        {
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, true))
            {
                foreach (string path in paths)
                {
                    using (Stream entry = archive.CreateEntry(path).Open())
                    {
                        byte[] content = File.ReadAllBytes(path);
                        entry.Write(content, 0, content.Length);
                    }
                }
            }

            return stream.ToArray();
        }
    }

    private static void Log(string message)
    {
        Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "{0} {1}", LogPrefix, message);
    }
}
