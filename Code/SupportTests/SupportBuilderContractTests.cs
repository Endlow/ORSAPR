using System;
using System.Reflection;
using Xunit;

using SupportApp;

namespace SupportTests
{
    public class SupportBuilderContractTests
    {
        [Fact]
        public void PublicConstructorsDoNotAcceptSharedDependencies()
        {
            var builderConstructor =
                Assert.Single(typeof(SupportBuilder).GetConstructors());
            var wrapperConstructor =
                Assert.Single(typeof(Kompas3DWrapper).GetConstructors());

            Assert.Empty(builderConstructor.GetParameters());
            Assert.Empty(wrapperConstructor.GetParameters());
        }

        [Fact]
        public void BuildersCreateIndependentWrappersAndLaunchers()
        {
            using (var first = new SupportBuilder())
            using (var second = new SupportBuilder())
            {
                var wrapperField = typeof(SupportBuilder).GetField("_wrapper",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                var launcherField =
                    typeof(Kompas3DWrapper).GetField("_launcher",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.NotNull(wrapperField);
                Assert.NotNull(launcherField);
                var firstWrapper = wrapperField.GetValue(first);
                var secondWrapper = wrapperField.GetValue(second);

                Assert.NotSame(firstWrapper, secondWrapper);
                Assert.NotSame(launcherField.GetValue(firstWrapper),
                    launcherField.GetValue(secondWrapper));
            }
        }

        [Fact]
        public void BuildReturnsVoidAndSaveModelIsPrivate()
        {
            var build = typeof(SupportBuilder).GetMethod("Build",
                new[] { typeof(SupportParameters), typeof(string) });
            var save = typeof(SupportBuilder).GetMethod("SaveModel",
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.NotNull(build);
            Assert.Equal(typeof(void), build.ReturnType);
            Assert.NotNull(save);
            Assert.True(save.IsPrivate);
            Assert.NotNull(typeof(SupportBuilder).GetMethod("CloseModel"));
        }

        [Fact]
        public void BuildRejectsNullParametersAndEmptyPathBeforeConnecting()
        {
            using (var builder = new SupportBuilder())
            {
                Assert.Throws<ArgumentNullException>(() => builder.Build(null,
                    "test.m3d"));
                Assert.Throws<ArgumentException>(() =>
                    builder.Build(SupportParameters.Default(), "  "));
            }
        }
    }
}
