using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace GitDB
{
    class VirtualFileSystem
    {
        /// <summary>
        /// Gets a map of filenames (case insensitive) pathed from the root folder (using the environment's
        /// directory separator) to the entire line-by-line content of that file.
        /// </summary>
        public Dictionary<string, IReadOnlyList<string>> TextFileContentByRelativePath { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Gets or sets a relative (from the root folder) file system path that will
        /// be examined for files that are *NOT* in <see cref="TextFileContentByRelativePath"/>. All files
        /// that are not known to the virtual file system are removed from the live file system. If this
        /// is null then nothing gets removed.
        /// </summary>
        public string DeleteAllMissingFilesUnder { get; set; }

        /// <summary>
        /// Gets or sets a property indicating that all empty folders under <see cref="DeleteAllMissingFilesUnder"/>
        /// should be removed.
        /// </summary>
        public bool DeleteAllEmptyFolders { get; set; }

        /// <summary>
        /// Gets a list of extensions to ignore when looking for extant files to delete.
        /// </summary>
        public IList<string> IgnoreExtensionsWhenDeletingMissingFiles { get; set; } = new List<string>();

        /// <summary>
        /// Applies the content of the virtual file system to disk.
        /// </summary>
        /// <param name="root"></param>
        /// <param name="writeTimeUtc"></param>
        public void ApplyToFileSystem(string root, DateTime writeTimeUtc)
        {
            var knownFullPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach(var kvp in TextFileContentByRelativePath) {
                var relativePath = kvp.Key;
                var lines = kvp.Value;

                var fullPath = Path.Combine(root, relativePath);
                knownFullPaths.Add(fullPath);
                if(FileHasChanged(fullPath, lines)) {
                    WriteLines(fullPath, lines, writeTimeUtc);
                }
            }

            if(!String.IsNullOrEmpty(DeleteAllMissingFilesUnder)) {
                RemovePhysicalFilesNotInVFS(root, knownFullPaths);
            }
        }

        public static IReadOnlyList<string> ConvertTextToLines(string text) => (text ?? "").Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);

        private void RemovePhysicalFilesNotInVFS(string root, HashSet<string> virtualFileSystemFiles)
        {
            var ignoreExtensions = IgnoreExtensionsWhenDeletingMissingFiles ?? new string[0];
            var rootFullPath = Path.Combine(root, DeleteAllMissingFilesUnder);

            if(Directory.Exists(rootFullPath)) {
                foreach(var extantFullPath in Directory.GetFiles(rootFullPath, "*.*", SearchOption.AllDirectories)) {
                    var extension = Path.GetExtension(extantFullPath);
                    var ignoreFile = ignoreExtensions.Any(ignoreExt => String.Equals(ignoreExt, extension, StringComparison.InvariantCultureIgnoreCase));
                    if(!ignoreFile && !virtualFileSystemFiles.Contains(extantFullPath)) {
                        File.Delete(extantFullPath);
                    }
                }

                if(DeleteAllEmptyFolders) {
                    var allDirectories = Directory.GetDirectories(rootFullPath, "*", SearchOption.AllDirectories)
                        .OrderByDescending(r => r)
                        .ToArray();
                    foreach(var directory in allDirectories) {
                        if(!Directory.EnumerateFileSystemEntries(directory).Any()) {
                            Directory.Delete(directory, recursive: false);
                        }
                    }
                }
            }
        }

        private void WriteLines(string fullPath, IReadOnlyList<string> lines, DateTime writeTimeUtc)
        {
            var folder = Path.GetDirectoryName(fullPath);
            if(!Directory.Exists(folder)) {
                Directory.CreateDirectory(folder);
            }
            var updateCreateTime = !File.Exists(fullPath);
            try {
                File.WriteAllLines(fullPath, lines, Encoding.UTF8);
            } catch(Exception) {
                CommandRunner.ReportProgress($"Encountered an issue writing to save {lines.Count} lines to {fullPath}");
                throw;
            }

            var fileInfo = new FileInfo(fullPath);
            if(updateCreateTime) {
                fileInfo.CreationTimeUtc = writeTimeUtc;
            }
            fileInfo.LastWriteTimeUtc = writeTimeUtc;
        }

        private bool FileHasChanged(string fullPath, IReadOnlyList<string> expectedLines)
        {
            var result = !File.Exists(fullPath);

            if(!result) {
                var actualLines = File.ReadAllLines(fullPath);
                result = actualLines.Length != expectedLines.Count;
                if(!result) {
                    for(var idx = 0;!result && idx < actualLines.Length;++idx) {
                        result = actualLines[idx] != expectedLines[idx];
                    }
                }
            }

            return result;
        }
    }
}
