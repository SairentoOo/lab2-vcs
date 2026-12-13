// <copyright file="ITextAnalyzer.cs" company="Laba1_PO">
// Copyright (c) Laba1_PO. All rights reserved.
// </copyright>

namespace Laba1_PO.Analyzers
{
    /// <summary>
    /// Интерфейс для всех анализаторов текста.
    /// </summary>
    public interface ITextAnalyzer
    {
        /// <summary>
        /// Gets Получает имя анализатора (например, "Подсчёт слов").
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Выполняет анализ переданного текста.
        /// </summary>
        /// <param name="text">Текст для анализа.</param>
        /// <returns>Результат анализа в виде строки.</returns>
        string Analyze(string text);
    }
}