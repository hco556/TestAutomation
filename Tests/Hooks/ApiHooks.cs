using Reqnroll;
using ApiServices;
using Core.Utilities;
using Core.Reporting;

namespace Tests.Hooks;

[Binding]
public class ApiHooks
{
    private readonly ScenarioContext _scenarioContext;
    private ServiceFactory? _serviceFactory;

    public ApiHooks(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario("API", Order = 200)]
    public void BeforeApiScenario()
    {
        Logger.Info("Initializing API Service Factory");
        _serviceFactory = new ServiceFactory();
        _scenarioContext["ServiceFactory"] = _serviceFactory;
    }

    [AfterScenario("API", Order = 100)]
    public async Task AfterApiScenario()
    {
        if (_scenarioContext.TestError != null && _scenarioContext.ContainsKey("ApiClient"))
        {
            try
            {
                var apiClient = _scenarioContext["ApiClient"] as Core.API.ApiClient;
                if (apiClient != null)
                {
                    await ReportHelper.AttachApiDetailsOnFailureAsync(apiClient);
                }
            }
            catch (Exception ex)
            {
                Logger.Warning($"Failed to capture API details: {ex.Message}");
            }
        }

        if (_serviceFactory != null)
        {
            Logger.Info("Disposing API Service Factory");
            await _serviceFactory.DisposeAsync();
        }
    }
}