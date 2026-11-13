namespace Shared.Domain.Entities
{
    //Cuentas de los usuarios
    public sealed class Users
    {
        /*Key*/public int IdUser { get; private set;} //posible cambio a guid
        public string Username { get; private set;} = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Password { get; private set;} = string.Empty;
    }
}
