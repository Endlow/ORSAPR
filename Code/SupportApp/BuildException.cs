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
        /// <summary>Представляет ошибку, возникшую при построении модели.</summary>
        /// <param name="message">Сообщение об ошибке.</param>
        public BuildException(string message) : base(message)
        {
        }

        /// <summary>Представляет ошибку, возникшую при построении модели.</summary>
        /// <param name="message">Сообщение об ошибке.</param>
        /// <param name="innerException">Исходное исключение.</param>
        public BuildException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
