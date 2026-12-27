namespace SupportApp
{
    /// <summary>
    /// Идентификатор параметра опоры. Используется для привязки ошибки
    /// валидации к конкретному параметру ввода.
    /// </summary>
    public enum SupportParameterId
    {
        /// <summary>Длина опоры L.</summary>
        SupportLength,
        /// <summary>Ширина опоры W.</summary>
        SupportWidth,
        /// <summary>Высота опоры H.</summary>
        SupportHeight,
        /// <summary>Длина паза d.</summary>
        GrooveLength,
        /// <summary>Высота паза h.</summary>
        GrooveHeight,
        /// <summary>Глубина паза p.</summary>
        GrooveDepth
    }
}
