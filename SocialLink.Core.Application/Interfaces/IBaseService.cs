using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto;
using SocialLink.Core.Domain.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Interfaces
{
    public interface IBaseService<TDto, TEntity>
        where TDto : notnull, BaseDto
        where TEntity : notnull, AuditableBaseEntity
    {
        Task<Result<ICollection<TDto>>> GetAllAsync();
        Task<Result<TDto>> GetByIdAsync(string id);
        Task<Result<TDto>> CreateAsync(TDto dtoToCreate);
        Task<Result<TDto>> UpdateAsync(TDto dtoToUpdate);
        Task<Result<TDto>> DeleteAsync(TDto dtoToDelete);
    }
}
