

namespace Laba1_PO
{
    using Serilog;

    /// <summary>
    /// Класс для настройки логирования в приложении.
    /// </summary>
    public static class LoggerConfig
    {
        /// <summary>
        /// Инициализирует логгер Serilog для вывода в консоль и файл.
        /// </summary>
        public static void Initialize()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day)
                .CreateLogger();
        }
    }
}