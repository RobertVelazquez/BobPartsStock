namespace BobPartsStock.Models
{
    /// <summary>
    /// Datos de la empresa emisora usados para generar facturas.
    /// Persiste como fila única (Id = 1) en la tabla ConfigEmpresa.
    /// </summary>
    public class ConfigEmpresa
    {
        public int    Id               { get; set; } = 1;
        public string NombreEmpresa    { get; set; } = "";
        public string RUC              { get; set; } = "";
        public string Direccion        { get; set; } = "";
        public string Telefono         { get; set; } = "";
        public string NumTimbrado      { get; set; } = "";
        public string InicioTimbrado   { get; set; } = "";
        public string FinTimbrado      { get; set; } = "";
        public int    NumFacturaActual { get; set; } = 1;
        public decimal CotizacionUSD     { get; set; } = 7500m;
        public decimal CotizacionBRL     { get; set; } = 1400m;
        public string BackupRuta       { get; set; } = "";
        public bool   BackupAuto       { get; set; } = false;
        public string BackupUltimaFecha { get; set; } = "";

        /// <summary>Indica si la configuración mínima está completa para emitir facturas.</summary>
        public bool EstaConfigurada =>
            !string.IsNullOrWhiteSpace(NombreEmpresa) &&
            !string.IsNullOrWhiteSpace(RUC);
    }
}
