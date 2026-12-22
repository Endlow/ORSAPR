using System.Linq;
using Xunit;

using SupportApp;

namespace SupportTests
{
    public class SupportParametersTests
    {
        [Fact]
        public void DefaultParametersAreValid()
        {
            var parameters = SupportParameters.Default();

            Assert.Empty(parameters.Validate());
        }

        [Theory]
        [InlineData(60, 50, 100, 20, 20, 20)]
        [InlineData(150, 100, 300, 100, 80, 80)]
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

            Assert.Empty(parameters.Validate());
        }

        [Theory]
        [InlineData(59.9)]
        [InlineData(150.1)]
        public void LengthOutOfRangeIsReported(double supportLength)
        {
            var parameters = new SupportParameters { SupportLength =
                supportLength };

            Assert.Contains(parameters.Validate(),
                e => e.Parameter == SupportParameterId.SupportLength);
        }

        [Theory]
        [InlineData(49.9)]
        [InlineData(100.1)]
        public void WidthOutOfRangeIsReported(double supportWidth)
        {
            var parameters = new SupportParameters { SupportWidth =
                supportWidth };

            Assert.Contains(parameters.Validate(),
                e => e.Parameter == SupportParameterId.SupportWidth);
        }

        [Theory]
        [InlineData(99.9)]
        [InlineData(300.1)]
        public void HeightOutOfRangeIsReported(double supportHeight)
        {
            var parameters = new SupportParameters { SupportHeight =
                supportHeight };

            Assert.Contains(parameters.Validate(),
                e => e.Parameter == SupportParameterId.SupportHeight);
        }

        [Theory]
        [InlineData(19.9)]
        [InlineData(100.1)]
        public void GrooveLengthOutOfRangeIsReported(double grooveLength)
        {
            var parameters = new SupportParameters { GrooveLength =
                grooveLength };

            Assert.Contains(parameters.Validate(),
                e => e.Parameter == SupportParameterId.GrooveLength);
        }

        [Theory]
        [InlineData(19.9)]
        [InlineData(80.1)]
        public void GrooveHeightOutOfRangeIsReported(double grooveHeight)
        {
            var parameters = new SupportParameters { GrooveHeight =
                grooveHeight };

            Assert.Contains(parameters.Validate(),
                e => e.Parameter == SupportParameterId.GrooveHeight);
        }

        [Theory]
        [InlineData(19.9)]
        [InlineData(80.1)]
        public void GrooveDepthOutOfRangeIsReported(double grooveDepth)
        {
            var parameters = new SupportParameters { GrooveDepth =
                grooveDepth };

            Assert.Contains(parameters.Validate(),
                e => e.Parameter == SupportParameterId.GrooveDepth);
        }

        [Fact]
        public void GrooveLengthExceedsLimitIsReportedWithHints()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 80,
                GrooveLength = 70
            };

            var errors = parameters.Validate();
            var error = Assert.Single(errors.Where(
                e => e.Parameter == SupportParameterId.GrooveLength));

            Assert.Contains("60", error.Message);
            Assert.Contains("90", error.Message);
        }

        [Fact]
        public void GrooveLengthEqualToLimitIsValid()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 80,
                GrooveLength = 60
            };

            Assert.DoesNotContain(parameters.Validate(),
                e => e.Parameter == SupportParameterId.GrooveLength);
        }

        [Fact]
        public void GrooveHeightExceedsLimitIsReported()
        {
            var parameters = new SupportParameters
            {
                SupportHeight = 100,
                GrooveHeight = 61
            };

            Assert.Contains(parameters.Validate(),
                e => e.Parameter == SupportParameterId.GrooveHeight);
        }

        [Fact]
        public void GrooveDepthExceedsLimitIsReported()
        {
            var parameters = new SupportParameters
            {
                SupportWidth = 50,
                GrooveDepth = 41
            };

            Assert.Contains(parameters.Validate(),
                e => e.Parameter == SupportParameterId.GrooveDepth);
        }

        [Fact]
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

            Assert.Empty(parameters.Validate());
        }

        [Fact]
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

            Assert.NotEmpty(parameters.Validate());
        }

        [Fact]
        public void DefaultParametersAreNotThroughSlot()
        {
            Assert.False(SupportParameters.Default().ThroughSlot);
        }

        [Fact]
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

            Assert.Empty(parameters.Validate());
        }

        [Theory]
        [InlineData(79.9)]
        [InlineData(80.1)]
        public void ThroughSlotAnyDepthValueIsValid(double grooveDepth)
        {
            var parameters = new SupportParameters
            {
                SupportWidth = 60,
                GrooveDepth = grooveDepth,
                ThroughSlot = true
            };

            Assert.DoesNotContain(parameters.Validate(),
                e => e.Parameter == SupportParameterId.GrooveDepth);
        }

        [Fact]
        public void ThroughSlotStillValidatesGrooveLength()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 80,
                GrooveLength = 70,
                ThroughSlot = true
            };

            Assert.Contains(parameters.Validate(),
                e => e.Parameter == SupportParameterId.GrooveLength);
        }

        [Fact]
        public void ThroughSlotStillValidatesGrooveHeight()
        {
            var parameters = new SupportParameters
            {
                SupportHeight = 100,
                GrooveHeight = 61,
                ThroughSlot = true
            };

            Assert.Contains(parameters.Validate(),
                e => e.Parameter == SupportParameterId.GrooveHeight);
        }

        [Fact]
        public void ValidationErrorContainsParameterAndMessage()
        {
            var parameters = new SupportParameters { SupportLength = 10 };

            var error = Assert.Single(parameters.Validate());

            Assert.Equal(SupportParameterId.SupportLength, error.Parameter);
            Assert.Contains("длины опоры L", error.Message);
        }

        [Fact]
        public void ValidateReportsMultipleParameterErrors()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 40,
                SupportWidth = 40,
                SupportHeight = 120
            };

            var errors = parameters.Validate();

            Assert.Equal(2, errors.Count);
            Assert.Contains(errors,
                e => e.Parameter == SupportParameterId.SupportLength &&
                e.Message.Contains("длины опоры L"));
            Assert.Contains(errors,
                e => e.Parameter == SupportParameterId.SupportWidth &&
                e.Message.Contains("ширины опоры W"));
        }

        [Fact]
        public void ValidateDependencyErrorExplainsCorrections()
        {
            var parameters = new SupportParameters { SupportLength = 80,
                GrooveLength = 70 };

            var error = Assert.Single(parameters.Validate());

            Assert.Equal(SupportParameterId.GrooveLength, error.Parameter);
            Assert.Contains("Уменьшите d или увеличьте L", error.Message);
        }

        [Fact]
        public void ValidateAvoidsDuplicateErrorForInvalidParameters()
        {
            var parameters = new SupportParameters
            {
                SupportLength = 50,
                GrooveLength = 120
            };

            var errors = parameters.Validate();

            Assert.Equal(2, errors.Count);
            Assert.Contains(errors,
                e => e.Parameter == SupportParameterId.SupportLength);
            Assert.Contains(errors,
                e => e.Parameter == SupportParameterId.GrooveLength);
        }
    }
}
