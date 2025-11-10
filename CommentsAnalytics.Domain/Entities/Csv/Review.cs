namespace CommentsAnalytics.Domain.Entities.Csv
{
    public class Review
    {
        public int IdReview { get; set; }
        public int IdClient { get; set; }
        public int IdProduct { get; set; }
        public DateTime ReviewDate { get; set; }
        public string Comment { get; set; } = string.Empty;
        public string Rating { get; set; } = string.Empty;
        public int SatisfactionRating { get; set; }
        public string Source { get; set; } = string.Empty;


        //IdReview,IdCliente,IdProducto,Fecha,Comentario,Rating
    }
}
