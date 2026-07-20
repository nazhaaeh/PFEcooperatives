using AutoMapper;
using RHWalks.API.Models.Domain;
using RHWalks.API.Models.DTO;

namespace RHWalks.API.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Region, RegionDto>().ReverseMap();
            CreateMap<AddRegionRequestDto, Region>().ReverseMap();
            CreateMap<UpdateRegionRequestDto, Region>().ReverseMap();
            CreateMap<AddWalkRequestDto, Walk>().ReverseMap();
            CreateMap<Walk, WalkDto>().ReverseMap();
            CreateMap<Difficulty, DifficultyDto>().ReverseMap();
            CreateMap<UpdateWalkRequestDto, Walk>().ReverseMap();
            CreateMap<Cooperative, CooperativeDto>().ReverseMap();
            CreateMap<AddCooperativeRequestDto, Cooperative>().ReverseMap();
            CreateMap<UpdateCooperativeRequestDto, Cooperative>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<AddProductRequestDto, Product>().ReverseMap();
            CreateMap<UpdateProductRequestDto, Product>().ReverseMap();
            CreateMap<ProductCategory, ProductCategoryDto>().ReverseMap();
            CreateMap<AddProductCategoryRequestDto, ProductCategory>().ReverseMap();
            CreateMap<Review, ReviewDto>().ReverseMap();
            CreateMap<AddReviewRequestDto, Review>().ReverseMap();
            CreateMap<ContactRequest, ContactRequestDto>().ReverseMap();
            CreateMap<AddContactRequestDto, ContactRequest>().ReverseMap();

        }
    }
}
