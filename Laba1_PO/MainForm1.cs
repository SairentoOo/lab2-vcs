// <copyright file="MainForm1.cs" company="Laba1_PO">
// Copyright (c) Laba1_PO. All rights reserved.
// </copyright>

namespace Laba1_PO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Windows.Forms;
    using Laba1_PO.Analyzers;
    using Laba1_PO.Services;
    using Serilog;

    /// <summary>
    /// Главная форма приложения для анализа текста.
    /// </summary>
    public partial class MainForm1 : Form
    {
        // Храним текущий список анализаторов и сервис.
        private readonly List<ITextAnalyzer> analyzers;
        private TextAnalysisService service;


#pragma warning disable SA1642 // Краткое описание конструктора должно начинаться со стандартного текста
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public MainForm1()
#pragma warning restore SA1642 // Краткое описание конструктора должно начинаться со стандартного текста
        {
            InitializeComponent();

            LoggerConfig.Initialize();
            Log.Information("Приложение запущено. Главная форма загружена.");

            // Инициализируем анализаторы прямо в конструкторе (тут readonly работает)
            this.analyzers = new List<ITextAnalyzer>
            {
                new WordCounter(),
                new SentimentAnalyzer(),
                new KeywordExtractor(),
            };

            // Передаем список в сервис
            this.service = new TextAnalysisService(this.analyzers);
        }

        /// <summary>
        /// Обработчик нажатия на кнопку "Анализировать".
        /// </summary>
        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            Log.Information("Пользователь нажал кнопку 'Анализировать'");
            this.lstResults.Items.Clear();

            string text = this.txtInput.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                Log.Warning("Попытка анализа пустого текста");
                MessageBox.Show(
                    "Введите текст для анализа.",
                    "Пустой ввод",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var results = this.service.AnalyzeText(text);
                foreach (var line in results)
                {
                    this.lstResults.Items.Add(line);
                }

                Log.Information("Анализ текста успешно завершен.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка при выполнении анализа текста");
                MessageBox.Show(
                    $"Произошла ошибка при анализе: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия на кнопку "Добавить LanguageDetector".
        /// </summary>
        private void btnAddLanguage_Click(object sender, EventArgs e)
        {
            Log.Information("Пользователь нажал кнопку 'Добавить LanguageDetector'");

            if (this.analyzers.Any(a => a is LanguageDetector))
            {
                Log.Warning("Попытка добавить LanguageDetector, но он уже добавлен.");
                MessageBox.Show(
                    "LanguageDetector уже добавлен.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // Так как analyzers readonly, мы не пересоздаем его, а просто добавляем элемент в существующий список
            this.analyzers.Add(new LanguageDetector());
            Log.Information("LanguageDetector успешно добавлен в список анализаторов.");

            // Пересобираем сервис с новым списком.
            this.service = new TextAnalysisService(this.analyzers);

            MessageBox.Show(
                "LanguageDetector добавлен.\n" +
                "TextAnalysisService НЕ изменялся — только передан новый список.",
                "Расширяемость",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.btnAnalyze_Click(sender, e);
        }
    }
}