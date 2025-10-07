

namespace CargoApi.Domain.Enums
{
    public class UserEnums
    {
        // Domain/Enums/UserEnums.cs
        public enum UserStatus 
        {  Pendiente, Activo, Inactivo, Suspendido, Rechazado, Eliminado }
        public enum VerificationStatus 
        { Pendiente, Aprobado, Rechazado,RequiereCompletaroActulizar, suspendido  }
        public enum UserType
        { Indefinido,Cliente,Chofer,Empresa }
    }
}
