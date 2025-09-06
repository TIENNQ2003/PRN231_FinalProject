using AutoMapper;
using BusinessObject.DTO.Cart;
using BusinessObject.DTO.Category;
using BusinessObject.DTO.Order;
using BusinessObject.DTO.OrderDetail;
using BusinessObject.DTO.Product;
using BusinessObject.DTO.ProductImage;
using BusinessObject.DTO.Role;
using BusinessObject.DTO.User;
using BusinessObject.Models;

namespace TratieShopAPI.Mapper
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<Product, CreateProductRequest>()
            .ForMember(dest => dest.ProductImages, opt => opt.MapFrom(src => src.ProductImages))
            .ReverseMap();
            CreateMap<Product, UpdateProductRequest>()
           .ForMember(dest => dest.ProductImages, opt => opt.MapFrom(src => src.ProductImages))
           .ReverseMap();
            CreateMap<Category, CategoryViewModel>().ReverseMap();
            CreateMap<ProductImage, ProductImageViewModel>().ReverseMap();
            CreateMap<ProductImage, CreateProductImage>().ReverseMap();
            CreateMap<ProductImage, UpdateProductImage>().ReverseMap();

            CreateMap<Order, CreateOrderRequest>()
                .ForMember(dest => dest.OrderDetails, opt => opt.MapFrom(src => src.OrderDetails))
                .ReverseMap();
            CreateMap<Order, UpdateOrderRequest>().ReverseMap();
            CreateMap<OrderDetail, CreateOrderDetailRequest>().ReverseMap();
            CreateMap<OrderDetail, UpdateOrderDetailRequest>().ReverseMap();

            CreateMap<Category, CreateCategoryRequest>().ReverseMap();
            CreateMap<Category, UpdateCategoryRequest>().ReverseMap();

            CreateMap<Role, CreateRoleRequest>().ReverseMap();
            CreateMap<Role, UpdateRoleRequest>().ReverseMap();

            CreateMap<User, CreateUserRequest>().ReverseMap();
            CreateMap<User, UpdateUserRequest>().ReverseMap();

            CreateMap<Cart, CreateCartRequest>().ReverseMap();

            //    CreateMap<Order, CreateOrderRequest>()
            //   .ForMember(dest => dest.OrderDetails, opt => opt.MapFrom(src => src.OrderDetails))
            //   .ReverseMap();

            //    CreateMap<Order, UpdateOrderRequest>()
            //   .ForMember(dest => dest.OrderDetails, opt => opt.MapFrom(src => src.OrderDetails))
            //   .ReverseMap();

            //    CreateMap<OrderDetail, CreateOrderDetailRequest>().ReverseMap();
            //    CreateMap<OrderDetail, UpdateOrderDetailRequest>().ReverseMap();
            //    CreateMap<Cart, CreateCartRequest>().ReverseMap();
            //    CreateMap<Cart, UpdateCartRequest>().ReverseMap();

            //    CreateMap<AspNetUser, CreateUserRequest>().ReverseMap();
            //    CreateMap<AspNetUser, LoginRequest>().ReverseMap();
            //    CreateMap<AspNetUser, UpdateUserRequest>().ReverseMap();
        }
    }
}
