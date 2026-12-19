using System;
using System.IO;
using System.Linq;
using System.Text;

namespace GitDB
{
    static class FileSystemHelper
    {
        /// <summary>
        /// Returns a filename built from the first letter of the text passed across.
        /// </summary>
        /// <param name="text"></param>
        /// <param name="extension"></param>
        /// <param name="length"></param>
        /// <param name="suffix"></param>
        /// <returns></returns>
        public static string FileNameFromFirstLettersOf(string text, string extension = ".csv", int length = 1, string suffix = "")
        {
            var normalisedText = (text ?? "").Trim();
            var result = new StringBuilder(
                normalisedText.Substring(
                    0, Math.Min(normalisedText.Length, length)
                )
            );
            for(var i = 0;i < result.Length;++i) {
                if(Path.GetInvalidFileNameChars().Contains(result[i])) {
                    result[i] = '_';
                }
            }
            if(result.Length == 0) {
                result.Append('_');
            }
            result.Append(suffix);

            return $"{result}{extension}";
        }
    }
}
