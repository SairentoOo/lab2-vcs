// <copyright file="WordCounter.cs" company="Laba1_PO">
// Copyright (c) Laba1_PO. All rights reserved.
// </copyright>

namespace Laba1_PO.Analyzers
{
    using System;
    using Serilog; // Подключаем логгер

    /// <summary>
    /// Анализатор для подсчета количества слов в тексте.
    /// </summary>
    public class WordCounter : ITextAnalyzer
    {
        /// <summary>
        /// Gets Получает имя анализатора.
        /// </summary>
        public string Name => "Подсчёт слов";

        /// <summary>
        /// Подсчитывает количество слов в тексте.
        /// </summary>
        /// <param name="text">Входной текст.</param>
        /// <returns>Строка с результатом.</returns>
        public string Analyze(string text)
        {
            Log.Information("WordCounter: Запуск подсчета слов");

            // Защита от пустого текста
            if (string.IsNullOrWhiteSpace(text))
            {
                Log.Warning("WordCounter: Получен пустой текст");
                return "Количество слов: 0";
            }

            try
            {
                // Исправлен перенос параметров (SA1116)
                var words = text.Split(
                    new[] { ' ', '\t', '\n', '\r', '.', ',', '!', '?', ';', ':' },
                    StringSplitOptions.RemoveEmptyEntries);

                Log.Debug("WordCounter: Подсчитано слов - {Count}", words.Length);
                return $"Количество слов: {words.Length}";
            }
            catch (ArgumentException ex)
            {
                // Убрали Log.Error (S2139) и добавили обертку
                throw new InvalidOperationException("Некорректный аргумент в WordCounter", ex);
            }
            catch (Exception ex)
            {
                // Убрали Log.Error (S2139) и добавили обертку
                throw new InvalidOperationException("Непредвиденная ошибка в WordCounter", ex);
            }
        }
    }
}