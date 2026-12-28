using System.Linq;
using NUnit.Framework;

using SupportApp;

namespace SupportTests
{
    //TODO: В модульных тестах не надо ставить XML комментарии, т.к. его части отдельно не вызываются, комментарии ставятся только к общим вызываемым частям (константам, например). Для самих тестов достаточно TestName.
    public class SupportParametersTests
    {
        [Test]
        public void DefaultContainsSpecifiedDimensions()
        {
            var parameters = SupportParameters.Default();

            Assert.Multiple(() =>
            {
                Assert.That(parameters.SupportLength, Is.EqualTo(80));
                Assert.That(parameters.SupportWidth, Is.EqualTo(60));
                Assert.That(parameters.SupportHeight, Is.EqualTo(120));
                Assert.That(parameters.GrooveLength, Is.EqualTo(40));
                Assert.That(parameters.GrooveHeight, Is.EqualTo(50));
                Assert.That(parameters.GrooveDepth, Is.EqualTo(30));
                Assert.That(parameters.ThroughSlot, Is.False);
            });
        }

        [Test]
        public void DefaultParametersAreValid()
        {
            var parameters = SupportParameters.Default();

            Assert.That(parameters.Validate(), Is.Empty);
        }

        [TestCase(60, 50, 100, 20, 20, 20)]
        [TestCase(150, 100, 300, 100, 80, 80)]
        public void BoundaryParametersAreValid(
            double supportLength,
            double supportWidth,
            double supportHeight,
            double grooveLength,
            double grooveHeight,
            double grooveDepth)
        {
            var parameters = new SupportParameters
            {
                SupportLength = supportLength,
                SupportWidth = supportWidth,
                SupportHeight = supportHeight,
                GrooveLength = grooveLength,
                GrooveHeight = grooveHeight,
                GrooveDepth = grooveDepth
            };

            Assert.That(parameters.Validate(), Is.Empty);
        }

        [TestCase(59.9)]
        [TestCase(150.1)]
        public void LengthOutOfRangeIsReported(double supportLength)
        {
            var parameters = new SupportParameters { SupportLength =
                supportLength };

            Assert.That(parameters.Validate().Any(
                e => e.Parameter == SupportParameterId.SupportLength), Is.True);
        }

        [TestCase(49.9)]
        [TestCase(100.1)]
        public void WidthOutOfRangeIsReported(double supportWidth)
        {
            var parameters = new SupportParameters { SupportWidth =
                supportWidth };

            Assert.That(parameters.Validate().Any(
                e => e.Parameter == SupportParameterId.SupportWidth), Is.True);
        }

        [TestCase(99.9)]
        [TestCase(300.1)]
        public void HeightOutOfRangeIsReported(double supportHeight)
        {
            var parameters = new SupportParameters { SupportHeight =
                supportHeight };

            Assert.That(parameters.Validate().Any(
                e => e.Parameter == SupportParameterId.SupportHeight), Is.True);
        }

        [TestCase(19.9)]
        [TestCase(100.1)]
        public void GrooveLengthOutOfRangeIsReported(double grooveLength)
        {
            var parameters = new SupportParameters { GrooveLength =
                grooveLength };

            Assert.That(parameters.Validate().Any(
                e => e.Parameter == SupportParameterId.GrooveLength), Is.True);
        }

        [TestCase(19.9)]
        [TestCase(80.1)]
        public void GrooveHeightOutOfRangeIsReported(double grooveHeight)
        {
            var parameters = new SupportParameters { GrooveHeight =
                grooveHeight };

            Assert.That(parameters.Validate().Any(
                e => e.Parameter == SupportParameterId.GrooveHeight), Is.True);
        }

        [TestCase(19.9)]
        [TestCase(80.1)]
        public void GrooveDepthOutOfRangeIsReported(double grooveDepth)
        {
            var parameters = new SupportParameters { GrooveDepth =
                grooveDepth };

            Assert.That(parameters.Validate().Any(
                e => e.Parameter == SupportParameterId.GrooveDepth), Is.True);
        }

        [Test]
        public void GrooveLengthExceedsLimitIsReportedWithHints()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 80,
                GrooveLength = 70
            };

            var errors = parameters.Validate();
            var error = errors.Where(
                e => e.Parameter == SupportParameterId.GrooveLength).Single();

            Assert.That(error.Message, Does.Contain("60"));
            Assert.That(error.Message, Does.Contain("90"));
        }

        [Test]
        public void GrooveLengthEqualToLimitIsValid()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 80,
                GrooveLength = 60
            };

            Assert.That(parameters.Validate().Any(
                e => e.Parameter == SupportParameterId.GrooveLength), Is.False);
        }

        [Test]
        public void GrooveHeightExceedsLimitIsReported()
        {
            var parameters = new SupportParameters
            {
                SupportHeight = 100,
                GrooveHeight = 61
            };

            Assert.That(parameters.Validate().Any(
                e => e.Parameter == SupportParameterId.GrooveHeight), Is.True);
        }

        [Test]
        public void GrooveDepthExceedsLimitIsReported()
        {
            var parameters = new SupportParameters
            {
                SupportWidth = 50,
                GrooveDepth = 41
            };

            Assert.That(parameters.Validate().Any(
                e => e.Parameter == SupportParameterId.GrooveDepth), Is.True);
        }

        [Test]
        public void TechAssignmentExampleIsValid()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 80,
                SupportWidth = 50,
                SupportHeight = 100,
                GrooveLength = 60,
                GrooveHeight = 50,
                GrooveDepth = 40
            };

            Assert.That(parameters.Validate(), Is.Empty);
        }

        [Test]
        public void TechAssignmentExampleWithGrooveLength70IsInvalid()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 80,
                SupportWidth = 50,
                SupportHeight = 100,
                GrooveLength = 70,
                GrooveHeight = 50,
                GrooveDepth = 40
            };

            Assert.That(parameters.Validate(), Is.Not.Empty);
        }

        [Test]
        public void DefaultParametersAreNotThroughSlot()
        {
            Assert.That(SupportParameters.Default().ThroughSlot, Is.False);
        }

        [Test]
        public void ThroughSlotIgnoresDepthValidation()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 80,
                SupportWidth = 50,
                SupportHeight = 100,
                GrooveLength = 60,
                GrooveHeight = 50,
                GrooveDepth = 80,
                ThroughSlot = true
            };

            Assert.That(parameters.Validate(), Is.Empty);
        }

        [TestCase(79.9)]
        [TestCase(80.1)]
        public void ThroughSlotAnyDepthValueIsValid(double grooveDepth)
        {
            var parameters = new SupportParameters
            {
                SupportWidth = 60,
                GrooveDepth = grooveDepth,
                ThroughSlot = true
            };

            Assert.That(parameters.Validate().Any(
                e => e.Parameter == SupportParameterId.GrooveDepth), Is.False);
        }

        [Test]
        public void ThroughSlotStillValidatesGrooveLength()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 80,
                GrooveLength = 70,
                ThroughSlot = true
            };

            Assert.That(parameters.Validate().Any(
                e => e.Parameter == SupportParameterId.GrooveLength), Is.True);
        }

        [Test]
        public void ThroughSlotStillValidatesGrooveHeight()
        {
            var parameters = new SupportParameters
            {
                SupportHeight = 100,
                GrooveHeight = 61,
                ThroughSlot = true
            };

            Assert.That(parameters.Validate().Any(
                e => e.Parameter == SupportParameterId.GrooveHeight), Is.True);
        }

        [Test]
        public void ValidationErrorContainsParameterAndMessage()
        {
            var parameters = new SupportParameters { SupportLength = 10 };

            var error = parameters.Validate().Single();

            Assert.That(error.Parameter, Is.EqualTo(SupportParameterId.SupportLength));
            Assert.That(error.Message, Does.Contain("длины опоры L"));
        }

        [Test]
        public void ValidateReportsMultipleParameterErrors()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 40,
                SupportWidth = 40,
                SupportHeight = 120
            };

            var errors = parameters.Validate();

            Assert.That(errors.Count, Is.EqualTo(2));
            Assert.That(errors.Any(e => e.Parameter == SupportParameterId.SupportLength &&
                e.Message.Contains("длины опоры L")), Is.True);
            Assert.That(errors.Any(e => e.Parameter == SupportParameterId.SupportWidth &&
                e.Message.Contains("ширины опоры W")), Is.True);
        }

        [Test]
        public void ValidateDependencyErrorExplainsCorrections()
        {
            var parameters = new SupportParameters { SupportLength = 80,
                GrooveLength = 70 };

            var error = parameters.Validate().Single();

            Assert.That(error.Parameter, Is.EqualTo(SupportParameterId.GrooveLength));
            Assert.That(error.Message, Does.Contain("Уменьшите d или увеличьте L"));
        }

        [Test]
        public void ValidateAvoidsDuplicateErrorForInvalidParameters()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 50,
                GrooveLength = 120
            };

            var errors = parameters.Validate();

            Assert.That(errors.Count, Is.EqualTo(2));
            Assert.That(errors.Any(e => e.Parameter == SupportParameterId.SupportLength), Is.True);
            Assert.That(errors.Any(e => e.Parameter == SupportParameterId.GrooveLength), Is.True);
        }

        [Test]
        public void GrooveHeightEqualToLimitIsValid()
        {
            var parameters = new SupportParameters
            {
                SupportHeight = 100,
                GrooveHeight = 60
            };

            Assert.That(parameters.Validate().Any(
                error => error.Parameter == SupportParameterId.GrooveHeight),
                Is.False);
        }

        [Test]
        public void GrooveDepthEqualToLimitIsValid()
        {
            var parameters = new SupportParameters
            {
                SupportWidth = 50,
                GrooveDepth = 40
            };

            Assert.That(parameters.Validate().Any(
                error => error.Parameter == SupportParameterId.GrooveDepth),
                Is.False);
        }

        [Test]
        public void InvalidWidthDoesNotAddDepthDependencyError()
        {
            var parameters = new SupportParameters
            {
                SupportWidth = 40,
                GrooveDepth = 80
            };

            var errors = parameters.Validate();

            Assert.That(errors.Count, Is.EqualTo(1));
            Assert.That(errors[0].Parameter,
                Is.EqualTo(SupportParameterId.SupportWidth));
        }

        [Test]
        public void InvalidHeightDoesNotAddHeightDependencyError()
        {
            var parameters = new SupportParameters
            {
                SupportHeight = 90,
                GrooveHeight = 80
            };

            var errors = parameters.Validate();

            Assert.That(errors.Count, Is.EqualTo(1));
            Assert.That(errors[0].Parameter,
                Is.EqualTo(SupportParameterId.SupportHeight));
        }

        [TestCase(59.9, "длины опоры L")]
        [TestCase(150.1, "длины опоры L")]
        public void InvalidLengthMessageContainsDisplayName(
            double length, string expectedName)
        {
            var parameters = new SupportParameters { SupportLength = length };

            var error = parameters.Validate().Single(
                item => item.Parameter == SupportParameterId.SupportLength);

            Assert.That(error.Message, Does.Contain(expectedName));
        }

        [Test]
        public void InvalidWidthMessageContainsDisplayName()
        {
            var parameters = new SupportParameters { SupportWidth = 49.9 };

            var error = parameters.Validate().Single(
                item => item.Parameter == SupportParameterId.SupportWidth);

            Assert.That(error.Message, Does.Contain("ширины опоры W"));
        }

        [Test]
        public void InvalidHeightMessageContainsDisplayName()
        {
            var parameters = new SupportParameters { SupportHeight = 99.9 };

            var error = parameters.Validate().Single(
                item => item.Parameter == SupportParameterId.SupportHeight);

            Assert.That(error.Message, Does.Contain("высоты опоры H"));
        }

        [Test]
        public void InvalidGrooveLengthMessageContainsDisplayName()
        {
            var parameters = new SupportParameters { GrooveLength = 19.9 };

            var error = parameters.Validate().Single(
                item => item.Parameter == SupportParameterId.GrooveLength);

            Assert.That(error.Message, Does.Contain("длины паза d"));
        }

        [Test]
        public void InvalidGrooveHeightMessageContainsDisplayName()
        {
            var parameters = new SupportParameters { GrooveHeight = 19.9 };

            var error = parameters.Validate().Single(
                item => item.Parameter == SupportParameterId.GrooveHeight);

            Assert.That(error.Message, Does.Contain("высоты паза h"));
        }

        [Test]
        public void InvalidGrooveDepthMessageContainsDisplayName()
        {
            var parameters = new SupportParameters { GrooveDepth = 19.9 };

            var error = parameters.Validate().Single(
                item => item.Parameter == SupportParameterId.GrooveDepth);

            Assert.That(error.Message, Does.Contain("глубины паза p"));
        }

    }
}
