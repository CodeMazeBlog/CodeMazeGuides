using CompanyEmployees.Client.Services;

namespace CompanyEmployees.Client.Tests;

public sealed class ClientServiceTests : IDisposable
{
    private readonly InMemoryApi _api = new();

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task WhenGettingCompanies_ThenBothSeededCompaniesArePrinted()
    {
        var output = await InMemoryApi.CaptureOutput(new HttpClientCrudService().GetCompanies);

        Assert.Equal(
            ["Admin_Solutions Ltd, 312 Forest Avenue, BF 923 USA",
             "IT_Solutions Ltd, 583 Wall Dr. Gwynn Oak, MD 21207 USA"], output);
    }

    [Fact]
    public async Task WhenAskingForXml_ThenXmlIsReturnedAndDeserialized()
    {
        var output = await InMemoryApi.CaptureOutput(new HttpClientCrudService().GetCompaniesWithXMLHeader);

        Assert.Equal(
            ["text/xml; charset=utf-8",
             "Admin_Solutions Ltd, 312 Forest Avenue, BF 923 USA",
             "IT_Solutions Ltd, 583 Wall Dr. Gwynn Oak, MD 21207 USA"], output);
    }

    [Fact]
    public async Task WhenUsingShortcutMethods_ThenCompanyIsCreatedUpdatedAndDeleted()
    {
        var service = new HttpClientCrudService();

        var output = await InMemoryApi.CaptureOutput(async () =>
        {
            var companyId = await service.CreateCompany();
            await service.UpdateCompany(companyId);
            await service.GetCompanies();
            await service.DeleteCompany(companyId);
            await service.GetCompanies();
        });

        Assert.Equal(
            ["201 Created: Eagle IT Ltd., Eagle IT Street 289 USA",
             "204 NoContent",
             "Admin_Solutions Ltd, 312 Forest Avenue, BF 923 USA",
             "Eagle IT Ltd., Eagle IT Street 289 Updated USA",
             "IT_Solutions Ltd, 583 Wall Dr. Gwynn Oak, MD 21207 USA",
             "204 NoContent",
             "Admin_Solutions Ltd, 312 Forest Avenue, BF 923 USA",
             "IT_Solutions Ltd, 583 Wall Dr. Gwynn Oak, MD 21207 USA"], output);
    }

    [Fact]
    public async Task WhenUsingHttpRequestMessage_ThenCompanyIsCreatedUpdatedAndDeleted()
    {
        var service = new HttpClientCrudService();

        var output = await InMemoryApi.CaptureOutput(async () =>
        {
            var companyId = await service.CreateCompanyWithHttpRequestMessage();
            await service.UpdateCompanyWithHttpRequestMessage(companyId);
            await service.GetCompanies();
            await service.DeleteCompanyWithHttpRequestMessage(companyId);
            await service.GetCompanies();
        });

        Assert.Equal(
            ["201 Created: Hawk IT Ltd., Hawk IT Street 365 USA",
             "204 NoContent",
             "Admin_Solutions Ltd, 312 Forest Avenue, BF 923 USA",
             "Hawk IT Ltd., Hawk IT Street 365 Updated USA",
             "IT_Solutions Ltd, 583 Wall Dr. Gwynn Oak, MD 21207 USA",
             "204 NoContent",
             "Admin_Solutions Ltd, 312 Forest Avenue, BF 923 USA",
             "IT_Solutions Ltd, 583 Wall Dr. Gwynn Oak, MD 21207 USA"], output);
    }

    [Fact]
    public async Task WhenPatchingWithReplaceAndRemove_ThenNameChangesAndAgeIsReset()
    {
        var service = new HttpClientPatchService();

        var output = await InMemoryApi.CaptureOutput(async () =>
        {
            await service.PatchEmployee();
            await service.GetEmployee();
        });

        Assert.Equal(["204 NoContent", "Sam Raiden Updated, 0, Software developer"], output);
    }

    [Fact]
    public async Task WhenPatchingWithReplaceAndAdd_ThenNameAndAgeAreSet()
    {
        var service = new HttpClientPatchService();

        var output = await InMemoryApi.CaptureOutput(async () =>
        {
            await service.PatchEmployeeWithHttpRequestMessage();
            await service.GetEmployee();
        });

        Assert.Equal(["204 NoContent", "Sam Raiden, 28, Software developer"], output);
    }

    [Fact]
    public async Task WhenCompanyDoesNotExist_ThenFriendlyMessageIsPrinted()
    {
        var output = await InMemoryApi.CaptureOutput(new HttpClientCrudService().GetNonExistentCompany);

        Assert.Equal(["The company you are searching for couldn't be found."], output);
    }

    [Fact]
    public async Task WhenTokenIsCanceledAfterTwoSeconds_ThenSlowRequestIsCanceled()
    {
        using var service = new HttpClientCancellationService();

        var output = await InMemoryApi.CaptureOutput(service.Execute);

        Assert.Contains("canceled", Assert.Single(output));
    }
}
