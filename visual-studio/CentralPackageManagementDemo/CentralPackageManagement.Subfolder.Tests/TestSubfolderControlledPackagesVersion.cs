using NUnit.Framework;
using ProjectInSubfolder;

namespace CentralPackageManagement.Subfolder.Tests;

[TestFixture]
public class TestSubfolderControlledPackagesVersion
{
    [Test]
    public void WhenCheckingCentrallyManagedPackageInSubfolder_ThenSubfolderVersionIsReturned()
    {
        Assert.That(SubfolderManagedDependencyPresenter.GetJsonVersion(), Does.StartWith("13.0.3."));
    }
}