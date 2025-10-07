
namespace CargoApi.Domain.Enums
{
    public class DocumentEnums
    {
        // Domain/Enums/DocumentEnums.cs
        public enum DocumentTypeVehicle
        {
            RUAT, TituloPropiedad, CartaAlquiler, SOAT, ITV, PolizaSeguro,
            Fotografias, Otro
        }

        public enum DocumentTypeCompany
        {
            CertificadoOperadorTransportePublico, PoderLegal, SEPREC, PoderGeneral, Ci, FacturaSB,
            Documentacion, DocFinanciera, DeclaracionJurada, ExtractoBancario, DeclaracionJurImp,
            MatriculaComercio, NIT
        }

        public enum DocumentTypeDriver
        {
            CI, LicenciaConducir, CurriculumVitae, Formulario, FotografiaPerfil, Rejap, Otro
        }

        public enum MimeType { pdf, word, excel, txt, jpg, png, otro }

        public enum DocumentStatus { Activo, Inactivo, Expirado, PorVencer, Eliminado }
    }
    public static class RequiredDocuments
    {
        public static readonly Dictionary<DocumentEnums.DocumentTypeVehicle, string> VehicleRequiredDocuments = new()
        {
            {DocumentEnums.DocumentTypeVehicle.CartaAlquiler, "Documento de Vehiculo Alquilado"},
            {DocumentEnums.DocumentTypeVehicle.Fotografias, "Fotografia de Vehiculo"},
            {DocumentEnums.DocumentTypeVehicle.ITV, "Inspeccion Tecnica Vehicular"},
            {DocumentEnums.DocumentTypeVehicle.PolizaSeguro, "Poliza de Seguro Contractual"},
            {DocumentEnums.DocumentTypeVehicle.RUAT, "Registro Unico de Administracion de Transporte"},
            {DocumentEnums.DocumentTypeVehicle.SOAT, "Seguro Obligatorio de Accidentes de Transito"},
            {DocumentEnums.DocumentTypeVehicle.TituloPropiedad, "Titulo de Propiedad de Vehiculo"}
        };
        public static readonly Dictionary<DocumentEnums.DocumentTypeCompany, string> CompanyRequiredDocuments = new()
        {
            {DocumentEnums.DocumentTypeCompany.CertificadoOperadorTransportePublico, "Certificado de Operador de Transporte Publico"},
            {DocumentEnums.DocumentTypeCompany.Ci, "Cedula de Carnet de Identidad"},
            {DocumentEnums.DocumentTypeCompany.DeclaracionJurada, "Declaracion Jurada de la Empresa"},
            {DocumentEnums.DocumentTypeCompany.DeclaracionJurImp, "Ni idea de que es esto puej"},
            {DocumentEnums.DocumentTypeCompany.DocFinanciera, "Algo de finanzas sera supongo"},
            {DocumentEnums.DocumentTypeCompany.Documentacion, "Documentacion"},
            {DocumentEnums.DocumentTypeCompany.ExtractoBancario, "Extracto Bancario reciente"},
            {DocumentEnums.DocumentTypeCompany.FacturaSB, "Factura de Servicio Basico"},
            {DocumentEnums.DocumentTypeCompany.MatriculaComercio, "Matricula de Comercio SEPREC"},
            {DocumentEnums.DocumentTypeCompany.NIT, "Numero de Indentificacion Tributaria"},
            {DocumentEnums.DocumentTypeCompany.PoderGeneral, "Documento Notarial"},
        };
        public static readonly Dictionary<DocumentEnums.DocumentTypeDriver, string> DriverRequiredDocuments = new()
        {
            {DocumentEnums.DocumentTypeDriver.CI, "Cedula de Identidad"},
            {DocumentEnums.DocumentTypeDriver.CurriculumVitae, "Curriculum Personal del Conductor"},
            {DocumentEnums.DocumentTypeDriver.Formulario, "Formulario complementario"},
            {DocumentEnums.DocumentTypeDriver.FotografiaPerfil, "Foto Frontal del Conductor"},
            {DocumentEnums.DocumentTypeDriver.LicenciaConducir, "Licencia de Conducir del Conductor"},
            {DocumentEnums.DocumentTypeDriver.Rejap, "Antecedentes Penales"},
            {DocumentEnums.DocumentTypeDriver.Otro, "Otro..."},
        };
    }
}
