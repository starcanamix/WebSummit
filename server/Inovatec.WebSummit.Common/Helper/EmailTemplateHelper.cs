using System.Reflection;

namespace Inovatec.WebSummit.Common.Helper
{
    public static class EmailTemplateHelper
    {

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

