using Phoenix.Entities;
using Phoenix.WebFramework.Api;
using System;

namespace Phoenix.SampleApi.Models
{
    public class PostCreateDto : BaseDto<PostCreateDto, Post, Guid>
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
    }
}
