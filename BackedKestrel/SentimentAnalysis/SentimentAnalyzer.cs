
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BackedKestrel.Data;

namespace BackedKestrel.SentimentAnalysis
{
    public class SentimentAnalyzer
    {
        private readonly string _modelPath;
        private readonly ApplicationDbContext _context;
        private readonly MLContext _mlContext = new MLContext();
        private readonly string _modelDirectory;


        private string GetModelPath(string userId)
        {
            return Path.Combine(_modelPath, $"SentimentModel_{userId}.zip");
        }

        public SentimentAnalyzer(string modelPath, ApplicationDbContext context)
        {
            Directory.CreateDirectory(modelPath);
            _modelPath = modelPath;
            _context = context;
            _mlContext = new MLContext(); 
        }

        public async Task<SentimentData> Predict(string userId, string text)
        {
            ITransformer? model = await LoadModel(userId);

            try
            {
                var predictionEngine = _mlContext.Model.CreatePredictionEngine<SentimentData, SentimentPrediction>(model);

                var sampleStatement = new SentimentData { Text = text };

                SentimentPrediction prediction = predictionEngine.Predict(sampleStatement);
                return new SentimentData
                {
                    Sentiment = prediction.Sentiment,
                    Probability = prediction.Probability,
                    Score = prediction.Score
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during prediction: {ex.Message}");
                throw;
            }
        }

        private async Task<ITransformer> LoadModel(string userId)
        {
            string modelPath = GetModelPath(userId);

            if (File.Exists(modelPath))
            {
                try
                {
                    ITransformer model = _mlContext.Model.Load(modelPath, out var modelSchema);

                    return model;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading model for user {userId}: {ex.Message}");
                    return await TrainAndSaveModel(userId);
                }
            }
            else
            {
                return await TrainAndSaveModel(userId);
            }
        }

        
        public async Task RetrainModel(string userId, List<SentimentData> trainingData)
        {
            string modelPath = GetModelPath(userId);
            IDataView trainingDataView = _mlContext.Data.LoadFromEnumerable(trainingData);

            int hashBits = 16;
            int vectorLength = (int)Math.Pow(2, hashBits);

            var textFeaturizationEstimator = _mlContext.Transforms.Text.FeaturizeText("Features", nameof(SentimentData.Text))
                  .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression("Sentiment", "Features"));

            ITransformer model = textFeaturizationEstimator.Fit(trainingDataView);
            _mlContext.Model.Save(model, trainingDataView.Schema, modelPath);
        }

        private async Task<ITransformer> TrainAndSaveModel(string userId)
        {
            string modelPath = GetModelPath(userId);

            var trainingData = await _context.SentimentData
               .Where(
                s => s.Text != null
                &&
                s.JournalId
                !=
                null
                &&
                _context.JournalEntries.Any())
               .ToListAsync();

            if (trainingData == null || trainingData.Count == 0)
            {
                trainingData = new List<SentimentData>()
                {
                    new SentimentData { Text = "This is a great day!", Sentiment = true },
                    new SentimentData { Text = "I'm feeling terrible.", Sentiment = false }
                };
            }

            IDataView trainingDataView = _mlContext.Data.LoadFromEnumerable(trainingData);

            var pipeline = _mlContext.Transforms.Text.FeaturizeText("Features", nameof(SentimentData.Text))
                .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression("Sentiment", "Features"));

            ITransformer model = pipeline.Fit(trainingDataView);

            _mlContext.Model.Save(model, trainingDataView.Schema, modelPath);

            return model;
        }
    }
}
