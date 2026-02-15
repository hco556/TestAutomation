namespace Core.Constants;

/// <summary>
/// Centralized UI route constants
/// </summary>
public static class UIRoutes
{
    public static class Auth
    {
        public const string Login = "/login";
        public const string Logout = "/logout";
        public const string Register = "/signup";
        public const string ForgotPassword = "/forgot-password";
        public const string ResetPassword = "/reset-password";
    }

    public static class Dashboard
    {
        public const string Home = "/dashboard";
        public const string Admin = "/dashboard/admin";
        public const string User = "/dashboard/user";
        public const string Manager = "/dashboard/manager";
    }

    public static class Users
    {
        public const string List = "/admin/users";
        public const string Create = "/admin/users/create";
        public const string Edit = "/admin/users/edit/{0}";
        public const string View = "/admin/users/{0}";
    }

    public static class Products
    {
        public const string List = "/products";
        public const string Detail = "/products/{0}";
        public const string Category = "/products/category/{0}";
        public const string Brand = "/products/brand/{0}";
        public const string Search = "/products/search";
    }

    public static class Cart
    {
        public const string View = "/cart";
        public const string Checkout = "/checkout";
    }

    public static class Profile
    {
        public const string View = "/profile";
        public const string Edit = "/profile/edit";
        public const string Settings = "/profile/settings";
        public const string Orders = "/profile/orders";
    }

    public static string Format(string route, params object[] parameters)
    {
        return string.Format(route, parameters);
    }
}