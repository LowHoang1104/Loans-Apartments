using LabService.Data;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;



namespace LabService.Controllers

{

    [ApiController]

    [Route("api/[controller]")]

    [Authorize(Roles = "Admin,Staff")]

    public class ReportsController : ControllerBase

    {

        private readonly HousesContext _housesContext;

        private readonly CommentsContext _commentsContext;



        public ReportsController(HousesContext housesContext, CommentsContext commentsContext)

        {

            _housesContext = housesContext;

            _commentsContext = commentsContext;

        }



        [HttpGet("summary")]

        public async Task<IActionResult> GetSummary()

        {

            var totalHouses = await _housesContext.Houses.CountAsync();

            var totalComments = await _commentsContext.Comments.CountAsync();



            var avgRating = totalComments > 0

                ? await _commentsContext.Comments.AverageAsync(c => (double)c.Rating)

                : 0.0;



            var housesPerCity = await _housesContext.Houses

                .GroupBy(h => h.City)

                .Select(g => new { City = g.Key, Count = g.Count() })

                .ToListAsync();



            return Ok(new

            {

                TotalHouses = totalHouses,

                TotalComments = totalComments,

                AverageRating = avgRating,

                HousesPerCity = housesPerCity

            });

        }

    }

}

