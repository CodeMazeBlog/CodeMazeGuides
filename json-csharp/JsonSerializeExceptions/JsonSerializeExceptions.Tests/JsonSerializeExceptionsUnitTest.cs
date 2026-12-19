using System.Text.Json;
using System.Text.Json.Serialization;
using System;
using Xunit;

namespace JsonSerializeExceptions.Tests;

public class JsonSerializeExceptionsUnitTest
{
    [Fact]
    public void GivenException_WhenSerializedByJsonSerializer_ThenFails()
    {
        try
        {
            throw new InvalidOperationException("Bad operation");
        }
        catch(Exception ex)
        {
            Assert.ThrowsAny<NotSupportedException>(() => JsonSerializer.Serialize(ex));
        }
    }

    [Fact]
    public void GivenException_WhenSerializedBySimpleExceptionConverter_ThenProvidesBasicDetails()
    {
        try
        {
            var innerException = new InvalidOperationException("Bad operation");

            throw new CustomException("Custom error", "Try later", innerException);
        }
        catch (Exception ex)
        {
            JsonSerializerOptions options = new(JsonSerializerOptions.Default);
            options.Converters.Add(new SimpleExceptionConverter());

            var json = JsonSerializer.Serialize(ex, options);

            Assert.NotEmpty(json);
        }
    }

    [Fact]
    public void GivenException_WhenSerializedByDetailExceptionConverter_ThenProvidesFullDetails()
    {
        try
        {
            var innerException = new InvalidOperationException("Bad operation");

            throw new CustomException("Custom error", "Try later", innerException);
        }
        catch (Exception ex)
        {
            JsonSerializerOptions options = new(JsonSerializerOptions.Default);
            options.Converters.Add(new DetailExceptionConverter());

            var json = JsonSerializer.Serialize(ex, options);

            Assert.NotEmpty(json);
        }
    }

    [Fact]
    public void GivenException_WhenTransformedToAnonymousObject_ThenCanBeSerialized()
    {
        try
        {
            throw new InvalidOperationException("Bad operation");
        }
        catch (Exception ex)
        {
            var interimObject = new
            {
                ex.Message,
                ex.StackTrace,
            };

            var json = JsonSerializer.Serialize(interimObject);

            Assert.NotEmpty(json);
        }
    }

    [Fact]
    public void GivenException_WhenTransformedToWrapperObject_ThenCanBeSerialized()
    {
        try
        {
            var innerException = new InvalidOperationException("Bad operation");

            throw new CustomException("Custom error", "Try later", innerException);
        }
        catch (Exception ex)
        {
            var interimObject = new ExceptionObject(ex);

            var json = JsonSerializer.Serialize(interimObject);

            Assert.NotEmpty(json);
        }
    }

    [Fact]
    public void GivenExceptionThatWasNeverThrown_WhenSerializedByJsonSerializer_ThenSucceeds()
    {
        var exception = new InvalidOperationException("Bad operation");

        var json = JsonSerializer.Serialize(exception);

        Assert.Contains("\"TargetSite\":null", json);
    }

    [Fact]
    public void GivenDerivedExceptionVariable_WhenSerializedBySimpleExceptionConverter_ThenConverterIsUsed()
    {
        try
        {
            throw new CustomException("Custom error", "Try later");
        }
        catch (CustomException ex)
        {
            JsonSerializerOptions options = new(JsonSerializerOptions.Default);
            options.Converters.Add(new SimpleExceptionConverter());

            var json = JsonSerializer.Serialize(ex, options);

            Assert.Equal("{\"Error\":\"Custom error\",\"Type\":\"CustomException\"}", json);
        }
    }

    [Fact]
    public void GivenExceptionClassWithJsonConverterAttribute_WhenSerialized_ThenConverterIsUsed()
    {
        try
        {
            throw new AttributedException("Attributed error");
        }
        catch (AttributedException ex)
        {
            var json = JsonSerializer.Serialize(ex);

            Assert.Equal("{\"Error\":\"Attributed error\",\"Type\":\"AttributedException\"}", json);
        }
    }

    [JsonConverter(typeof(SimpleExceptionConverter))]
    public class AttributedException(string message) : Exception(message);
}