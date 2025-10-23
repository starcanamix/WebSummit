using System.Reflection;

namespace Inovatec.WebSummit.Common.Helper
{
    public static class EmailTemplateHelper
    {
        /// <summary>
        /// Loads an embedded resource template file from the executing assembly by its name.
        /// </summary>
        /// <param name="templateName">The name of the embedded template file to load.</param>
        /// <returns>The content of the template file as a string.</returns>
        /// <exception cref="FileNotFoundException">Thrown if the specified template resource is not found.</exception>
        public static string LoadTemplate(string templateName)
        {
            var assembly = Assembly.GetExecutingAssembly();

            var resourceName = assembly.GetManifestResourceNames()
                .FirstOrDefault(name => name.EndsWith(templateName));

            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
                throw new FileNotFoundException($"Embedded template not found: {resourceName}");

            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }

        /// <summary>
        /// Replaces placeholder tokens in the template string with corresponding values from the dictionary.
        /// Placeholders must be in the format [[Key]].
        /// </summary>
        /// <param name="template">The template string containing placeholders.</param>
        /// <param name="values">A dictionary of key-value pairs used to replace placeholders.</param>
        /// <returns>The template string with all placeholders replaced by their corresponding values.</returns>
        public static string ReplacePlaceholders(string template, Dictionary<string, string> values)
        {
            foreach (var kvp in values)
            {
                template = template.Replace($"[[{kvp.Key}]]", kvp.Value);
            }

            return template;
        }
    }
}