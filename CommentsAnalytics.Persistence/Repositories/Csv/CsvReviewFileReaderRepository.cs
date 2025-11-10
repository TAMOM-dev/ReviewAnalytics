using CommentsAnalytics.Application.Repositories;
using CommentsAnalytics.Domain.Entities.Csv;
using CsvHelper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CommentsAnalytics.Persistence.Repositories.Csv
{
    public sealed class CsvReviewFileReaderRepository : ICsvReviewFileReaderRepository
    {
        private readonly string _filePath;
        private readonly ILogger<CsvReviewFileReaderRepository> _logger;
        private readonly IConfiguration _configuration;

        public CsvReviewFileReaderRepository(IConfiguration configuration,
                                             ILogger<CsvReviewFileReaderRepository> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<IEnumerable<Review>> ReadFileAsync(string filePath)
        {
            List<Review> reviewData = new List<Review>();

            _logger.LogInformation("Reading CSV file path: {FilePath}", filePath);
            
            try
            {
                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, System.Globalization.CultureInfo.InvariantCulture);

                await foreach (var record in csv.GetRecordsAsync<Review>())
                {
                    reviewData.Add(record);
                }
            }
            catch (Exception)
            {
                reviewData = null;
                _logger.LogError("Error reading CSV file at {FilePath}", filePath);
            }

            return reviewData;
        }
    }
}
