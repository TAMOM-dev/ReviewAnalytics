

using CommentsAnalytics.Application.Interfaces;
using CommentsAnalytics.Application.Repositories;
using CommentsAnalytics.Application.Result;

namespace CommentsAnalytics.Application.Services
{
    public class ReviewHandlerService : IReviewHandlerService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly ISocialCommentApiRepository _socialCommentApiRepository;
        private readonly ICsvReviewFileReaderRepository _csvReviewFileReaderRepository;

        public ReviewHandlerService(IReviewRepository reviewRepository,
                                    ISocialCommentApiRepository socialCommentApiRepository,
                                    ICsvReviewFileReaderRepository csvReviewFileReaderRepository)
        {
            _csvReviewFileReaderRepository = csvReviewFileReaderRepository;
            _socialCommentApiRepository = socialCommentApiRepository;
            _reviewRepository = reviewRepository;
        }

        public Task<ResultService> ProcessReviewDataAsync()
        {
            throw new NotImplementedException();
        }
    }
}
