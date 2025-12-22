using Inovatec.WebSummit.Common.Config;
using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.Common.Helper.ExternalSystems;
using Inovatec.WebSummit.InterfacesBL.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;

namespace Inovatec.WebSummit.BL.ExternalSystems.Strapi
{
    public class StrapiProxy : IStrapiProxy
    {
        #region Endpoints

        private const string GetAgendasEndpoint = "?fields=title,description,event_time_start,event_time_end,about_presenter,presenter,isLecture" +
            "&populate[participants][fields]=user_id&populate[picture][populate]&populate=lecture_feedbacks&sort=event_time_start";
        private const string GetAgendaEndpoint = "?fields=title,description,event_time_start,event_time_end,about_presenter,presenter,isLecture" +
            "&populate[participants][fields]=user_id&populate[picture][populate]&populate=lecture_feedbacks";
        private const string GetAgendaSortedEndpoint = "agendas?fields=title,description,event_time_start,event_time_end,presenter,about_presenter,isLecture&filters[isLecture][$eq]=true" +
            "&populate[participants][fields]=user_id&populate[picture][populate]&populate=lecture_feedbacks";
        private const string GetAgendaBaseURL = "agendas";
        private const string GetNewsEndpoint = "news?populate=picture";
        private const string GetDaysAndPresentersEndpoint = "agendas?fields=event_time_start,presenter,isLecture&filters[isLecture][$eq]=true";
        private const string LectureFeedbackBaseURL = "lecture-feedbacks";

        #endregion

        #region Injected services

        private readonly IStrapiProxyAuth _authProxy;

        #endregion

        public StrapiProxy(IStrapiProxyAuth authProxy)
        {
            _authProxy = authProxy;
        }

        #region Implementations

        /// <inheritdoc cref="IStrapiProxy.GetAgendasAsync(string)"/>
        public async Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync()
        {
            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    $"{ConfigProvider.StrapiUrl}/{GetAgendaBaseURL}/{GetAgendaEndpoint}",
                    HttpMethod.Get,
                    GetAuthHeader(jwt)
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);
            ActionResultResponse<List<AgendaModel>> arr = new ActionResultResponse<List<AgendaModel>>();

            if (responseArr.Success)
            {
                arr.Success = true;
                arr.Data = JsonHelper.DeserializeObject<StrapiResponse<List<AgendaModel>>>(responseArr.Data!).Data;
            }
            else
            {
                arr.Success = false;
                arr.Data = null;
                arr.Errors = responseArr.Errors;
            }

            return arr;
        }

        public async Task<ActionResultResponse<AgendaModel>> GetAgendaAsync(string agendaId)
        {
            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    $"{ConfigProvider.StrapiUrl}/{GetAgendaBaseURL}/{agendaId}/{GetAgendasEndpoint}",
                    HttpMethod.Get,
                    GetAuthHeader(jwt)
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);
            ActionResultResponse<AgendaModel> arr = new ActionResultResponse<AgendaModel>();

            if (responseArr.Success)
            {
                arr.Success = true;
                arr.Data = JsonHelper.DeserializeObject<StrapiResponse<AgendaModel>>(responseArr.Data!).Data;
            }
            else
            {
                arr.Success = false;
                arr.Data = null;
                arr.Errors = responseArr.Errors;
            }

            return arr;
        }

        public async Task<ActionResultResponse<AgendaModel>> GetLectureAsync(string lectureId)
        {
            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    $"{ConfigProvider.StrapiUrl}/{GetAgendaBaseURL}/{lectureId}/{GetAgendasEndpoint}",
                    HttpMethod.Get,
                    GetAuthHeader(jwt)
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);
            ActionResultResponse<AgendaModel> arr = new ActionResultResponse<AgendaModel>();

            if (responseArr.Success)
            {
                arr.Success = true;
                arr.Data = JsonHelper.DeserializeObject<StrapiResponse<AgendaModel>>(responseArr.Data!).Data;
            }
            else
            {
                arr.Success = false;
                arr.Data = null;
                arr.Errors = responseArr.Errors;
            }

            return arr;
        }

        public async Task<ActionResultResponse<PaginationResult<LectureFeedback>>> GetLectureFeedbacksAsync(string agendaId, int pageIndex, int pageSize)
        {
            string baseUrl = $"{ ConfigProvider.StrapiUrl }/{ LectureFeedbackBaseURL}";

            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    $"{baseUrl}{GetLectureFeedbacksEndpoint(agendaId, pageIndex, pageSize, true)}",
                    HttpMethod.Get,
                    GetAuthHeader(jwt)
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);
            ActionResultResponse<PaginationResult<LectureFeedback>> arr = new ();

            if (responseArr.Success)
            {
                arr.Success = true;
                arr.Data = new PaginationResult<LectureFeedback>();
                arr.Data.Items = JsonHelper.DeserializeObject<StrapiResponse<List<LectureFeedback>>>(responseArr.Data!).Data;
                arr.Data.Count = await GetTotalCountAsync($"{baseUrl}{GetLectureFeedbacksEndpoint(agendaId, 0, 0, false)}");
            }
            else
            {
                arr.Success = false;
                arr.Data = null;
                arr.Errors = responseArr.Errors;
            }

            return arr;
        }

        private static string GetLectureFeedbacksEndpoint(string agendaId,int pageIndex, int pageSize, bool pagination)
        {
            string endpoint = $"?filters[agenda][documentId][$eq]={agendaId}";

            if (pagination)
            {
                endpoint += $"&sort[0]=updatedAt:desc&populate=agenda&pagination[page]={pageIndex}&pagination[pageSize]={pageSize}";
            }

            return endpoint;
        }

        public async Task<ActionResultResponse<LectureFeedback>> GetLectureFeedbackAsync(string feedbackId)
        {
            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    $"{ConfigProvider.StrapiUrl}/{LectureFeedbackBaseURL}/{feedbackId}?populate=agenda",
                    HttpMethod.Get,
                    GetAuthHeader(jwt)
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);
            ActionResultResponse<LectureFeedback> arr = new ActionResultResponse<LectureFeedback>();

            if (responseArr.Success)
            {
                arr.Success = true;
                arr.Data = JsonHelper.DeserializeObject<StrapiResponse<LectureFeedback>>(responseArr.Data!).Data;
            }
            else
            {
                arr.Success = false;
                arr.Data = null;
                arr.Errors = responseArr.Errors;
            }

            Console.WriteLine(arr.Data);

            return arr;
        }

        public async Task<ActionResultResponse<List<NewsModel>>> GetNewsAsync()
        {
            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    $"{ConfigProvider.StrapiUrl}/{GetNewsEndpoint}",
                    HttpMethod.Get,
                    GetAuthHeader(jwt)
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);
            ActionResultResponse<List<NewsModel>> arr = new ActionResultResponse<List<NewsModel>>();

            if (responseArr.Success)
            {
                arr.Success = true;
                arr.Data = JsonHelper.DeserializeObject<StrapiResponse<List<NewsModel>>>(responseArr.Data!).Data;
            }
            else
            {
                arr.Success = false;
                arr.Data = null;
                arr.Errors = responseArr.Errors;
            }

            return arr;
        }

        /// <inheritdoc cref="IStrapiProxy.GetAgendasSortedAsync(AgendaQueryParams)"/>
        public async Task<ActionResultResponse<List<AgendaModel>>> GetAgendasSortedAsync(AgendaQueryParams query)
        {
            string endpoint = GetAgendasSortedEndpoint(query, true);

            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    endpoint,
                    HttpMethod.Get,
                    GetAuthHeader(jwt)
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);
            ActionResultResponse <List<AgendaModel>> arr = new ActionResultResponse<List<AgendaModel>>();

            if (responseArr.Success)
            {
                int count = await GetTotalCountAsync(GetAgendasSortedEndpoint(query, false));
                arr.Success = true;
                arr.Data = JsonHelper.DeserializeObject<StrapiResponse<List<AgendaModel>>>(responseArr.Data!).Data;
                arr.Count = count;
            }
            else
            {
                arr.Success = false;
                arr.Data = null;
                arr.Errors = responseArr.Errors;
            }

            return arr;
        }

        /// <inheritdoc cref="IStrapiProxy.RegisterAgendaParticipantAsync(string, int)"/>
        public async Task<ActionResultResponse<string>> RegisterAgendaParticipantAsync(string agendaId, int userId)
        {
            
            string endpoint = $"{ConfigProvider.StrapiUrl}/{GetAgendaBaseURL}/{agendaId}";

            string? payload = await GetRegisterAgendaParticipantPayload(agendaId, userId);

            if (payload == null) 
            {
                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                arr.Success = false;
                arr.Data = null;
                arr.Errors.Add("alreadyParticipating");
                return arr;
            }

            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    endpoint,
                    HttpMethod.Put,
                    GetAuthHeader(jwt),
                    payload,
                    ConfigProvider.StrapiContentType
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);

            if (responseArr.Success)
            {
                responseArr.Data = "successRegOnLecture";
            }

            return responseArr;
        }

        public async Task<ActionResultResponse<LectureFeedback>> SaveLectureFeedbacksAsync(LectureFeedbackDTO lectureFeedbackDTO)
        {    
            if (lectureFeedbackDTO == null)
            {
                return new ActionResultResponse<LectureFeedback>
                {
                    Success = false,
                    Errors = { "Invalid feedback data." },
                };
            }

            string endpoint = $"{ConfigProvider.StrapiUrl}/{LectureFeedbackBaseURL}?populate=agenda";

            string payload = JsonConvert.SerializeObject(new
            {
                data = lectureFeedbackDTO,
            });

            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    endpoint,
                    HttpMethod.Post,
                    GetAuthHeader(jwt),
                    payload,
                    ConfigProvider.StrapiContentType
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);

            Console.WriteLine(responseArr);

            ActionResultResponse<LectureFeedback> arr = new();

            if (responseArr.Success)
            {
                arr.Success = true;
                arr.Data = JsonHelper.DeserializeObject<StrapiResponse<LectureFeedback>>(responseArr.Data!).Data;
                arr.StatusCode = responseArr.StatusCode;
            }
            else
            {
                arr.Success = false;
                arr.Data = null;
                arr.Errors = responseArr.Errors;
                arr.StatusCode = responseArr.StatusCode;
            }

            return arr;
        }

        public async Task<ActionResultResponse<string>> UpdateLectureFeedbackAsync(LectureFeedbackDTO lectureFeedbackDTO, string feedbackId)
        {
            
            string endpoint = $"{ConfigProvider.StrapiUrl}/{LectureFeedbackBaseURL}/{feedbackId}";


            if (lectureFeedbackDTO == null)
            {
                return new ActionResultResponse<string>
                {
                    Success = false,
                    Data = null,
                    Errors = { "Invalid feedback data." }
                };
            }

            string payload = JsonConvert.SerializeObject(new
            {
                data = JObject.FromObject(lectureFeedbackDTO),
            });

            Console.WriteLine(payload);

            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    endpoint,
                    HttpMethod.Put,
                    GetAuthHeader(jwt),
                    payload,
                    ConfigProvider.StrapiContentType
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);

            if (responseArr.Success)
            {
                responseArr.Data = "Feedback succesfully updated.";
            }

            return responseArr;
        }

        public async Task<ActionResultResponse<string>> DeleteLectureFeedbackAsync(string feedbackId)
        {

            string endpoint = $"{ConfigProvider.StrapiUrl}/{LectureFeedbackBaseURL}/{feedbackId}";

            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                    ExternalServiceHttpCommunication.SendRequestAsync(
                        endpoint,
                        HttpMethod.Delete,
                        GetAuthHeader(jwt)
                    );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);

            if (responseArr.Success)
            {
                responseArr.Data = "Feedback successfully deleted.";
            }

            return responseArr;
        }

        /// <inheritdoc cref="IStrapiProxy.GetAgendaParticipantsAsync(string)"/>
        public async Task<ActionResultResponse<List<ParticipantModel>>> GetAgendaParticipantsAsync(string agendaId)
        {
            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    $"{ConfigProvider.StrapiUrl}/{GetAgendaBaseURL}/{agendaId}?populate=participants",
                    HttpMethod.Get,
                    GetAuthHeader(jwt)
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);
            ActionResultResponse<List<ParticipantModel>> arr = new ActionResultResponse<List<ParticipantModel>>();

            if (responseArr.Success)
            {
                arr.Success = true;
                arr.Data = JsonHelper.DeserializeObject<StrapiResponse<AgendaModel>>(responseArr.Data!).Data.Participants;
                arr.StatusCode = responseArr.StatusCode;
            }
            else
            {
                arr.Success = false;
                arr.Data = null;
                arr.Errors = responseArr.Errors;
                arr.StatusCode = responseArr.StatusCode;
            }

            return arr;
        }

        /// <inheritdoc cref="IStrapiProxy.RemoveAgendaParticipantAsync(string, int)"/>
        public async Task<ActionResultResponse<string>> RemoveAgendaParticipantAsync(string agendaId, int userId)
        {
            string endpoint = $"{ConfigProvider.StrapiUrl}/{GetAgendaBaseURL}/{agendaId}";

            string? payload = await GetRemoveAgendaParticipantPayload(agendaId, userId);

            if (payload == null)
            {
                ActionResultResponse<string> arr = new ActionResultResponse<string>();
                arr.Success = false;
                arr.Data = null;
                arr.Errors.Add("notParticipating");
                return arr;
            }

            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    endpoint,
                    HttpMethod.Put,
                    GetAuthHeader(jwt),
                    payload,
                    ConfigProvider.StrapiContentType
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);

            if (responseArr.Success)
            {
                responseArr.Data = "successRegOffLecture";
            }

            return responseArr;
        }

        /// <inheritdoc cref="IStrapiProxy.GetAllDaysAndPresentersAsync()"/>
        public async Task<ActionResultResponse<List<AgendaDaysAndPresentersModel>>> GetAllDaysAndPresentersAsync()
        {
            string endpoint = $"{ConfigProvider.StrapiUrl}/{GetDaysAndPresentersEndpoint}";

            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    endpoint,
                    HttpMethod.Get,
                    GetAuthHeader(jwt)
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);
            ActionResultResponse<List<AgendaDaysAndPresentersModel>> arr = new ActionResultResponse<List<AgendaDaysAndPresentersModel>>();

            if (responseArr.Success)
            {
                arr.Success = true;
                arr.Data = JsonHelper.DeserializeObject<StrapiResponse<List<AgendaDaysAndPresentersModel>>>(responseArr.Data!).Data;
            }
            else
            {
                arr.Success = false;
                arr.Data = null;
                arr.Errors = responseArr.Errors;
            }

            return arr;
        }

        #endregion

        #region Endpoint Methods

        /// <summary>
        /// Constructs the endpoint URL for fetching sorted agenda items from Strapi.
        /// Applies sorting, filtering, and pagination based on the provided query parameters.
        /// </summary>
        /// <param name="query">Query parameters including sort options, search term, presenter, and date.</param>
        /// <param name="pagination">Indicates whether pagination parameters should be included in the endpoint.</param>
        /// <returns>A formatted endpoint URL string for the Strapi API.</returns>
        private static string GetAgendasSortedEndpoint(AgendaQueryParams query, bool pagination)
        {
            string endpoint = $"{ConfigProvider.StrapiUrl}/{GetAgendaSortedEndpoint}";

            if (query.SortColumn != null && query.SortMode != null)
            {
                endpoint += $"&sort={query.SortColumn}:{query.SortMode}";
            }
            else
            {
                endpoint += "&sort=event_time_start:asc";
            }

            if (query.Search != null)
            {
                endpoint += $"&filters[$or][0][title][$contains]={query.Search}&filters[$or][1][presenter][$contains]={query.Search}";
            }

            if (query.Presenter != null)
            {
                endpoint += $"&filters[presenter][$eq]={query.Presenter}";
            }

            if (query.Date != null)
            {
                endpoint += $"&filters[event_time_start][$gte]={query.Date}T00:00:00.001Z&filters[event_time_start][$lte]={query.Date}T23:59:59.999Z";
            }

            if(pagination)
            {
                endpoint += $"&pagination[page]={query.PageIndex}&pagination[pageSize]={query.PageSize}";
            }
            
            return endpoint ;
        }

        #endregion

        #region Headers

        /// <summary>
        /// Generates the authorization header dictionary for authenticated requests to Strapi.
        /// </summary>
        /// <param name="token">JWT token used for authentication.</param>
        /// <returns>A dictionary containing the authorization header.</returns>
        private static Dictionary<string, string> GetAuthHeader(string ?token)
        {
            Console.WriteLine(token);
            return new Dictionary<string, string>
            {
                {ConfigProvider.StrapiAuthHeaderKey, $"{ConfigProvider.StrapiScheme} {token}" }
            };
        }

        #endregion

        #region Body

        /// <summary>
        /// Builds the JSON payload required to register a user as a participant for a specific agenda item.
        /// Ensures the user is not already registered before adding them.
        /// </summary>
        /// <param name="agendaId">The ID of the agenda item.</param>
        /// <param name="userId">The ID of the user to register.</param>
        /// <returns>A serialized JSON string representing the update payload, or null if the user is already registered.</returns>
        private async Task<string?> GetRegisterAgendaParticipantPayload(string agendaId, int userId)
        {
            ActionResultResponse<List<ParticipantModel>> existingParticipants = await GetAgendaParticipantsAsync(agendaId);

            if (existingParticipants.Success)
            {
                List<ParticipantConnect> newParticipants = new List<ParticipantConnect>();

                foreach (ParticipantModel p in existingParticipants.Data!)
                {
                    newParticipants.Add(new ParticipantConnect { user_id = p.User_Id});
                }

                ParticipantConnect newParticipant = new ParticipantConnect { user_id = userId };

                if(!newParticipants.Contains(newParticipant))
                {
                    newParticipants.Add(newParticipant);
                }

                AgendaUpdateParticipantRequest updateRequest = new AgendaUpdateParticipantRequest
                {
                    data = new AgendaUpdateData
                    {
                        participants = newParticipants
                    }
                };

                return JsonHelper.SerializeObject(updateRequest);
            }

            return null;
        }

        /// <summary>
        /// Builds the JSON payload required to remove a user from the participant list of a specific agenda item.
        /// </summary>
        /// <param name="agendaId">The ID of the agenda item.</param>
        /// <param name="userId">The ID of the user to remove.</param>
        /// <returns>A serialized JSON string representing the update payload, or null if the user is not registered.</returns>
        private async Task<string?> GetRemoveAgendaParticipantPayload(string agendaId, int userId)
        {
            ActionResultResponse<List<ParticipantModel>> existingParticipants = await GetAgendaParticipantsAsync(agendaId);

            if (existingParticipants.Success)
            {
                List<ParticipantConnect> newParticipants = new List<ParticipantConnect>();
                foreach (ParticipantModel p in existingParticipants.Data!)
                {
                    if (userId != p.User_Id)
                        newParticipants.Add(new ParticipantConnect { user_id = p.User_Id });
                }

                AgendaUpdateParticipantRequest updateRequest = new AgendaUpdateParticipantRequest
                {
                    data = new AgendaUpdateData
                    {
                        participants = newParticipants
                    }
                };

                return JsonHelper.SerializeObject(updateRequest);
            }

            return null;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Sends an HTTP request with JWT authentication and retries once if the initial request fails due to unauthorized access.
        /// </summary>
        /// <param name="requestFunc">A function that performs the HTTP request using a JWT token.</param>
        /// <returns>An ActionResultResponse containing the response data or error details.</returns>
        private async Task<ActionResultResponse<string>> HandleResponseWithRetryAsync(Func<string?, Task<HttpResponseMessage?>> requestFunc)
        {
            string? token = await _authProxy.AuthenticateAsync(false);
            HttpResponseMessage? response = await requestFunc(token);

            ActionResultResponse<string> resultResponse = await HandleResponseAsync(response);

            if(resultResponse.Success || resultResponse.StatusCode != (int)HttpStatusCode.Unauthorized)
            {
                return resultResponse;
            }

            token = await _authProxy.AuthenticateAsync(true);
            response = await requestFunc(token);

            return await HandleResponseAsync(response);
        }

        /// <summary>
        /// Processes the HTTP response and maps it to an ActionResultResponse object.
        /// Handles success, error, and null response cases.
        /// </summary>
        /// <param name="response">The HTTP response message received from the API.</param>
        /// <returns>An ActionResultResponse containing the response content, status code, and any errors.</returns>
        private static async Task<ActionResultResponse<string>> HandleResponseAsync(HttpResponseMessage? response)
        {
            ActionResultResponse<string> resultResponse = new ActionResultResponse<string>();

            if (response?.IsSuccessStatusCode ?? false)
            {
                resultResponse.Success = true;
                resultResponse.Data = await response!.Content.ReadAsStringAsync();
                resultResponse.StatusCode = (int)response.StatusCode;
            }
            else if (response != null)
            {
                resultResponse.Success = false;
                resultResponse.Data = null;
                resultResponse.StatusCode = (int)response.StatusCode;
                resultResponse.Errors.Add(StatusCodeHelper.MapStatusCodeToErrorKey((int)response.StatusCode));
            }
            else
            {
                resultResponse.Success = false;
                resultResponse.Data = null;
                resultResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                resultResponse.Errors.Add(StatusCodeHelper.MapStatusCodeToErrorKey((int)HttpStatusCode.InternalServerError));
            }

            return resultResponse;
        }

        /// <summary>
        /// Retrieves the total count of items from the Strapi API by sending a GET request to the specified endpoint.
        /// </summary>
        /// <param name="endpoint">The endpoint URL to fetch agenda items.</param>
        /// <returns>The total number of agenda items returned by the API.</returns>
        private async Task<int> GetTotalCountAsync(string endpoint)
        {
            Func<string?, Task<HttpResponseMessage?>> requestFunc = (jwt) =>
                ExternalServiceHttpCommunication.SendRequestAsync(
                    endpoint,
                    HttpMethod.Get,
                    GetAuthHeader(jwt)
                );

            ActionResultResponse<string> responseArr = await HandleResponseWithRetryAsync(requestFunc);

            int count = 0;
            if (responseArr.Success)
            {
                List<AgendaModel> data = JsonHelper.DeserializeObject<StrapiResponse<List<AgendaModel>>>(responseArr.Data!).Data;
                count = data.Count;
            }

            Console.WriteLine("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
            Console.WriteLine(responseArr.Data);
            Console.WriteLine("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");

            return count;
        }

        #endregion
    }
}