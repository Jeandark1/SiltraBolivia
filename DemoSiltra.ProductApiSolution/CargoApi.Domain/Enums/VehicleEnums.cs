

namespace CargoApi.Domain.Enums
{
    // Domain/Enums/VehicleEnums.cs
    public class VehicleEnums
    {
        public enum VehicleType { CamionPequeño, CamionMediano, CamionGrande, Camioneta, Moto, Minibus, Furgoneta, Especializado, Otro }
        public enum OperationalStatus { Disponible, Ocupado, FueraDeServicio }
        public enum OwnerType { Propio, Alquilado, Otro }

        public enum CharacteristicsVehicle { Refrigerado, CajonesSecos, Plataforma, Grua, Lona, Cerrado, Isotermo, Cisterna, Portacoche, Jaula, PortaContenedor, Otro }
    }
}
