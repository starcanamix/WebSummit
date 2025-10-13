using Inovatec.WebSummit.Common.Config;
using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.Common.Helper.ExternalSystems;
using Inovatec.WebSummit.InterfacesBL.ExternalSystems;
using Inovatec.WebSummit.Models.Response.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.BL.ExternalSystems
{
    public class StrapiProxy : IStrapiProxy
    {
        private const string GetAgendaEndpoint = "agendas?fields=title,description,event_time_start,event_time_end,presenter&populate[participants][fields]=username,email,name,surname&sort=event_time_start&locale=";

        /// <inheritdoc cref="IStrapiProxy.GetAgendasAsync(string)"/>
        public async Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync(string lang)
        {
            var headers = new Dictionary<string, string>
            {
                {ConfigProvider.StrapiAuthHeaderKey, $"{ConfigProvider.StrapiScheme} {ConfigProvider.StrapiToken}" }
            };

            HttpResponseMessage? response = await ExternalServiceHttpCommunication.SendRequestAsync($"{ConfigProvider.StrapiUrl}/{GetAgendaEndpoint}{lang}", HttpMethod.Get, headers);
            
            ActionResultResponse<List<AgendaModel>> arr = new ActionResultResponse<List<AgendaModel>>();
            if (response?.IsSuccessStatusCode ?? false)
            {
                string content = await response.Content.ReadAsStringAsync();
                arr.Success = true;
                arr.Data = JsonHelper.DeserializeObject<StrapiResponse<AgendaModel>>(content).Data;
            }
            else if(response!= null)
            {
                arr.Success= false;
                arr.Data = null;
                var statusCode = (int)response.StatusCode;
                arr.Errors.Add(StatusCodeHelper.MapStatusCodeToErrorKey(statusCode));
            }
            else
            {
                arr.Success = false;
                arr.Data = null;
                arr.Errors.Add("unknownError");
            }
            return arr;
        }
    }
}