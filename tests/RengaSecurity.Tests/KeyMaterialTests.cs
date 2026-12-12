using System;
using RengaSecurity.Core.Security;
using Xunit;

namespace RengaSecurity.Tests;

/// <summary>
/// Requirement: secret key material is loaded only from the environment and is
/// validated strictly - a 64-character hex string must be decoded as 32 bytes,
/// not misread as base64.
/// </summary>
public sealed class KeyMaterialTests
{
    private const string VarName = "RENGA_TEST_KEY_VAR";

    private static EnvSecretsProvider WithKey(string value)
    {
        Environment.SetEnvironmentVariable(VarName, value);
        return new EnvSecretsProvider();
    }

    [Fact]
    public void GetRequiredKey_HexString_DecodesTo32Bytes()
    {
        // 64 hex chars == 32 bytes. Base64 would wrongly yield 48 bytes.
        var hex = new string('a', 64);

        try
        {
            var key = WithKey(hex).GetRequiredKey(VarName);
            Assert.Equal(32, key.Length);
        }
        finally
        {
            Environment.SetEnvironmentVariable(VarName, null);
        }
    }

    [Fact]
    public void GetRequiredKey_Base64Of32Bytes_DecodesTo32Bytes()
    {
        var expected = new byte[32];
        for (var i = 0; i < expected.Length; i++)
        {
            expected[i] = (byte)(i + 1);
        }

        var base64 = Convert.ToBase64String(expected);

        try
        {
            var key = WithKey(base64).GetRequiredKey(VarName);
            Assert.Equal(expected, key);
        }
        finally
        {
            Environment.SetEnvironmentVariable(VarName, null);
        }
    }

    [Fact]
    public void GetRequiredKey_RawAscii32Bytes_DecodesTo32Bytes()
    {
        var raw = new string('k', 32);

        try
        {
            var key = WithKey(raw).GetRequiredKey(VarName);
            Assert.Equal(32, key.Length);
        }
        finally
        {
            Environment.SetEnvironmentVariable(VarName, null);
        }
    }

    [Fact]
    public void GetRequiredKey_WrongSizeInEveryEncoding_ThrowsSafeException()
    {
        try
        {
            Assert.Throws<SecureException>(() => WithKey("short").GetRequiredKey(VarName));
        }
        finally
        {
            Environment.SetEnvironmentVariable(VarName, null);
        }
    }
}
