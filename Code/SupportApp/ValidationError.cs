namespace SupportApp
{
    /// <summary>
    /// Ошибка валидации одного параметра.
    /// Содержит идентификатор параметра,
    /// по которому форма находит нужное поле ввода,
    /// и готовый текст сообщения.
    /// </summary>
    public class ValidationError
    {
        public SupportParameterId Parameter { get; }

        public string Message { get; }

        public ValidationError(SupportParameterId parameter, string message)
        {
            Parameter = parameter;
            Message = message;
        }
    }
}
