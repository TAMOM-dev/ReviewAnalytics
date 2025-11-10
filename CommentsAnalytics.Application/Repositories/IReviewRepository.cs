

using CommentsAnalytics.Domain.Entities.Csv;


namespace CommentsAnalytics.Application.Repositories
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetSurveyDataAsync();
    }
}
