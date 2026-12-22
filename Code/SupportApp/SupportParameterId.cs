namespace SupportApp
{
    /// <summary>
    /// Идентификатор параметра опоры. Используется для привязки ошибки
    /// валидации к конкретному полю ввода
    /// в <see cref="SupportParametersControl"/>.
    /// </summary>
    public enum SupportParameterId
    {
        SupportLength,
        SupportWidth,
        SupportHeight,
        GrooveLength,
        GrooveHeight,
        GrooveDepth
    }
}
