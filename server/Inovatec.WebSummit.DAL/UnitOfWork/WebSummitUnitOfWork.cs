using Inovatec.WebSummit.Common.Services.UserService;
using Inovatec.WebSummit.DAL.Context;
using Inovatec.WebSummit.InterfacesDAL;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;

namespace Inovatec.WebSummit.DAL.UnitOfWork
{
    public class WebSummitUnitOfWork : UnitOfWork, IWebSummitUnitOfWork
    {
        public WebSummitUnitOfWork(WebSummitDbContext context, IUserService userService) : base(context, userService)
        {
        }

        /// <summary>
        /// Gets an instance of <see cref="IUserDAL"/> used for accessing user-related data operations.
        /// The instance is initialized lazily using the <c>GetOrInitDAL</c> method.
        /// </summary>
        public IUserDAL UserDAL => GetOrInitDAL<UserDAL>();

        /// <summary>
        /// Gets an instance of <see cref="IChatDAL"/> used for accessing chat-related data operations.
        /// The instance is initialized lazily using the <c>GetOrInitDAL</c> method.
        /// </summary>
        public IChatDAL ChatDAL => GetOrInitDAL<ChatDAL>();

        /// <summary>
        /// Gets an instance of <see cref="IUserDAL"/> used for accessing user-related data operations.
        /// The instance is initialized lazily using the <c>GetOrInitDAL</c> method.
        /// </summary>
        public IMessageDAL MessageDAL => GetOrInitDAL<MessageDAL>();
        /// Gets an instance of <see cref="IFileStorageDAL"/> used for accessing File Storage-related data operations.
        /// The instance is initialized lazily using the <c>GetOrInitDAL</c> method.
        /// </summary>
        public IFileStorageDAL FileStorageDAL => GetOrInitDAL<FileStorageDAL>();

        public INotificationDAL NotificationDAL => GetOrInitDAL<NotificationDAL>();
        public IChatParticipantDAL ChatParticipantDAL => GetOrInitDAL<ChatParticipantDAL>();
    }
}