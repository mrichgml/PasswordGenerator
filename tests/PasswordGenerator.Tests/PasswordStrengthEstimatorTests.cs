using PasswordGenerator.Core;

namespace PasswordGenerator.Tests;

[TestClass]
public class PasswordStrengthEstimatorTests
{
    [TestMethod]
    public void Estimate_EmptyPassword_IsVeryWeak()
    {
        var strength = PasswordStrengthEstimator.Estimate(string.Empty);
        Assert.AreEqual(PasswordStrengthLevel.VeryWeak, strength.Level);
        Assert.AreEqual(0, strength.EntropyBits);
    }

    [TestMethod]
    public void Estimate_ShortLowercase_IsWeak()
    {
        var strength = PasswordStrengthEstimator.Estimate("password");
#pragma warning disable MSTEST0037 // enums don't implement IComparable<T>
        Assert.IsTrue(strength.Level <= PasswordStrengthLevel.Fair,
            $"Expected level <= Fair, got {strength.Level}.");
#pragma warning restore MSTEST0037
    }

    [TestMethod]
    public void Estimate_LongMixed_IsVeryStrong()
    {
        var strength = PasswordStrengthEstimator.Estimate("ThisIs!A#Very-Long_PASSWORD#42!42!42");
#pragma warning disable MSTEST0037 // enums don't implement IComparable<T>
        Assert.IsTrue(strength.Level >= PasswordStrengthLevel.Strong,
            $"Expected level >= Strong, got {strength.Level}.");
#pragma warning restore MSTEST0037
        Assert.IsGreaterThanOrEqualTo(60d, strength.EntropyBits);
    }

    [TestMethod]
    public void Estimate_HasFriendlyLabel()
    {
        var strength = PasswordStrengthEstimator.Estimate("abc");
        Assert.IsFalse(string.IsNullOrWhiteSpace(strength.Label));
    }
}
