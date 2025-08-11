using AutoMapper;
using Phoenix.Entities;
using Phoenix.WebFramework.CustomMapping;
using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.DependencyInjection;

namespace Phoenix.WebFramework.Api
{
    public abstract class BaseDto<TDto, TEntity, TKey> : IHaveCustomMapping
        where TDto : class, new()
        where TEntity : BaseEntity<TKey>, new()
    {
        [Display(Name = "ردیف")]
        public TKey Id { get; set; }

        private static IMapper _mapper;

        protected static IMapper Mapper
        {
            get
            {
                if (_mapper == null)
                {
                    var provider = ServiceLocator.Instance ??
                                   throw new InvalidOperationException("ServiceLocator is not initialized.");
                    _mapper = provider.GetRequiredService<IMapper>();
                }
                return _mapper;
            }
        }

        public TEntity ToEntity() => Mapper.Map<TEntity>(CastToDerivedClass(this));
        public TEntity ToEntity(TEntity entity) => Mapper.Map(CastToDerivedClass(this), entity);
        public static TDto FromEntity(TEntity model) => Mapper.Map<TDto>(model);

        protected TDto CastToDerivedClass(BaseDto<TDto, TEntity, TKey> baseInstance)
            => Mapper.Map<TDto>(baseInstance);

        public void CreateMappings(Profile profile)
        {
            var mappingExpression = profile.CreateMap<TDto, TEntity>();

            var dtoType = typeof(TDto);
            var entityType = typeof(TEntity);

            foreach (var property in entityType.GetProperties())
            {
                bool isNavProperty =
                    typeof(BaseEntity<>).IsAssignableFrom(property.PropertyType) ||
                    (typeof(System.Collections.IEnumerable).IsAssignableFrom(property.PropertyType) &&
                     property.PropertyType != typeof(string));

                if (dtoType.GetProperty(property.Name) == null || isNavProperty)
                    mappingExpression.ForMember(property.Name, opt => opt.Ignore());
            }

            CustomMappings(mappingExpression.ReverseMap());
        }

        public virtual void CustomMappings(IMappingExpression<TEntity, TDto> mapping) { }
    }

    public abstract class BaseDto<TDto, TEntity> : BaseDto<TDto, TEntity, int>
        where TDto : class, new()
        where TEntity : BaseEntity<int>, new()
    {
    }
}
