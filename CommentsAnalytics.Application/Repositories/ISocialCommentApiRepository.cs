

using CommentsAnalytics.Domain.Entities.Api;

namespace CommentsAnalytics.Application.Repositories
{
    public interface ISocialCommentApiRepository 
    {
        Task<IEnumerable<SocialComment>> GetSocialCommentsAsync();
    }
}
