using EdzőteremApi.Models;
using EdzőteremApi.Models.DTO;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Paddings;
using ZstdSharp.Unsafe;

namespace EdzőteremApi.Controllers
{
    [ApiController]
    [Route("/Lessons")]
    public class LessonsController : ControllerBase
    {

        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLessons")]

        public async Task<IActionResult> NewLesson([FromBody] NewLessonDTO newLessonDTO)
        {
            try
            {
                var newLesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = newLessonDTO.Name,
                    Trainer = newLessonDTO.Trainer,
                    DurationMinutes = newLessonDTO.DurationMinutes,
                    Level = newLessonDTO.Level
                };

                _context.Lessons.Add(newLesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { result = "Sikeres Kérés történt", newLesson });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Hiba történt a lesson felvitele közben", error = ex.Message});
            }
        }
    }
}
