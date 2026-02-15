namespace Core.Constants;

public static class ApiEndpoints
{
    public static class Authentication
    {
        public const string Base = "/auth";
        public const string Login = Base + "/login";
        public const string Logout = Base + "/logout";
        public const string Register = Base + "/register";
        public const string RefreshToken = Base + "/refresh";
        public const string ForgotPassword = Base + "/forgot-password";
        public const string ResetPassword = Base + "/reset-password";
        public const string ChangePassword = Base + "/change-password";
        public const string VerifyToken = Base + "/verify";
        public const string CurrentUser = Base + "/me";
    }

    public static class Users
    {
        public const string Base = "/users";
        public const string GetAll = Base;
        public const string GetById = Base + "/{0}";
        public const string Create = Base;
        public const string Update = Base + "/{0}";
        public const string Delete = Base + "/{0}";
        public const string Search = Base + "/search";
        public const string ByStatus = Base + "/status/{0}";
        public const string CheckUsername = Base + "/check-username/{0}";
        public const string CheckEmail = Base + "/check-email/{0}";
        public const string Activate = Base + "/{0}/activate";
        public const string Deactivate = Base + "/{0}/deactivate";
        public const string AssignRoles = Base + "/{0}/roles";
    }

    public static class Products
    {
        public const string Base = "/products";
        public const string GetAll = Base;
        public const string GetById = Base + "/{0}";
        public const string GetBySku = Base + "/sku/{0}";
        public const string Create = Base;
        public const string Update = Base + "/{0}";
        public const string Delete = Base + "/{0}";
        public const string Search = Base + "/search";
        public const string ByCategory = Base + "/category/{0}";
        public const string ByBrand = Base + "/brand/{0}";
        public const string Featured = Base + "/featured";
        public const string OnSale = Base + "/on-sale";
        public const string OutOfStock = Base + "/out-of-stock";
        public const string UpdateInventory = Base + "/{0}/inventory";
    }

    public static class Orders
    {
        public const string Base = "/orders";
        public const string GetAll = Base;
        public const string GetById = Base + "/{0}";
        public const string Create = Base;
        public const string Update = Base + "/{0}";
        public const string Cancel = Base + "/{0}/cancel";
        public const string UserOrders = Base + "/user/{0}";
        public const string OrderStatus = Base + "/{0}/status";
    }

    public static string Format(string endpoint, params object[] parameters)
    {
        return string.Format(endpoint, parameters);
    }
}