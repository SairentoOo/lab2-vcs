// <copyright file="LanguageDetector.cs" company="Laba1_PO">
// Copyright (c) Laba1_PO. All rights reserved.
// </copyright>

namespace Laba1_PO.Analyzers
{
    using System;
    using System.Linq;
    using Serilog; // Подключаем логгер

    /// <summary>
    /// Класс для определения языка текста.
    /// </summary>
    public class LanguageDetector : ITextAnalyzer
    {
        /// <summary>
        /// Gets Получает имя анализатора.
        /// </summary>
        public string Name
        {
            get { return "Определение языка"; }
        }

        /// <summary>
        /// Определяет язык текста (русский или английский).
        /// </summary>
        /// <param name="text">Входной текст.</param>
        /// <returns>Строка с результатом.</returns>
        public string Analyze(string text)
        {
            // Логируем начало
            Log.Information("LanguageDetector: Запуск анализа языка");

            // Защита от пустого текста, чтобы LINQ не выдал ошибку
            if (string.IsNullOrWhiteSpace(text))
            {
                Log.Warning("LanguageDetector: Получен пустой текст");
                return "Язык не определен (пустой текст)";
            }

            try
            {
                bool hasCyrillic = text.Any(c => c >= 'А' && c <= 'я');

                // Убираем тернарный оператор (исправляем ошибку S3358)
                string lang;
                if (hasCyrillic)
                {
                    lang = "русский";
                }
                else
                {
                    lang = "английский";
                }

                Log.Debug("LanguageDetector: Язык определен как {Lang}", lang);
                return "Язык текста: " + lang;
            }
            catch (ArgumentException ex)
            {
                // Убрали Log.Error (S2139) и добавили обертку
                throw new InvalidOperationException("Ошибка аргумента в LanguageDetector", ex);
            }
            catch (Exception ex)
            {
                // Убрали Log.Error (S2139) и добавили обертку
                throw new InvalidOperationException("Непредвиденная ошибка в LanguageDetector", ex);
            }
        }
    }
}