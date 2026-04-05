using SV22T1020606.DataLayers;
using SV22T1020606.DataLayers.Interfaces;
using SV22T1020606.DataLayers.SQLServer;
using SV22T1020606.Models.Security;

namespace SV22T1020606.BusinessLayers
{
    public class SecurityService
    {
        private static readonly IUserAccountRepository customerAccountDB;

        static SecurityService()
        {
            string connectionString = Configuration.ConnectionString;
            customerAccountDB = new CustomerAccountRepository(connectionString);
        }

        public static async Task<UserAccount?> AuthorizeAsync(UserAccountTypes accountType, string userName, string password)
        {
            if (accountType == UserAccountTypes.Customer)
                return await customerAccountDB.AuthorizeAsync(userName, password);

            return null;
        }

        public static async Task<bool> ChangePasswordAsync(UserAccountTypes accountType, string userName, string oldPassword, string newPassword)
        {
            if (accountType == UserAccountTypes.Customer)
                return await customerAccountDB.ChangePasswordAsync(userName, oldPassword, newPassword);

            return false;
        }
    }

    public enum UserAccountTypes
    {
        Employee,
        Customer
    }
}