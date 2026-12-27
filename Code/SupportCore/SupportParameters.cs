using System.Collections.Generic;

namespace SupportApp
{
    /// <summary>
    /// Параметры опоры с пазом и правила их проверки.
    /// Ограничения диапазонов и зависимости между параметрами,
    /// заданные в п. 3.1.1 ТЗ, собраны в методе <see cref="Validate"/>.
    /// </summary>
    public class SupportParameters
    {
        /// <summary>Минимальный отступ от торцов паза
        /// до боковых граней опоры, мм (M1).</summary>
        public const double GrooveEndMargin = 10;

        /// <summary>Минимальный отступ от паза
        /// до верхней и нижней граней опоры, мм (M2).</summary>
        public const double GrooveVerticalMargin = 20;

        /// <summary>Минимальная остаточная стенка за пазом,
        /// мм (M3).</summary>
        public const double GrooveBackMargin = 10;

        /// <summary>Длина опоры L, мм.</summary>
        public double SupportLength { get; set; } = 80;

        /// <summary>Ширина опоры W, мм.</summary>
        public double SupportWidth { get; set; } = 60;

        /// <summary>Высота опоры H, мм.</summary>
        public double SupportHeight { get; set; } = 120;

        /// <summary>Длина паза d, мм.</summary>
        public double GrooveLength { get; set; } = 40;

        /// <summary>Высота паза h, мм.</summary>
        public double GrooveHeight { get; set; } = 50;

        /// <summary>Глубина паза p, мм.</summary>
        public double GrooveDepth { get; set; } = 30;

        /// <summary>Признак сквозного паза:
        /// паз вырезается на всю ширину W.</summary>
        public bool ThroughSlot { get; set; }

        /// <summary>Возвращает допустимый диапазон длины опоры в миллиметрах.</summary>
        public static (double Min, double Max) SupportLengthRange =>
            (60, 150);

        /// <summary>Возвращает допустимый диапазон ширины опоры в миллиметрах.</summary>
        public static (double Min, double Max) SupportWidthRange =>
            (50, 100);

        /// <summary>Возвращает допустимый диапазон высоты опоры в миллиметрах.</summary>
        public static (double Min, double Max) SupportHeightRange =>
            (100, 300);

        /// <summary>Возвращает допустимый диапазон длины паза в миллиметрах.</summary>
        public static (double Min, double Max) GrooveLengthRange =>
            (20, 100);

        /// <summary>Возвращает допустимый диапазон высоты паза в миллиметрах.</summary>
        public static (double Min, double Max) GrooveHeightRange =>
            (20, 80);

        /// <summary>Возвращает допустимый диапазон глубины паза в миллиметрах.</summary>
        public static (double Min, double Max) GrooveDepthRange =>
            (20, 80);

        /// <summary>Создаёт параметры со значениями по умолчанию.</summary>
        /// <returns>Новый объект с исходными значениями параметров.</returns>
        public static SupportParameters Default() => new SupportParameters();

        /// <summary>
        /// Проверяет диапазоны параметров и зависимости между ними.
        /// Возвращает список ошибок; каждая ошибка привязана к параметру
        /// через <see cref="ValidationError.Parameter"/>.
        /// </summary>
        /// <returns>Список обнаруженных ошибок; пустой список означает отсутствие ошибок.</returns>
        public IReadOnlyList<ValidationError> Validate()
        {
            var errors = new List<ValidationError>();

            CheckRange(errors, SupportParameterId.SupportLength,
                SupportLength, SupportLengthRange, "длины опоры L");
            CheckRange(errors, SupportParameterId.SupportWidth,
                SupportWidth, SupportWidthRange, "ширины опоры W");
            CheckRange(errors, SupportParameterId.SupportHeight,
                SupportHeight, SupportHeightRange, "высоты опоры H");
            CheckRange(errors, SupportParameterId.GrooveLength,
                GrooveLength, GrooveLengthRange, "длины паза d");
            CheckRange(errors, SupportParameterId.GrooveHeight,
                GrooveHeight, GrooveHeightRange, "высоты паза h");

            if (!ThroughSlot)
            {
                CheckRange(errors, SupportParameterId.GrooveDepth,
                    GrooveDepth, GrooveDepthRange, "глубины паза p");
            }

            // Зависимости параметров (п. 3.1.1 ТЗ):
            // d <= L - 2*M1; h <= H - 2*M2; p <= W - M3.
            if (!HasError(errors, SupportParameterId.SupportLength) &&
                !HasError(errors, SupportParameterId.GrooveLength) &&
                GrooveLength > SupportLength - 2 * GrooveEndMargin)
            {
                errors.Add(new ValidationError(
                        SupportParameterId.GrooveLength,
                    "Длина паза d = " + GrooveLength.ToString("0.##") +
                    " мм не должна выходить за боковые грани опоры: " +
                    "d ≤ L − 2·M₁ = " +
                    (SupportLength - 2 * GrooveEndMargin).ToString("0.##") +
                    " мм. Уменьшите d или увеличьте L минимум до " +
                    (GrooveLength + 2 * GrooveEndMargin).ToString("0.##") +
                        " мм."));
            }

            if (!HasError(errors, SupportParameterId.SupportHeight) &&
                !HasError(errors, SupportParameterId.GrooveHeight) &&
                GrooveHeight > SupportHeight - 2 * GrooveVerticalMargin)
            {
                errors.Add(new ValidationError(
                        SupportParameterId.GrooveHeight,
                    "Высота паза h = " + GrooveHeight.ToString("0.##") +
                    " мм не должна выходить за верхнюю " +
                    "и нижнюю грани опоры: " +
                    "h ≤ H − 2·M₂ = " +
                    (SupportHeight - 2 *
                        GrooveVerticalMargin).ToString("0.##") +
                    " мм. Уменьшите h или увеличьте H минимум до " +
                    (GrooveHeight + 2 * GrooveVerticalMargin).ToString("0.##")
                        + " мм."));
            }

            if (!ThroughSlot &&
                !HasError(errors, SupportParameterId.SupportWidth) &&
                !HasError(errors, SupportParameterId.GrooveDepth) &&
                GrooveDepth > SupportWidth - GrooveBackMargin)
            {
                errors.Add(new ValidationError(SupportParameterId.GrooveDepth,
                    "Глубина паза p = " + GrooveDepth.ToString("0.##") +
                    " мм не должна выходить за заднюю грань опоры: " +
                    "p ≤ W − M₃ = " +
                    (SupportWidth - GrooveBackMargin).ToString("0.##") +
                    " мм. Уменьшите p или увеличьте W минимум до " +
                    (GrooveDepth + GrooveBackMargin).ToString("0.##") +
                        " мм."));
            }

            return errors;
        }

        /// <summary>Добавляет ошибку, если значение находится вне диапазона.</summary>
        /// <param name="errors">Список найденных ошибок.</param>
        /// <param name="parameter">Идентификатор проверяемого параметра.</param>
        /// <param name="value">Проверяемое значение в миллиметрах.</param>
        /// <param name="range">Допустимые границы значения.</param>
        /// <param name="displayName">Читаемое название параметра для сообщения.</param>
        private static void CheckRange(List<ValidationError> errors,
            SupportParameterId parameter, double value,
            (double Min, double Max) range, string displayName)
        {
            if (value < range.Min || value > range.Max)
            {
                errors.Add(new ValidationError(parameter,
                    "Значение " + displayName + " = " +
                    value.ToString("0.##") +
                    " мм выходит за допустимый диапазон [" +
                    range.Min.ToString("0.##") + "; "
                    + range.Max.ToString("0.##") + "] мм."));
            }
        }

        /// <summary>Проверяет, содержит ли список ошибку данного параметра.</summary>
        /// <param name="errors">Список найденных ошибок.</param>
        /// <param name="parameter">Идентификатор проверяемого параметра.</param>
        /// <returns>Признак наличия ошибки для данного параметра.</returns>
        private static bool HasError(List<ValidationError> errors,
            SupportParameterId parameter)
        {
            return errors.Exists(e => e.Parameter == parameter);
        }

    }
}
