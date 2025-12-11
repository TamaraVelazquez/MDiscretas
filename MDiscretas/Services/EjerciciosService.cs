using MDiscretas.Models.DTOs;
using MDiscretas.Models.Entities;
using MDiscretas.Repositories;

namespace MDiscretas.Services
{
    public class EjerciciosService
    {
        public EjerciciosService(Repository<Conversion> conversionRepository)
        {
            ConversionRepository = conversionRepository;
        }

        public Repository<Conversion> ConversionRepository { get; }

        public ProblemaDTO GetRandom()
        {
            var conversiones = ConversionRepository.GetAll().ToList();

            var r = new Random();
            int aleatorio = r.Next(0, conversiones.Count);

            var c = conversiones[aleatorio];

            return new ProblemaDTO
            {
                Id = c.Id,
                NumeroConvertir = c.Nconvertido,
                TipoConversion = c.Tipoconversion,
                NumeroDecimal = c.Ndecimal
            };
        }

    }
}
