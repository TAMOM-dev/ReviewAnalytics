

using CommentsAnalytics.Application.Result;

namespace CommentsAnalytics.Application.Interfaces
{
    public interface IReviewHandlerService
    {
        Task<ResultService> ProcessReviewDataAsync();
    }
}
