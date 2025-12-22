using AutoMapper;
using Azure.Core;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesBL.ExternalSystems.Strapi;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Inovatec.WebSummit.BL
{
    public class LectureFeedbackBL: ILectureFeedbackBL
    {
        #region Injected services

        private readonly IStrapiBL _strapiBL;
        private readonly IUnitOfWorkProvider _unitOfWorkProvider;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;

        #endregion

        public LectureFeedbackBL(IStrapiBL stapiBL, IUnitOfWorkProvider unitOfWorkProvider, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _strapiBL = stapiBL;
            _unitOfWorkProvider = unitOfWorkProvider;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
        }

        public async Task<ActionResultResponse<PaginationResult<LectureFeedback>>> GetLectureFeedbacksAsync(string agendaId, int pageIndex, int pageSize)
        {
            var res = await _strapiBL.GetLectureFeedbacksAsync(agendaId, pageIndex, pageSize);

            List<long> userIds = new();
            List<User> users = new();

            using (var uow = _unitOfWorkProvider.Begin())
            {
                if (res.Success && res.Data != null)
                {
                    userIds = res.Data.Items.Select(f => f.User_Id).Distinct().ToList();
                    users = await uow.UserDAL.GetUsersByIdsAsync(userIds);
                }
            }

            var userMap = users.ToDictionary(u => u.Id);

            if(res.Success && res.Data != null)
            {
                foreach (var feedback in res.Data.Items)
                {
                    if (userMap.TryGetValue(feedback.User_Id, out var user))
                    {
                        if (user == null)
                        {
                            res.Success = false;
                            res.Errors = new List<string>
                        {
                            $"User with ID {feedback.User_Id} not found.",
                        };

                            return res;
                        }

                        feedback.User = _mapper.Map<UserDto>(user);
                    }
                }
            }

            return res;
        }

        public async Task<ActionResultResponse<LectureFeedback>> GetLectureFeedbackAsync(string feedbackId)
        {
            var res = await _strapiBL.GetLectureFeedbackAsync(feedbackId);

            User? user = new();

            using (var uow = _unitOfWorkProvider.Begin())
            {
                if (res.Success && res.Data != null)
                {
                    user = await uow.UserDAL.GetUserByIdAsync(res.Data.User_Id);
                }
            }


            if (user == null && res.Success && res.Data != null)
            {
                res.Success = false;
                res.Errors = new List<string>
                {
                    $"User with ID {res.Data.User_Id} not found.",
                };
            }

            return res;

        }

        public async Task<ActionResultResponse<LectureFeedback>> SaveLectureFeedbackAsync(SaveLectureFeedbackRequest request)
        {
            var agenda = await _strapiBL.GetAgendaAsync(request.AgendaId);

            if(!agenda.Success || agenda.Data == null)
            {
                return new ActionResultResponse<LectureFeedback>
                {
                    Success = false,
                    Errors = new List<string>
                    {
                        "Lecture does not exist."
                    },
                };
            }

            if (agenda.Data.Event_Time_End >= DateTime.UtcNow)
            {
                return new ActionResultResponse<LectureFeedback>
                {
                    Success = false,
                    Errors = new List<string>
                    {
                        "Cannot give feedback until lecture has been finished."
                    },
                };
            }

            if (!agenda.Data.Participants.Any(p => p.User_Id == request.UserId))
            {
                return new ActionResultResponse<LectureFeedback>
                {
                    Success = false,
                    Errors = new List<string>
                    {
                        "Cannot give feedbacks on lectures you haven't participated in."
                    },
                };
            }

            if (agenda.Data.Lecture_Feedbacks.Any(lf => lf.User_Id == request.UserId))
            {
                return new ActionResultResponse<LectureFeedback>
                {
                    Success = false,
                    Errors = new List<string>
                    {
                        "You have already rated this lecture."
                    },
                };
            }

            if (!agenda.Data.IsLecture)
            {
                return new ActionResultResponse<LectureFeedback>
                {
                    Success = false,
                    Errors = new List<string>
                    {
                        "Cannot give feedback on non lecture events."
                    },
                };
            }

            var res = await _strapiBL.SaveLectureFeedbackAsync(request);

            if(res.Success && res.Data != null)
            {
                User? user;
                using (var uow = _unitOfWorkProvider.Begin())
                {
                    user = await uow.UserDAL.GetUserByIdAsync(res.Data.User_Id);
                }

                if(user == null)
                {
                    res.Success = false;
                    res.Errors = new List<string>
                    {
                        $"User with ID {res.Data.User_Id} not found.",
                    };
                }
                else
                {
                    res.Data.User = _mapper.Map<UserDto>(user);
                }
            }

            return res;
        }

        public async Task<ActionResultResponse<string>> UpdateLectureFeedbackAsync(SaveLectureFeedbackRequest request, string feedbackId)
        {
            var agenda = await _strapiBL.GetAgendaAsync(request.AgendaId);

            if (!agenda.Success || agenda.Data == null)
            {
                return new ActionResultResponse<string>
                {
                    Success = false,
                    Errors = new List<string>
                    {
                        "Lecture does not exist."
                    },
                };
            }

            if (agenda.Data.Event_Time_End >= DateTime.UtcNow)
            {
                return new ActionResultResponse<string>
                {
                    Success = false,
                    Errors = new List<string>
                    {
                        "Cannot give feedback until lecture has been finished."
                    },
                };
            }

            if (!agenda.Data.Participants.Any(p => p.User_Id == request.UserId))
            {
                return new ActionResultResponse<string>
                {
                    Success = false,
                    Errors = new List<string>
                    {
                        "Cannot give feedbacks on lectures you haven't participated in."
                    },
                };
            }

            if (!agenda.Data.IsLecture)
            {
                return new ActionResultResponse<string>
                {
                    Success = false,
                    Errors = new List<string>
                    {
                        "Cannot give feedback on non lecture events."
                    },
                };
            }

            return await _strapiBL.UpdateLectureFeedbackAsync(request, feedbackId);
        }

        public async Task<ActionResultResponse<string>> DeleteLectureFeedbackAsync(string feedbackId)
        {
            var feedback = await _strapiBL.GetLectureFeedbackAsync(feedbackId);

            if (!feedback.Success || feedback.Data == null)
            {
                return new ActionResultResponse<string>
                {
                    Success = false,
                    Errors = new List<string>()
                    {
                        "Feedback does not exist."
                    }
                };
            }


            if(feedback.Data != null) {
                string? userIdString = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!long.TryParse(userIdString, out long userId))
                {
                    throw new Exception("Invalid user ID in token.");
                }


                if (feedback.Data.User_Id != userId)
                {
                    return new ActionResultResponse<string>
                    {
                        Success = false,
                        Errors = new List<string>()
                        {
                            "Cannot delete review that is not yours."
                        }
                    };
                }
            }

            return await _strapiBL.DeleteLectureFeedbackAsync(feedbackId);
        }
    }
}