using PageObjects.Pages;
using PageObjects.Components;
using Core.WebDriver;

namespace PageObjects;

public class PageFactory
{
    private readonly DriverContext _driverContext;

    // Pages
    private LoginPage? _loginPage;
    private LoginPage1? _loginPage1;
    private UserManagementPage? _userManagementPage;
    private ProductPage? _productPage;

    // Components
    private NavigationComponent? _navigationComponent;

    public PageFactory(DriverContext driverContext)
    {
        _driverContext = driverContext;
    }

    #region Pages

    /// <summary>
    /// Gets LoginPage instance
    /// </summary>
    public LoginPage LoginPage
    {
        get
        {
            _loginPage ??= new LoginPage(_driverContext);
            return _loginPage;
        }
    }

    public LoginPage1 LoginPage1
    {
        get
        {
            _loginPage1 ??= new LoginPage1(_driverContext);
            return new LoginPage1(_driverContext);
        }
    }

    /// <summary>
    /// Gets UserManagementPage instance
    /// </summary>
    public UserManagementPage UserManagementPage
    {
        get
        {
            _userManagementPage ??= new UserManagementPage(_driverContext);
            return _userManagementPage;
        }
    }

    /// <summary>
    /// Gets ProductPage instance
    /// </summary>
    public ProductPage ProductPage
    {
        get
        {
            _productPage ??= new ProductPage(_driverContext);
            return _productPage;
        }
    }

    #endregion

    #region Components

    /// <summary>
    /// Gets NavigationComponent instance
    /// </summary>
    public NavigationComponent Navigation
    {
        get
        {
            _navigationComponent ??= new NavigationComponent(_driverContext);
            return _navigationComponent;
        }
    }

    #endregion

    #region Factory Methods

    /// <summary>
    /// Creates a new page instance
    /// </summary>
    public T CreatePage<T>() where T : BasePage
    {
        return (T)Activator.CreateInstance(typeof(T), _driverContext)!;
    }

    /// <summary>
    /// Resets all page instances
    /// </summary>
    public void ResetPages()
    {
        _loginPage = null;
        _userManagementPage = null;
        _productPage = null;
        _navigationComponent = null;
    }

    #endregion
}