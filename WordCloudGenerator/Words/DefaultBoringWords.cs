using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace WordCloudGenerator.Words
{
    internal static class DefaultBoringWords
    {
        private const string ResourceSuffix = "DefaultBoringWords.txt";

        public static IReadOnlyList<string> Load()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = assembly
                .GetManifestResourceNames()
                .FirstOrDefault(name => name.EndsWith(ResourceSuffix, StringComparison.Ordinal));

            if (resourceName is null)
                throw new InvalidOperationException();

            using var stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException();
            using var reader = new StreamReader(stream);

            var words = new List<string>();
            string line;
            while ((line = reader.ReadLine()) is not null)
            {
                if (!string.IsNullOrWhiteSpace(line))
                    words.Add(line.Trim());
            }

            return words;
        }
    }
}