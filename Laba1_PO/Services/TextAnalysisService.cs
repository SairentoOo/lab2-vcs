// <copyright file="TextAnalysisService.cs" company="Laba1_PO">
// Copyright (c) Laba1_PO. All rights reserved.
// </copyright>

namespace Laba1_PO.Services
{
    using System;
    using System.Collections.Generic;
    using Laba1_PO.Analyzers;
    using Serilog; // Подключаем логгер

    /// <summary>
    /// Основной сервис для применения всех анализаторов к тексту.
    /// </summary>
    public class TextAnalysisService
    {
        private readonly IEnumerable<ITextAnalyzer> analyzers;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="TextAnalysisService"/>.
        /// </summary>
        /// <param name="analyzers">Коллекция анализаторов (внедрение зависимостей).</param>
        public TextAnalysisService(IEnumerable<ITextAnalyzer> analyzers)
        {
            this.analyzers = analyzers ?? throw new ArgumentNullException(nameof(analyzers));
        }

        /// <summary>
        /// Применяет все доступные анализаторы к переданному тексту.
        /// </summary>
        /// <param name="text">Текст для анализа.</param>
        /// <returns>Список строк с результатами анализа.</returns>
        public List<string> AnalyzeText(string text)
        {
            Log.Information("TextAnalysisService: Запуск полного анализа текста");

            var results = new List<string>();

            // Шаг 5: Защита от пустого текста
            if (string.IsNullOrWhiteSpace(text))
            {
                Log.Warning("TextAnalysisService: Передан пустой текст");
                results.Add("Ошибка: текст пуст или не содержит символов.");
                return results;
            }

            // Исправлено SA1101: добавили this. перед analyzers
            foreach (var analyzer in this.analyzers)
            {
                try
                {
                    Log.Debug("TextAnalysisService: Вызов анализатора {Name}", analyzer.Name);
                    var result = analyzer.Analyze(text);
                    results.Add($"[{analyzer.Name}] {result}");
                }
                // Шаг 3: Обработка исключений
                catch (ArgumentException ex)
                {
                    Log.Error(ex, "TextAnalysisService: Ошибка аргумента в анализаторе {Name}", analyzer.Name);
                    results.Add($"[{analyzer.Name}] Ошибка аргумента: {ex.Message}");
                }
                catch (Exception ex)
                {
                    // Если один анализатор упал, логируем и продолжаем работу остальных
                    Log.Error(ex, "TextAnalysisService: Непредвиденная ошибка в анализаторе {Name}", analyzer.Name);
                    results.Add($"[{analyzer.Name}] Непредвиденная ошибка: {ex.Message}");
                }
            }

            Log.Information("TextAnalysisService: Анализ завершен успешно");
            return results;
        }
    }
}