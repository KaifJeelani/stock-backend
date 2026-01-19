using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos.Comments;
using api.Extensions;
using api.Interfaces;
using api.Mappers;
using api.model;
using api.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.controllers
{
  [Route("api/comment")]
  [ApiController]
  public class CommentController : ControllerBase
  {
    private readonly ICommentRepository _commentRepo;
    private readonly IStockRepository _stockRepo;
        private readonly UserManager<AppUser> _userManager;

    public CommentController(ICommentRepository commentRepo, IStockRepository stockRepo,UserManager<AppUser> userManager)
    {
      _commentRepo = commentRepo;
      _stockRepo = stockRepo;
      _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
      if (!ModelState.IsValid)
        return BadRequest(ModelState);


      var commentModel = await _commentRepo.GetAllAsync();
      var commentDto = commentModel.Select(s => s.ToCommentDto());
      
      
      return Ok(commentDto);
    }

    [HttpGet]
    [Route("{Id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int Id)
    {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
                


      var commentModel = await _commentRepo.GetByIdAsync(Id);
      if (commentModel == null)
      {
        return NotFound();
      }

      return Ok(commentModel.ToCommentDto());
    }

    [HttpPost]
    [Route("{stockId:int}")]
    public async Task<IActionResult> Create([FromRoute] int stockId, CreateCommentRequestDto commentDto)
    {
      if (!ModelState.IsValid)
        return BadRequest(ModelState);


      if (!await _stockRepo.StockExist(stockId))
      {
        return BadRequest("Stock Does not exits");
      }
      var UserName = User.GetUsername();
      var appUser = await _userManager.FindByNameAsync(UserName);
      var commentModel = commentDto.ToComment(stockId);
      commentModel.AppUserId = appUser.Id;

      await _commentRepo.CreateAsync(commentModel);
      return CreatedAtAction(nameof(GetById), new { id = commentModel.Id }, commentModel.ToCommentDto());
    }


    [HttpPut]
    [Route("{Id:int}")]

    public async Task<IActionResult> Update([FromRoute] int Id, [FromBody] UpdateCommentRequestDto updateDto)
    {
      if (!ModelState.IsValid)
        return BadRequest(ModelState);

      var commentModel = await _commentRepo.UpdateAsync(Id, updateDto.ToCommentUpdate());
      return Ok(commentModel.ToCommentDto());
    }


    [HttpDelete]
    [Route("{Id:int}")]

    public async Task<IActionResult> Delete(int Id)
    {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


      var commentModel = await _commentRepo.DeleteAsync(Id);
      if (commentModel == null)
      {
                return BadRequest("Comment Not Found");
      }

            return NoContent();
    }

  }
}
