
using CargoApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using CargoApi.Domain.Enums;
using System.Reflection;
using Microsoft.Extensions.Configuration;

namespace CargoApi.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        } 


        // DBSET ENTIENDADES
        public DbSet<DataUser> DataUsers { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<DataClient> DataClients { get; set; }
        public DbSet<DataCompany> DataCompanies { get; set; }
        public DbSet<CompanyDocument> CompanyDocuments { get; set; }
        public DbSet<CompanyLegalRepresentative> CompanyLegalRepresentatives { get; set; }
        public DbSet<CompanyUser> CompanyUsers { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<DriverDocument> DriverDocuments { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<VehicleDocument> VehicleDocuments { get; set; }
        public DbSet<CargoLoad> CargoLoads { get; set; }
        public DbSet<PackageLoad> PackageLoads { get; set; }
        public DbSet<GpsTracking> GpsTrackings { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; } 
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<History> Histories { get; set; }
        public DbSet<CargoSharingGroup> CargoSharingGroups { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            /*modelBuilder.Entity<Conversation>(entity =>
            {
                entity.HasOne(c => c.Participant1)
                      .WithMany(u => u.ConversationsAsParticipant1)
                      .HasForeignKey(c => c.Participant1Id)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Participant2)
                      .WithMany(u => u.ConversationsAsParticipant2)
                      .HasForeignKey(c => c.Participant2Id)
                      .OnDelete(DeleteBehavior.Restrict);
            });*/

           


            // Aplicar todas las configuraciones de entidades mediante reflexión
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Solo es necesario configurar conversiones para enums y relaciones complejas que no se pueden expresar con Data Annotations
            ConfigureEnumConversions(modelBuilder);
            ConfigureComplexRelationships(modelBuilder);
        }

        private void ConfigureEnumConversions(ModelBuilder modelBuilder)
        {
            // Conversiones para todos los enums a stringss
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType.IsEnum)
                    {
                        var convertertype = typeof(EnumToStringConverter<>).MakeGenericType(property.ClrType);
                        var converter = (ValueConverter)Activator.CreateInstance(convertertype, new object[] { null });

                        property.SetValueConverter(converter);
                    }
                }
            }

            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                                        .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

        }



        private void ConfigureComplexRelationships(ModelBuilder modelBuilder)
        {
            // Solo configurar relaciones que no se pueden expresar con Data Annotations
            // Por ejemplo, relaciones many-to-many o configuraciones especiales de eliminación

            // Configuración para DataUser
           

            // Ejemplo: Configurar eliminación en cascada para relaciones opcionales
            modelBuilder.Entity<DataUser>()
                .HasMany(u => u.BankAccount)
                .WithOne(b => b.User)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DataUser>()
                .HasMany(u => u.Notifications)
                .WithOne(n => n.User)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración para DataUser
            modelBuilder.Entity<Conversation>(entity =>
            {
                entity.HasOne(c => c.Participant1)
                      .WithMany(u => u.ConversationsAsParticipant1)
                      .HasForeignKey(c => c.Participant1Id)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Participant2)
                      .WithMany(u => u.ConversationsAsParticipant2)
                      .HasForeignKey(c => c.Participant2Id)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Relación Usuario -> Transacciones como Pagador
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Payer)
                .WithMany(u => u.PayerTransactions)
                .HasForeignKey(t => t.PayerId)
                .OnDelete(DeleteBehavior.Restrict); // evita borrados en cascada

            // Relación Usuario -> Transacciones como Receptor
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Payee)
                .WithMany(u => u.PayeeTransactions)
                .HasForeignKey(t => t.PayeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // esto es para el rating del chofer por usuario cliente
            
            // Configurar relación RatingsGiven
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Rater)                        // cada Rating tiene un Rater
                .WithMany(u => u.RatingsAsParticipantGiven)  // nombre correcto en DataUser
                .HasForeignKey(r => r.RaterId)               // FK en Rating
                .OnDelete(DeleteBehavior.Restrict);

            // Configurar relación RatingsReceived
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Rated)                         // cada Rating tiene un Rated
                .WithMany(u => u.RatingsParticipantReceived) // nombre correcto en DataUser
                .HasForeignKey(r => r.RatedId)               // FK en Rating
                .OnDelete(DeleteBehavior.Restrict);

            // Configurar relación DataUser-Driver (uno-a-uno)
            modelBuilder.Entity<DataUser>()
                .HasOne(u => u.Driver)
                .WithOne(d => d.User)
                .HasForeignKey<Driver>(d => d.UserId);

            //*******************************//
            // Configuracion de propiedades decimales
            //*******************************//

            // Configurar precisión para propiedades decimales
            modelBuilder.Entity<VehicleRental>()
                .Property(v => v.SecurityDeposit)
                .HasPrecision(18, 2); // 18 dígitos totales, 2 decimales para depósitos de seguridad

            modelBuilder.Entity<Driver>()
                .Property(d => d.SalaryPerKm)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para salarios

            modelBuilder.Entity<Driver>()
                .Property(d => d.Rating)
                .HasPrecision(3, 1); // 3 dígitos totales, 1 decimal para ratings (máximo 9.9)

            // Configurar precision para propiedad Latitude
            modelBuilder.Entity<GpsTracking>()
                .Property(g => g.Latitude)
                .HasPrecision(9, 6); // 9 dígitos totales, 6 decimales para coordenadas (precisión estándar GPS)

            // Configurar precision para propiedad Longitude
            modelBuilder.Entity<GpsTracking>()
                .Property(g => g.Longitude)
                .HasPrecision(9, 6); // 9 dígitos totales, 6 decimales para coordenadas

            // Configurar precision para propiedad Altitude
            modelBuilder.Entity<GpsTracking>()
                .Property(g => g.Altitude)
                .HasPrecision(12, 6); // 12 dígitos totales, 6 decimales para altitud

            // Configurar precision para propiedad Distance
            modelBuilder.Entity<GpsTracking>()
                .Property(g => g.Distance)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para distancias en km

            // Configurar precision para propiedad Accuracy
            modelBuilder.Entity<GpsTracking>()
                .Property(g => g.Accuracy)
                .HasPrecision(8, 2); // 8 dígitos totales, 2 decimales para precisión en metros

            // Configurar precision para la propiedad Subtotal
            modelBuilder.Entity<Invoice>()
                .Property(i => i.Subtotal)
                .HasPrecision(18, 2); // 18 dígitos totales, 2 decimales para montos financieros

            // Configurar precision para la propiedad TaxAmount
            modelBuilder.Entity<Invoice>()
                .Property(i => i.TaxAmount)
                .HasPrecision(18, 2); // 18 dígitos totales, 2 decimales para impuestos

            // Configurar precision para la propiedad DiscountAmount
            modelBuilder.Entity<Invoice>()
                .Property(i => i.DiscountAmount)
                .HasPrecision(18, 2); // 18 dígitos totales, 2 decimales para descuentos

            // Configurar precision para la propiedad TotalAmount
            modelBuilder.Entity<Invoice>()
                .Property(i => i.TotalAmount)
                .HasPrecision(18, 2); // 18 dígitos totales, 2 decimales para montos totales

            // Configurar precision para la propiedad OriginLatitude
            modelBuilder.Entity<PackageLoad>()
                .Property(pl => pl.OriginLatitude)
                .HasPrecision(9, 6); // 9 dígitos totales, 6 decimales para coordenadas

            // Configurar precision para la propiedad OriginLongitude
            modelBuilder.Entity<PackageLoad>()
                .Property(pl => pl.OriginLongitude)
                .HasPrecision(9, 6); // 9 dígitos totales, 6 decimales para coordenadas

            // Configurar precision para la propiedad DestinationLatitudeSuggested
            modelBuilder.Entity<PackageLoad>()
                .Property(pl => pl.DestinationLatitudeSuggested)
                .HasPrecision(9, 6); // 9 dígitos totales, 6 decimales para coordenadas

            // Configurar precision para la propiedad DestinationLongitudeSuggested
            modelBuilder.Entity<PackageLoad>()
                .Property(pl => pl.DestinationLongitudeSuggested)
                .HasPrecision(9, 6); // 9 dígitos totales, 6 decimales para coordenadas

            // Configurar precision para la propiedad Distance
            modelBuilder.Entity<PackageLoad>()
                .Property(pl => pl.Distance)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para distancias en km

            // Configurar precision para la propiedad DistanceFinal
            modelBuilder.Entity<PackageLoad>()
                .Property(pl => pl.DistanceFinal)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para distancias finales

            // Configurar precision para la propiedad TotalPrice
            modelBuilder.Entity<PackageLoad>()
                .Property(pl => pl.TotalPrice)
                .HasPrecision(18, 2); // 18 dígitos totales, 2 decimales para precios

            // Configurar precision para la propiedad PricePerKm
            modelBuilder.Entity<PackageLoad>()
                .Property(pl => pl.PricePerKm)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para precios por km

            // Configurar precision para la propiedad CargoWeight
            modelBuilder.Entity<PackageLoad>()
                .Property(pl => pl.CargoWeight)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para peso en kg

            // Configurar precision para la propiedad CargoVolume
            modelBuilder.Entity<PackageLoad>()
                .Property(pl => pl.CargoVolume)
                .HasPrecision(10, 3); // 10 dígitos totales, 3 decimales para volumen en m³

            // Configurar precision para la propiedad CargoValue
            modelBuilder.Entity<PackageLoad>()
                .Property(pl => pl.CargoValue)
                .HasPrecision(18, 2); // 18 dígitos totales, 2 decimales para valor monetario

            // Configurar precision para la propiedad TotalDistance
            modelBuilder.Entity<RouteOptimization>()
                .Property(pl => pl.TotalDistance)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para distancias

            // Configurar precision para la propiedad FuelCostEstimate
            modelBuilder.Entity<RouteOptimization>()
                .Property(pl => pl.FuelCostEstimate)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para costos de combustible

            // Configurar precision para la propiedad FuelCostTotal
            modelBuilder.Entity<RouteOptimization>()
                .Property(pl => pl.FuelCostTotal)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para costos totales de combustible

            // Configurar precision para la propiedad MonthlyFee
            modelBuilder.Entity<ServiceAgreement>()
                .Property(pl => pl.MonthlyFee)
                .HasPrecision(12, 2); // 12 dígitos totales, 2 decimales para cuotas mensuales

            // Configurar precision para la propiedad DiscountPercentage
            modelBuilder.Entity<ServiceAgreement>()
                .Property(pl => pl.DiscountPercentage)
                .HasPrecision(5, 2); // 5 dígitos totales, 2 decimales para porcentajes (máximo 999.99%)

            // Configurar precision para la propiedad Amount
            modelBuilder.Entity<Transaction>()
                .Property(pl => pl.Amount)
                .HasPrecision(18, 2); // 18 dígitos totales, 2 decimales para montos financieros

            // Configurar precision para la propiedad CommissionAmount
            modelBuilder.Entity<Transaction>()
                .Property(pl => pl.CommissionAmount)
                .HasPrecision(18, 2); // 18 dígitos totales, 2 decimales para comisiones

            // Configurar precision para la propiedad NetAmount
            modelBuilder.Entity<Transaction>()
                .Property(pl => pl.NetAmount)
                .HasPrecision(18, 2); // 18 dígitos totales, 2 decimales para montos netos

            // Configurar precision para la propiedad CargoCapacity
            modelBuilder.Entity<Vehicle>()
                .Property(pl => pl.CargoCapacity)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para capacidad de carga en kg

            // Configurar precision para la propiedad CargoVolume
            modelBuilder.Entity<Vehicle>()
                .Property(pl => pl.CargoVolume)
                .HasPrecision(10, 3); // 10 dígitos totales, 3 decimales para volumen en m³

            // Configurar precision para la propiedad CurrentLatitude
            modelBuilder.Entity<Vehicle>()
                .Property(pl => pl.CurrentLatitude)
                .HasPrecision(9, 6); // 9 dígitos totales, 6 decimales para coordenadas

            // Configurar precision para la propiedad CurrentLongitude
            modelBuilder.Entity<Vehicle>()
                .Property(pl => pl.CurrentLongitude)
                .HasPrecision(9, 6); // 9 dígitos totales, 6 decimales para coordenadas

            // Configurar precision para la propiedad RentalRatePerHour
            modelBuilder.Entity<Vehicle>()
                .Property(pl => pl.RentalRatePerHour)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para tarifas por hora

            // Configurar precision para la propiedad RentalRatePerKm
            modelBuilder.Entity<Vehicle>()
                .Property(pl => pl.RentalRatePerKm)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para tarifas por km

            // Configurar precision para la propiedad HourlyRate
            modelBuilder.Entity<VehicleRental>()
                .Property(pl => pl.HourlyRate)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para tarifas por hora

            // Configurar precision para la propiedad KmRate
            modelBuilder.Entity<VehicleRental>()
                .Property(pl => pl.KmRate)
                .HasPrecision(10, 2); // 10 dígitos totales, 2 decimales para tarifas por km

            // Configurar precision para la propiedad EstimatedTotalCost
            modelBuilder.Entity<VehicleRental>()
                .Property(pl => pl.EstimatedTotalCost)
                .HasPrecision(12, 2); // 12 dígitos totales, 2 decimales para costos estimados

            // Configurar precision para la propiedad ActualTotalCost
            modelBuilder.Entity<VehicleRental>()
                .Property(pl => pl.ActualTotalCost)
                .HasPrecision(12, 2); // 12 dígitos totales, 2 decimales para costos reales

            // Configurar precision para la propiedad SecurityDeposit
            modelBuilder.Entity<VehicleRental>()
                .Property(pl => pl.SecurityDeposit)
                .HasPrecision(12, 2); // 12 dígitos totales, 2 decimales para depósitos de seguridad

            //*******************************//
            // Fin de propiedades decimales
            //*******************************//


            // Configurar relaciones de herencia si es necesario
            // modelBuilder.Entity<DataUser>().HasDiscriminator<string>("UserType");

            // ELIMINACIONES EN CASCADA PARA ENTIDADES RELACIONADAS
            // Configuración específica para CompanyUser
            modelBuilder.Entity<CompanyUser>(entity =>
            {
                // Configurar la relación con Company
                entity.HasOne(cu => cu.Company)
                      .WithMany() // O WithMany(c => c.CompanyUsers) si existe
                      .HasForeignKey(cu => cu.CompanyId)
                      .OnDelete(DeleteBehavior.Cascade); // Mantener cascada para Company

                // Configurar la relación con User - CAMBIAR A RESTRICT
                entity.HasOne(cu => cu.User)
                      .WithMany() // O WithMany(u => u.CompanyUsers) si existe
                      .HasForeignKey(cu => cu.UserId)
                      .OnDelete(DeleteBehavior.Restrict); // Cambiado a Restrict
            });

            // Configuración para CargoLoad
            modelBuilder.Entity<CargoLoad>(entity =>
            {
                // Mantener eliminación en cascada para Vehicle
                entity.HasOne(cl => cl.Vehicle)
                      .WithMany() // O WithMany(v => v.CargoLoads) si existe la propiedad
                      .HasForeignKey(cl => cl.VehicleId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Cambiar a Restrict para Driver
                entity.HasOne(cl => cl.Driver)
                      .WithMany() // O WithMany(d => d.CargoLoads) si existe la propiedad
                      .HasForeignKey(cl => cl.DriverId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Configurar otras relaciones si es necesario
                entity.HasOne(cl => cl.SharingGroup)
                      .WithMany() // O WithMany(g => g.CargoLoads)
                      .HasForeignKey(cl => cl.SharingGroupId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(cl => cl.CancelledBy)
                      .WithMany() // O WithMany(u => u.CancelledCargoLoads)
                      .HasForeignKey(cl => cl.CancelledById)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración para VehicleRental
            modelBuilder.Entity<VehicleRental>(entity =>
            {
                // Mantener eliminación en cascada para ClientCompany
                entity.HasOne(vr => vr.ClientCompany)
                      .WithMany() // O WithMany(c => c.VehicleRentals)
                      .HasForeignKey(vr => vr.ClientCompanyId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Cambiar a Restrict para Driver
                entity.HasOne(vr => vr.Driver)
                      .WithMany() // O WithMany(d => d.VehicleRentals)
                      .HasForeignKey(vr => vr.DriverId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Cambiar a Restrict para Vehicle
                entity.HasOne(vr => vr.Vehicle)
                      .WithMany() // O WithMany(v => v.VehicleRentals)
                      .HasForeignKey(vr => vr.VehicleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración EXPLÍCITA para GpsTracking
            modelBuilder.Entity<GpsTracking>(entity =>
            {
                // Relación con Vehicle - configuración explícita
                entity.HasOne(gt => gt.Vehicle)
                      .WithMany(v => v.GpsTrackings) // Especificar la navegación inversa
                      .HasForeignKey(gt => gt.VehicleId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relación con CargoLoad - configuración explícita
                entity.HasOne(gt => gt.Load)
                      .WithMany(cl => cl.GpsTrackings) // Especificar la navegación inversa
                      .HasForeignKey(gt => gt.LoadId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Relación OPCIONAL con User
                entity.HasOne(gt => gt.User)
                      .WithMany() // Sin navegación inversa
                      .HasForeignKey(gt => gt.UserId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .IsRequired(false);

                // IGNORAR cualquier propiedad duplicada que pueda existir
                entity.Ignore("CargoLoad"); // Si existe una propiedad duplicada
                entity.Ignore("Vehicle1");  // Si existe una propiedad duplicada
            });

            /*
            // Configuración EXPLÍCITA para PackageLoad
            modelBuilder.Entity<PackageLoad>(entity =>
            {
                // Configurar las relaciones que SÍ queremos
                entity.HasOne(pl => pl.CargoLoad)
                      .WithMany(cl => cl.PackageLoads)
                      .HasForeignKey(pl => pl.CargoLoadId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(pl => pl.Client)
                      .WithMany()
                      .HasForeignKey(pl => pl.ClientId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(pl => pl.Vehicle)
                      .WithMany()
                      .HasForeignKey(pl => pl.VehicleId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(pl => pl.SharingGroup)
                      .WithMany()
                      .HasForeignKey(pl => pl.SharingGroupId)
                      .OnDelete(DeleteBehavior.Restrict);

                // IGNORAR EXPLÍCITAMENTE cualquier propiedad duplicada
                entity.Ignore("CargoSharingGroup");
                entity.Ignore("CargoSharingGroupId");
                entity.Ignore("DataUser");
                entity.Ignore("DataUserId");
                entity.Ignore("Vehicldotnet builde1");
                entity.Ignore("VehicleId1");
            }); /*/


            // ruta de optimizacion configuracion para eliminar tablas
            modelBuilder.Entity<RouteOptimization>(entity =>
            {
                entity.HasOne(ro => ro.CargoLoad)
                      .WithMany()
                      .HasForeignKey(ro => ro.CargoLoadId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ro => ro.Vehicle)
                      .WithMany()
                      .HasForeignKey(ro => ro.VehicleId)
                      .OnDelete(DeleteBehavior.Restrict); // Cambiado a Restrict
            });

            // invoice
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasOne(i => i.PackageLoad)
                      .WithMany(pl => pl.Invoices)
                      .HasForeignKey(i => i.PackageLoadId)
                      .OnDelete(DeleteBehavior.Restrict); // <- Evita cascada aquí

                entity.HasOne(i => i.Client)
                      .WithMany(c => c.Invoices)
                      .HasForeignKey(i => i.ClientId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.Transaction)
                      .WithMany(t => t.Invoices)
                      .HasForeignKey(i => i.TransactionId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Otros FK que pueden ser opcionales sin cascada
                entity.HasOne(i => i.ServiceAgreement)
                      .WithMany()
                      .HasForeignKey(i => i.ServiceAgreementId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(i => i.VehicleRental)
                      .WithMany()
                      .HasForeignKey(i => i.VehicleRentalId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configurar explícitamente las relaciones que necesitan cascada
            modelBuilder.Entity<PackageLoad>()
                .HasOne(pl => pl.CargoLoad)
                .WithMany(cl => cl.PackageLoads)
                .HasForeignKey(pl => pl.CargoLoadId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RouteOptimization>()
                .HasOne(ro => ro.CargoLoad)
                .WithMany()
                .HasForeignKey(ro => ro.CargoLoadId)
                .OnDelete(DeleteBehavior.Cascade);






        }

    }
}
