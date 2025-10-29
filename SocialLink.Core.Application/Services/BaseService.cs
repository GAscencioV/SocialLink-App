using AutoMapper;
using SocialLink.Core.Application.Commons.Error;
using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Domain.Commons;
using SocialLink.Core.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Services
{
    public class BaseService<TDto, TEntity> : IBaseService<TDto, TEntity>
        where TDto : notnull, BaseDto
        where TEntity : notnull, AuditableBaseEntity
    {
        private readonly IBaseRepository<TEntity> _repository;
        private readonly IMapper _mapper;

        public BaseService(IBaseRepository<TEntity> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public virtual async Task<Result<TDto>> CreateAsync(TDto dtoToCreate)
        {
            var entity = _mapper.Map<TEntity>(dtoToCreate);

            entity = await _repository.CreateAsync(entity);

            return Result<TDto>.Success(_mapper.Map<TDto>(entity));
        }

        public virtual async Task<Result<TDto>> DeleteAsync(TDto dtoToDelete)
        {
            var entity = _mapper.Map<TEntity>(dtoToDelete);

            await _repository.DeleteAsync(entity);

            return Result<TDto>.Success(_mapper.Map<TDto>(entity));
        }

        public virtual async Task<Result<ICollection<TDto>>> GetAllAsync()
        {
            var entityList = await _repository.GetAllAsync();

            var dtoList = _mapper.Map<List<TDto>>(entityList.ToList());

            return Result<ICollection<TDto>>.Success(dtoList);
        }

        public virtual async Task<Result<TDto>> GetByIdAsync(string id)
        {
            var entity = await _repository.GetByIdAsync(id);

            if (entity == null) return Result<TDto>.Failure(GenericError.NotFound(nameof(TEntity)));

            return Result<TDto>.Success(_mapper.Map<TDto>(entity));
        }

        public virtual async Task<Result<TDto>> UpdateAsync(TDto dtoToUpdate)
        {
            var entity = _mapper.Map<TEntity>(dtoToUpdate);

            var successfullyDeleted = await _repository.UpdateAsync(entity);

            if (successfullyDeleted == null) Result<TDto>.Failure(GenericError.FailedToDelete(nameof(TEntity)));

            return Result<TDto>.Success(_mapper.Map<TDto>(entity));
        }
    }
}
