using Data;
using api.Interfaces;
using api.model;
using Microsoft.EntityFrameworkCore;
using api.Dtos.Comments;

namespace api.Repository
{
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext _context;

        public  CommentRepository(ApplicationDbContext context)
    {
        _context = context;
    }


    public  Task<List<Comment>> GetAllAsync()
    {
      return  _context.Comments.Include(a => a.AppUser).ToListAsync();
    }

    public async Task<Comment?> GetByIdAsync(int id)
        {
            return await _context.Comments.Include(a => a.AppUser).FirstOrDefaultAsync(c => c.Id == id);
        }



    public async Task<Comment> CreateAsync(Comment commentModel)
    {
      await _context.Comments.AddAsync(commentModel);
      await _context.SaveChangesAsync();
      return commentModel;
    }

    public async Task<Comment> DeleteAsync(int Id)
    {
      var commentModel = await _context.Comments.FirstOrDefaultAsync(c => c.Id == Id);
      if(commentModel == null)
      {
        return null;
      }

      _context.Comments.Remove(commentModel);
      await _context.SaveChangesAsync();

      return commentModel;
    }


    public async Task<Comment> UpdateAsync(int Id, Comment commentModel)
    {
      var existingComment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == Id);

      if(existingComment == null)
      {
        return null;
      }

      existingComment.Title = commentModel.Title;
      existingComment.Content = commentModel.Content;

      await _context.SaveChangesAsync();

      return existingComment;
    }
  }
}
