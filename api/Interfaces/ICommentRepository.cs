using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Comments;
using api.model;

namespace api.Interfaces
{
    public interface ICommentRepository
    {
        public Task<List<Comment>> GetAllAsync();
        public Task<Comment> GetByIdAsync(int Id);
        public Task<Comment> CreateAsync(Comment commentModel);
        public Task<Comment> UpdateAsync(int Id ,Comment commentModel);
        public Task<Comment> DeleteAsync(int Id);
    }
}
