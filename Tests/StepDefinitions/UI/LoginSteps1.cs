using Core.WebDriver;
using PageObjects;
using Reqnroll;

namespace Tests.StepDefinitions.UI
{
    [Binding]
    public class LoginSteps1
    {
        private readonly ScenarioContext _scenarioContext;
        private readonly PageFactory _pageFactory;

        public LoginSteps1(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            var driverContext = new DriverContext(_scenarioContext);
            _pageFactory = new PageFactory(driverContext);
        }

        [Given(@"I am on the login page bullshit")]
        public async Task GivenIAmOnTheLoginPageBullshit()
        {
            await _pageFactory.LoginPage1.NavigateAsyc();
            await _pageFactory.LoginPage1.ValidatePageIsDisplayedSuccessfullyAsync();
        }

        [When(@"I login with username ""(.*)"" and password ""(.*)"" bullshit")]
        public async Task WhenILoginWithUsernameAndPasswordBullshit(string username, string password)
        {
            await _pageFactory.LoginPage1.LoginAsync(username, password);
        }
    }
}
