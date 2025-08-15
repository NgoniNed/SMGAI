namespace BackedKestrel.SentimentAnalysis
{
    public class SentimentPrediction
    {
        [Microsoft.ML.Data.ColumnName("PredictedLabel")]
        public bool Sentiment { get; set; }
        [Microsoft.ML.Data.ColumnName("Probability")]
        public float Probability { get; set; }
        [Microsoft.ML.Data.ColumnName("Score")]
        public float Score { get; set; }
    }
}
