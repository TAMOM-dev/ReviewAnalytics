using CommentsAnalytics.Application.Repositories;
using CommentsAnalytics.Domain.Entities.Csv;

namespace CommentsAnalytics.Persistence.Repositories.Db
{
    public sealed class ReviewRepository : IReviewRepository
    {
        public Task<IEnumerable<Review>> GetSurveyDataAsync()
        {
            throw new NotImplementedException();
        }
    }
}
