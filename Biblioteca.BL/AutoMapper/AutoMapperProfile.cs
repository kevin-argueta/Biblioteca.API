using AutoMapper;
using Biblioteca.Entites.Dtos;
using Biblioteca.Entites.Models;

namespace Biblioteca.BL.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Autor, AutorDto>()
                .ForMember(destination => destination.Codigo, opts => opts.MapFrom(source => source.Id))
                .ForMember(destination => destination.Nombre, opts => opts.MapFrom(source => source.Nombre))
                .ForMember(destination => destination.Apellido, opts => opts.MapFrom(source => source.Apellido))
                .ReverseMap();
            CreateMap<Editorial, EditorialDto>()
                .ForMember(destination => destination.Codigo, opts => opts.MapFrom(source => source.Id))
                .ForMember(destination => destination.Nombre, opts => opts.MapFrom(source => source.Nombre))
                .ReverseMap();
            CreateMap<Libro, LibroDto>()
                .ForMember(destination => destination.Codigo, opts => opts.MapFrom(source => source.Id))
                .ForMember(destination => destination.Titulo, opts => opts.MapFrom(source => source.Titulo))
                .ForMember(destination => destination.AutorId, opts => opts.MapFrom(source => source.AutorId))
                .ForMember(destination => destination.EditorialId, opts => opts.MapFrom(source => source.EditorialId))
                .ForMember(destination => destination.FechaLanzamiento, opts => opts.MapFrom(source => source.FechaLanzamiento))
                .ReverseMap();
        }
    }
}
