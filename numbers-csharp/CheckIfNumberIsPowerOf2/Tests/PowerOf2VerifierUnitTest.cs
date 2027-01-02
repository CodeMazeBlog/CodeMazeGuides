using System.Numerics;
using CheckIfNumberIsPowerOf2;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests;

[TestClass]
public class PowerOf2VerifierUnitTest
{
    [TestMethod]
    [DynamicData(nameof(GetVerifierFunctions))]
    public void Given0_WhenCheckIfPowerOf2_ReturnFalse(Func<int, bool> verifier)
    {
        Assert.IsFalse(verifier(0));
    }

    [TestMethod]
    [DynamicData(nameof(GetVerifierFunctions))]
    public void GivenPowerOf2_WhenCheckIfPowerOf2_ReturnTrue(Func<int, bool> verifier)
    {
        Assert.IsTrue(verifier(1024));
    }

    [TestMethod]
    [DynamicData(nameof(GetVerifierFunctions))]
    public void GivenNonPowerOf2_WhenCheckIfPowerOf2_ReturnFalse(Func<int, bool> verifier)
    {
        Assert.IsFalse(verifier(1000));
    }

    [TestMethod]
    [DynamicData(nameof(GetVerifierFunctions))]
    public void GivenMaxInt_WhenCheckIfPowerOf2_ReturnFalse(Func<int, bool> verifier)
    {
        Assert.IsFalse(verifier(int.MaxValue));
    }

    [TestMethod]
    [DynamicData(nameof(GetVerifierFunctions))]
    public void GivenMinInt_WhenCheckIfPowerOf2_ReturnFalse(Func<int, bool> verifier)
    {
        Assert.IsFalse(verifier(int.MinValue));
    }

    public static IEnumerable<object[]> GetVerifierFunctions()
    {
        yield return new object[] { (Func<int, bool>)(n => PowerOf2Verifier.CheckWithLog(n)) };
        yield return new object[] { (Func<int, bool>)PowerOf2Verifier.CheckWithBitMaskV1 };
        yield return new object[] { (Func<int, bool>)PowerOf2Verifier.CheckWithBitMaskV3 };
        yield return new object[] { (Func<int, bool>)PowerOf2Verifier.IsPow2 };
        yield return new object[] { (Func<int, bool>)BitOperations.IsPow2 };
    }

    [TestMethod]
    [DataRow(0UL, false)]
    [DataRow(1UL, true)]
    [DataRow(20UL, false)]
    [DataRow(9_223_372_036_854_775_808UL, true)]
    [DataRow(9_223_372_036_854_775_809UL, false)]
    public void GivenULong_WhenCheckIfPowerOf2WithBitMaskV2_ReturnExpected(ulong n, bool expected)
    {
        Assert.AreEqual(expected, PowerOf2Verifier.CheckWithBitMaskV2(n));
    }

    [TestMethod]
    public void GivenHugeNonPowerOf2_WhenCheckIfPowerOf2WithLog_ReturnTrue()
    {
        Assert.IsTrue(PowerOf2Verifier.CheckWithLog(4_611_686_018_427_387_905));
        Assert.IsFalse(BitOperations.IsPow2(4_611_686_018_427_387_905));
    }

    [TestMethod]
    [DataRow(0U, 0U)]
    [DataRow(1000U, 1024U)]
    [DataRow(1024U, 1024U)]
    [DataRow(2_147_483_649U, 0U)]
    public void GivenNumber_WhenRoundUpToPowerOf2_ReturnNextPower(uint n, uint expected)
    {
        Assert.AreEqual(expected, BitOperations.RoundUpToPowerOf2(n));
    }
}
