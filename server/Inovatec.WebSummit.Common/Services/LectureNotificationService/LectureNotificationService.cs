using Inovatec.WebSummit.Common.Config;
using Inovatec.WebSummit.Hubs.NotificationHub;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ViewModels;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Timers;

namespace Inovatec.WebSummit.Common.Services.LectureNotificationService
{

    public class LectureNotificationService : IHostedService
    {
        private System.Timers.Timer _timer;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IServiceScopeFactory _scopeFactory;

        public LectureNotificationService(IHubContext<NotificationHub> hubContext, IServiceScopeFactory scopeFactory)
        {
            _hubContext = hubContext;
            _scopeFactory = scopeFactory;
        }

        /// <inheritdoc cref="IHostedService.StartAsync(CancellationToken)"/>>
        /// Implementation of IHostedService.StartAsync method
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new System.Timers.Timer(ConfigProvider.TimerInterval * 10000);
            _timer.Elapsed += TimerListener;
            _timer.AutoReset = true;
            _timer.Enabled = true;

            return Task.CompletedTask;
        }

        /// <inheritdoc cref="IHostedService.StartAsync(CancellationToken)"/>>
        /// Implementation of IHostedService.StartAsync method
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Stop();
            _timer?.Dispose();

            return Task.CompletedTask;
        }

        private void TimerListener(object? sender, ElapsedEventArgs e)
        {
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
            CheckLectures();
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
        }

        private async Task CheckLectures()
        {
            _timer.Enabled = false;

            try
            {
                var now = DateTime.UtcNow;
                List<AgendaModel> lectures = await GetAllLecturesAsync();

                foreach (AgendaModel lecture in lectures)
                {
                    var timeUntilStart = lecture.Event_Time_Start.ToUniversalTime() - now;

                    if (timeUntilStart.TotalMinutes >= 9 && timeUntilStart.TotalMinutes <= 10)
                    {
                        foreach (ParticipantModel participant in lecture.Participants)
                        {
                            await _hubContext.Clients.User(participant.User_Id.ToString())
                                .SendAsync("LectureNotification", lecture.Title);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
            }

            _timer.Enabled = true;
        }

        private async Task<List<AgendaModel>> GetAllLecturesAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var agendaUI = scope.ServiceProvider.GetRequiredService<IAgendaUI>();

            ActionResultResponse<List<AgendaModel>> resultResponse = await agendaUI.GetAgendasAsync();
            return resultResponse.Data!;
        }
    }
}