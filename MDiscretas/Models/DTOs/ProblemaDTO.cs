namespace MDiscretas.Models.DTOs
{
    public class ProblemaDTO
    {
        public int Id { get; set; }
        public string NumeroConvertir { get; set; } = null!;
        public string TipoConversion { get; set; } = null!;
        public int NumeroDecimal { get; set; }
    }
}