using CommentsAnalytics.Application.Repositories;
using CommentsAnalytics.Domain.Entities.Api;

namespace CommentsAnalytics.Persistence.Repositories.Api
{
    public sealed class SocialCommentApiRepository : ISocialCommentApiRepository
    {
        public Task<IEnumerable<SocialComment>> GetSocialCommentsAsync()
        {
            throw new NotImplementedException();
        }
    }
}
