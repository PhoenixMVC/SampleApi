using AutoMapper;
using Phoenix.Entities;
using Phoenix.WebFramework.Api;
using System;

namespace Phoenix.SampleApi.Models
{
    public class PostDto : BaseDto<PostDto, Post, Guid>
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }

        public string CategoryName { get; set; }
        public string AuthorFullName { get; set; }
        public string FullTitle { get; set; }

        public override void CustomMappings(IMappingExpression<Post, PostDto> mappingExpression)
        {
            mappingExpression
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.AuthorFullName, opt => opt.MapFrom(src => src.Author.FullName))
                .ForMember(dest => dest.FullTitle, opt => opt.MapFrom(src => $"{src.Title} ({src.Category.Name})"));
        }
    }
}
