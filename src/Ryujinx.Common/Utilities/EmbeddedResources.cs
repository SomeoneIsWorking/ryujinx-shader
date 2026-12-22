using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Ryujinx.Common
{
    public static class EmbeddedResources
    {
        /// <summary>Reads a text resource named "Assembly.Name/path/to/file".</summary>
        public static string ReadAllText(string filename)
        {
            int separator = filename.IndexOf('/');
            string assemblyName = filename[..separator];
            Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().Single(a => a.GetName().Name == assemblyName);
            using Stream stream = assembly.GetManifestResourceStream(filename.Replace('/', '.'));

            if (stream == null)
            {
                return null;
            }

            using StreamReader reader = new(stream);

            return reader.ReadToEnd();
        }
    }
}
