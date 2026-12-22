using System;

namespace SupportApp
{
    /// <summary>
    /// Исключение для ряда ошибок взаимодействия с КОМПАС-3D.
    /// Главное окно отображает его сообщение
    /// через общий обработчик исключений.
    /// </summary>
    public class BuildException : Exception
    {
        public BuildException(string message) : base(message)
        {
        }

        public BuildException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
