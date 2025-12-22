using AutoMapper;
using Azure.Core;
using Inovatec.WebSummit.InterfacesBL.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.BL.ExternalSystems.Strapi
{
    public class StrapiBL : IStrapiBL
    {
        #region Injected services

        private readonly IStrapiProxy _proxy;
        private readonly IMapper _mapper;

        #endregion

        public StrapiBL(IStrapiProxy proxy, IMapper mapper)
        {
            _proxy = proxy;
            _mapper = mapper;
        }

        #region Implementations

        public async Task<ActionResultResponse<List<NewsModel>>> GetNewsAsync()
        {
            return await _proxy.GetNewsAsync();
        }

        public Task<ActionResultResponse<PaginationResult<LectureFeedback>>> GetLectureFeedbacksAsync(string agendaId, int pageIndex, int pageSize)
        {
            return  _proxy.GetLectureFeedbacksAsync(agendaId, pageIndex, pageSize);
        }

        public Task<ActionResultResponse<LectureFeedback>> GetLectureFeedbackAsync(string feedbackId)
        {
            return  _proxy.GetLectureFeedbackAsync(feedbackId);
        }

        public async Task<ActionResultResponse<LectureFeedback>> SaveLectureFeedbackAsync(SaveLectureFeedbackRequest request)
        {
            LectureFeedbackDTO lectureFeedback = _mapper.Map<LectureFeedbackDTO>(request);
            return await _proxy.SaveLectureFeedbacksAsync(lectureFeedback);
        }

        public async Task<ActionResultResponse<string>> UpdateLectureFeedbackAsync(SaveLectureFeedbackRequest request, string feedbackId)
        {
            LectureFeedbackDTO lectureFeedback = _mapper.Map<LectureFeedbackDTO>(request);
            return await _proxy.UpdateLectureFeedbackAsync(lectureFeedback, feedbackId);
        }

        public void CalculateLectureRating(AgendaModel lecture)
        {
            if (lecture.IsLecture && lecture.Lecture_Feedbacks != null && lecture.Lecture_Feedbacks.Any())
            {
                lecture.AverageRating = Math.Round(lecture.Lecture_Feedbacks.Average(f => f.Rating), 2);
            }
        }

        public async Task<ActionResultResponse<string>> DeleteLectureFeedbackAsync(string feedbackId)
        {
            return await _proxy.DeleteLectureFeedbackAsync(feedbackId);
        }

        public async Task<ActionResultResponse<List<AgendaModel>>> GetAgendasAsync()
        {
            ActionResultResponse<List<AgendaModel>> res = await _proxy.GetAgendasAsync();
            if (!res.Success || res.Data == null) return res;

            foreach (var agenda in res.Data)
            {
                CalculateLectureRating(agenda);
            }

            return res;
        }

        public async Task<ActionResultResponse<AgendaModel>> GetAgendaAsync(string agendaId)
        {
            ActionResultResponse<AgendaModel> res = await _proxy.GetAgendaAsync(agendaId);
            if (!res.Success || res.Data == null) return res;

            CalculateLectureRating(res.Data);

            return res;
        }


        public async Task<ActionResultResponse<AgendaModel>> GetLectureAsync(string lectureId)
        {
            ActionResultResponse<AgendaModel> res = await _proxy.GetLectureAsync(lectureId);
            if (!res.Success || res.Data == null) return res;

            if(!res.Data.IsLecture)
            {
                res.Data = null;
                res.Success = false;
                res.Errors = new List<string>
                {
                    "Event in not a lecture."
                };
            }

            CalculateLectureRating(res.Data!);

            return res;
        }

        public async Task<ActionResultResponse<List<AgendaModel>>> GetAgendasSortedAsync(AgendaQueryParams query)
        {
            ActionResultResponse<List<AgendaModel>> res = await _proxy.GetAgendasSortedAsync(query);
            if (!res.Success || res.Data == null) return res;

            foreach(var agenda in res.Data)
            {
                CalculateLectureRating(agenda);
            }

            return res;
        }

        public async Task<ActionResultResponse<string>> RegisterAgendaParticipantAsync(string agendaId, int userId)
        {
            var agenda = await _proxy.GetLectureAsync(agendaId);

            if(agenda.Success && agenda.Data != null)
            {
                if(DateTime.UtcNow >= agenda.Data.Event_Time_Start)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Errors = new List<string>
                        {
                            "Cannot register on a lecture that has already started."
                        },
                    };
                }
            }
            else
            {
                return new ActionResultResponse<string>
                {
                    Success = false,
                    Errors = agenda.Errors,
                };
            }

            return await _proxy.RegisterAgendaParticipantAsync(agendaId, userId);
        }

        public async Task<ActionResultResponse<string>> RemoveAgendaParticipantAsync(string agendaId, int userId)
        {
            var agenda = await _proxy.GetLectureAsync(agendaId);

            if (agenda.Success && agenda.Data != null)
            {
                if (DateTime.UtcNow >= agenda.Data.Event_Time_Start)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Errors = new List<string>
                        {
                            "Cannot unregister from a lecture that has already started."
                        },
                    };
                }
            }
            else
            {
                return new ActionResultResponse<string>
                {
                    Success = false,
                    Errors = agenda.Errors,
                };
            }


            return await _proxy.RemoveAgendaParticipantAsync(agendaId, userId);
        }

        public async Task<ActionResultResponse<List<AgendaDaysAndPresentersModel>>> GetAllDaysAndPresentersAsync()
        {
            return await _proxy.GetAllDaysAndPresentersAsync();
        }

        #endregion
    }
}