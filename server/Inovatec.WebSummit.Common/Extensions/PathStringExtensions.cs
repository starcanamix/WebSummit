using Microsoft.AspNetCore.Http;

namespace Inovatec.WebSummit.Common.Extensions
{
    public static class PathStringExtensions
    {
        private static readonly List<string> _hubPaths = new List<string> 
        { 
            "/chathub",
        };

        public static bool IsHubPath(this PathString path)
        {
            return _hubPaths.Exists(s => path.StartsWithSegments(s));
        }
    }
}