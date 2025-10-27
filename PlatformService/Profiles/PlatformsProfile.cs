using AutoMapper;
using PlatformService.Dtos;
using PlatformService.Models;

namespace PlatformService.Profiles
{
    public class PlatformsProfile : Profile // Heriter de prfiler permet de charger automatiquement les maps
    {
        public PlatformsProfile()
        {
            // Source -> Target (Cree moi une correspondance entre source et target)

            // Quand je te donne un objet Platform, je veux que tu me crées un objet PlatformReadDto
            CreateMap<Platform, PlatformReadDto>(); // modèle en base de données vers le DTO utilisé pour exposer des données
            CreateMap<PlatformCreateDto, Platform>(); // DTO que l’utilisateur envoie via un POST vers le modèle qu’on enregistre en base)
            CreateMap<PlatformReadDto, PlatformPublishedDto>(); // DTO d’affichage vers le DTO pour la communication avec d’autres services, comme RabbitMQ ou gRPC
        }
    }
}