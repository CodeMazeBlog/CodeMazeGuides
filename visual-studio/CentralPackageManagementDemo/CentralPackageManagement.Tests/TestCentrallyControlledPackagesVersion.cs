using CentrallyManagedProject;
using NUnit.Framework;

namespace CentralPackageManagement.Tests;

[TestFixture]
public class TestCentrallyControlledPackagesVersion
{
    [Test]
    public void WhenCheckingCentrallyManagedPackage_ThenCentrallySetVersionIsReturned()
    {
        Assert.That(CentrallyManagedDependencyPresenter.GetJsonVersion(), Does.StartWith("13.0.4."));
    }

    [Test]
    public void WhenCheckingManagedPackageWithOverride_ThenOverriddenVersionIsReturned()
    {
        Assert.That(CentrallyManagedDependencyPresenter.GetSerilogVersion(), Does.StartWith("4.3.0."));
    }
}