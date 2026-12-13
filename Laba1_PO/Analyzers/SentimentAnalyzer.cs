// <copyright file="SentimentAnalyzer.cs" company="Laba1_PO">
// Copyright (c) Laba1_PO. All rights reserved.
// </copyright>

namespace Laba1_PO.Analyzers
{
    using System;
    using System.Linq;
    using Serilog; // Подключаем логгер

    /// <summary>
    /// Анализатор тональности текста.
    /// </summary>
    public class SentimentAnalyzer : ITextAnalyzer
    {
        /// <summary>
        /// Основы слов (без окончаний).
        /// </summary>
        private static readonly string[] PositiveStems =
            {
            "хорош", "отличн", "прекрасн", "супер", "радост", "рад", "счастлив",
            };

        private static readonly string[] NegativeStems =
            {
            "плох", "ужасн", "отврат", "груст", "проблем", "бед",
            };

        /// <summary>
        /// Gets Получает имя анализатора.
        /// </summary>
        public string Name => "Анализ тональности";

        /// <summary>
        /// Анализирует тональность текста.
        /// </summary>
        /// <param name="text">Входной текст.</param>
        /// <returns>Строка с результатом анализа.</returns>
        public string Analyze(string text)
        {
            Log.Information("SentimentAnalyzer: Запуск анализа тональности");

            if (string.IsNullOrWhiteSpace(text))
            {
                Log.Warning("SentimentAnalyzer: Получен пустой текст");
                return "Тональность: нейтральная (+0 / -0)";
            }

            try
            {
                // Разбиваем текст на отдельные слова (исправлен перенос параметров SA1116)
                var words = text.ToLower()
                    .Split(
                        new[] { ' ', '\t', '\n', '\r', '.', ',', '!', '?', ';', ':', '-', '(', ')' },
                        StringSplitOptions.RemoveEmptyEntries);

                // Проверяем, начинается ли каждое ОТДЕЛЬНОЕ слово с одной из основ
                int positive = words.Count(word => PositiveStems.Any(stem => word.StartsWith(stem, StringComparison.Ordinal)));
                int negative = words.Count(word => NegativeStems.Any(stem => word.StartsWith(stem, StringComparison.Ordinal)));

                // Заменяем вложенный тернарник на if-else (исправляем ошибку S3358)
                string sentiment;
                if (positive > negative)
                {
                    sentiment = "позитивная";
                }
                else if (negative > positive)
                {
                    sentiment = "негативная";
                }
                else
                {
                    sentiment = "нейтральная";
                }

                Log.Debug("SentimentAnalyzer: Тональность определена как {Sentiment}", sentiment);
                return $"Тональность: {sentiment} (+{positive} / -{negative})";
            }
            catch (ArgumentException ex)
            {
                // Убрали Log.Error (S2139) и добавили обертку
                throw new InvalidOperationException("Ошибка аргумента в SentimentAnalyzer", ex);
            }
            catch (Exception ex)
            {
                // Убрали Log.Error (S2139) и добавили обертку
                throw new InvalidOperationException("Непредвиденная ошибка в SentimentAnalyzer", ex);
            }
        }
    }
}