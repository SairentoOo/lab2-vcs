// <copyright file="Program.cs" company="Laba1_PO">
// Copyright (c) Laba1_PO. All rights reserved.
// </copyright>

namespace Laba1_PO
{
    using System;
    using System.Windows.Forms;
    using Serilog; // Подключаем логгер

    /// <summary>
    /// Главный класс приложения, содержащий точку входа.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        internal static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Инициализируем логгер до запуска формы
            LoggerConfig.Initialize();
            Log.Information("Запуск приложения Laba1_PO");

            // Шаг 3: Обработка исключений
            try
            {
                Application.Run(new MainForm1());
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Критическая ошибка, приложение завершает работу");
                MessageBox.Show(
                    $"Критическая ошибка: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Закрываем логгер при выходе, чтобы все логи сохранились в файл
                Log.CloseAndFlush();
            }
        }
    }
}