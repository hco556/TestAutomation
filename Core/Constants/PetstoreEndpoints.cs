namespace Core.Constants;

public static class PetstoreEndpoints
{
    public static class Pet
    {
        public const string Base = "/pet";
        public const string Create = Base;
        public const string Update = Base;
        public const string GetById = Base + "/{0}";
        public const string DeleteById = Base + "/{0}";
        public const string FindByStatus = Base + "/findByStatus";
        public const string UploadImage = Base + "/{0}/uploadImage";
    }

    public static class Store
    {
        public const string Base = "/store";
        public const string Inventory = Base + "/inventory";
        public const string PlaceOrder = Base + "/order";
        public const string GetByOrder = Base + "/order";
        public const string GetOrderById = Base + "/order/{0}";
        public const string DeleteOrder = Base + "/order/{0}";
    }

    public static class User
    {
        public const string Base = "/user";
        public const string Create = Base;
        public const string CreateWithArray = Base + "/createWithArray";
        public const string CreateWithList = Base + "/createWithList";
        public const string Login = Base + "/login";
        public const string Logout = Base + "/logout";
        public const string GetUserByUsername = Base + "/{0}";
        public const string UpdateUserByUsername = Base + "/{0}";
        public const string DeleteUserByUsername = Base + "/{0}";
    }

    public static string Format(string endpoint, params object[] parameters)
    {
        return string.Format(endpoint, parameters);
    }
}