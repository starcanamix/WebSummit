namespace Inovatec.WebSummit.Common.Helper
{
    public static class StatusCodeHelper
    {
        public static string MapStatusCodeToErrorKey(int statusCode)
        {
            return statusCode switch
            {
                400 => "badRequest",
                401 => "unauthorized",
                403 => "forbidden",
                404 => "notFound",
                500 => "ISE",
                _ => "unknownError",
            };
        }
    }
}