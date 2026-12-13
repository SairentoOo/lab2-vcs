// <copyright file="KeywordExtractor.cs" company="Laba1_PO">
// Copyright (c) Laba1_PO. All rights reserved.
// </copyright>

namespace Laba1_PO.Analyzers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Serilog; // Подключаем логгер

    /// <summary>
    /// Анализатор для поиска ключевых слов в тексте.
    /// </summary>
    public class KeywordExtractor : ITextAnalyzer
    {
        /// <summary>
        /// Gets Получает имя анализатора.
        /// </summary>
        public string Name => "Ключевые слова";

        private static readonly HashSet<string> StopWords =
            new HashSet<string> { "и", "в", "на", "с", "по", "а", "но", "что", "это", "я", "не" };

        /// <summary>
        /// Выполняет поиск ключевых слов в тексте.
        /// </summary>
        /// <param name="text">Текст для анализа.</param>
        /// <returns>Строка с ключевыми словами.</returns>
        public string Analyze(string text)
        {
            // Логируем начало работы
            Log.Information("KeywordExtractor: Запуск поиска ключевых слов");

            // Проверка на пустой текст (защита от ошибки)
            if (string.IsNullOrWhiteSpace(text))
            {
                Log.Warning("KeywordExtractor: Получен пустой текст");
                return "Ключевые слова: (нет)";
            }

            try
            {
                // Исправлен перенос параметров (SA1116)
                var words = text.ToLower()
                    .Split(
                        new[] { ' ', '\t', '\n', '\r', '.', ',', '!', '?', ';', ':' },
                        StringSplitOptions.RemoveEmptyEntries)
                    .Where(w => !StopWords.Contains(w) && w.Length > 2)
                    .ToList();

                if (words.Count == 0)
                {
                    Log.Debug("KeywordExtractor: Ключевые слова не найдены");
                    return "Ключевые слова: (нет)";
                }

                var top = words.GroupBy(w => w)
                               .OrderByDescending(g => g.Count())
                               .Take(3)
                               .Select(g => $"{g.Key} ({g.Count()})");

                var result = $"Ключевые слова: {string.Join(", ", top)}";
                Log.Debug("KeywordExtractor: Найдены слова: {Result}", result);

                return result;
            }
            catch (ArgumentException ex)
            {
                // Убрали Log.Error, чтобы убрать предупреждение S2139 (дублирование логов)
                throw new InvalidOperationException("Ошибка аргумента в KeywordExtractor", ex);
            }
            catch (Exception ex)
            {
                // Убрали Log.Error, чтобы убрать предупреждение S2139
                throw new InvalidOperationException("Непредвиденная ошибка в KeywordExtractor", ex);
            }
        }
    }
}