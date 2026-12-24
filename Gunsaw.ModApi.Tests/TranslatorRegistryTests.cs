using System;
using System.Diagnostics.CodeAnalysis;
using Gunsaw.ModApi.Runtime;
using Xunit;

namespace Gunsaw.ModApi.Tests;

[ExcludeFromCodeCoverage]
public sealed class TranslatorRegistryTests
{
    [Fact]
    public void TranslatorsRunInRegistrationOrder()
    {
        TranslatorRegistry registry = new TranslatorRegistry();
        registry.Register("first", value => value + " A");
        registry.Register("second", value => value + " B");

        Assert.Equal("text A B", registry.Translate("text"));
    }

    [Fact]
    public void DisposingRegistrationRemovesTranslatorAndIsIdempotent()
    {
        TranslatorRegistry registry = new TranslatorRegistry();
        IDisposable registration = registry.Register("append", value => value + "!");

        registration.Dispose();
        registration.Dispose();

        Assert.Equal("text", registry.Translate("text"));
    }

    [Fact]
    public void DuplicateAndInvalidRegistrationsAreRejected()
    {
        TranslatorRegistry registry = new TranslatorRegistry();
        registry.Register("same", value => value);

        Assert.Throws<InvalidOperationException>(() => registry.Register("same", value => value));
        Assert.Throws<ArgumentException>(() => registry.Register(" ", value => value));
        Assert.Throws<ArgumentNullException>(() => registry.Register("null", null));
    }

    [Fact]
    public void NullInputIsPassedThroughWithoutCallingTranslators()
    {
        TranslatorRegistry registry = new TranslatorRegistry();
        registry.Register("count", _ => throw new InvalidOperationException());

        Assert.Null(registry.Translate(null));
    }

    [Fact]
    public void NullTranslatorResultIsRejected()
    {
        TranslatorRegistry registry = new TranslatorRegistry();
        registry.Register("null-result", _ => null);

        Assert.Throws<InvalidOperationException>(() => registry.Translate("text"));
    }
}
