using System;
using System.IO;

using SharpCompress.Archives;
using SharpCompress.Common;
using ZipArchive = SharpCompress.Archives.Zip.ZipArchive;

namespace UnzSub.App
{
    public static class Util
    {
        public static async Task UnzipFileAsync(string zipFile, string destinationPath, bool overwrite, CancellationToken token = default)
        {
            await Task.Run(() =>
            {
                using var stream = new FileStream(zipFile, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 81920);
                using var archive = ZipArchive.OpenArchive(stream);
                foreach (var entry in archive.Entries)
                {
                    if (entry.IsDirectory)
                    {
                        continue;
                    }

                    Console.Write($"{entry.Key}..");
                    entry.WriteToDirectory(destinationPath, new ExtractionOptions()
                    {
                        ExtractFullPath = true,
                        Overwrite = overwrite,
                        PreserveFileTime = true
                    });
                }
            }, token);

            Console.WriteLine($"> Unzipped {zipFile} to {destinationPath}");
        }
    }
}