namespace SupportApp
{
    /// <summary>
    /// Ошибка валидации одного параметра.
    /// Содержит идентификатор параметра и готовый текст сообщения.
    /// </summary>
    public class ValidationError
    {
        /// <summary>Возвращает идентификатор параметра с ошибкой.</summary>
        public SupportParameterId Parameter { get; }

        /// <summary>Возвращает текст сообщения об ошибке.</summary>
        public string Message { get; }

        /// <summary>Создаёт сообщение об ошибке заданного параметра.</summary>
        /// <param name="parameter">Идентификатор проверяемого параметра.</param>
        /// <param name="message">Сообщение об ошибке.</param>
        public ValidationError(SupportParameterId parameter, string message)
        {
            Parameter = parameter;
            Message = message;
        }
    }
}
