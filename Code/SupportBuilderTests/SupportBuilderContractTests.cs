using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

using SupportApp;

namespace SupportBuilderTests
{
    //TODO: В модульных тестах не надо ставить XML комментарии, т.к. его части отдельно не вызываются, комментарии ставятся только к общим вызываемым частям (константам, например). Для самих тестов достаточно TestName.
    public class SupportBuilderContractTests
    {
        [Test]
        public void PublicConstructorsDoNotAcceptSharedDependencies()
        {
            var builderConstructor =
                typeof(SupportBuilder).GetConstructors().Single();
            var wrapperConstructor =
                typeof(Kompas3DWrapper).GetConstructors().Single();

            Assert.That(builderConstructor.GetParameters(), Is.Empty);
            Assert.That(wrapperConstructor.GetParameters(), Is.Empty);
        }

        [Test]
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
                Assert.That(wrapperField, Is.Not.Null);
                Assert.That(launcherField, Is.Not.Null);
                var firstWrapper = wrapperField.GetValue(first);
                var secondWrapper = wrapperField.GetValue(second);

                Assert.That(firstWrapper, Is.Not.SameAs(secondWrapper));
                Assert.That(launcherField.GetValue(firstWrapper),
                    Is.Not.SameAs(launcherField.GetValue(secondWrapper)));
            }
        }

        [Test]
        public void BuildReturnsVoidAndSaveModelIsPrivate()
        {
            var build = typeof(SupportBuilder).GetMethod("Build",
                new[] { typeof(SupportParameters), typeof(string) });
            var save = typeof(SupportBuilder).GetMethod("SaveModel",
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.That(build, Is.Not.Null);
            Assert.That(build.ReturnType, Is.EqualTo(typeof(void)));
            Assert.That(save, Is.Not.Null);
            Assert.That(save.IsPrivate, Is.True);
            Assert.That(typeof(SupportBuilder).GetMethod("CloseModel"), Is.Not.Null);
        }

        [Test]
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
