using EdzőteremApi.Models;
using EdzőteremApi.Models.DTO;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Mozilla;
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
                    Level = newLessonDTO.Level,
                    RegTime = DateTime.Now
                };

                _context.Lessons.Add(newLesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { result = "Sikeres Kérés történt", newLesson });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Hiba történt a lesson felvitele közben", error = ex.Message, innerError = ex.InnerException?.Message});
            }
        }

        [HttpGet("allLessons")]

        public async Task<IActionResult> GetAllLessons()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();
                if(lessons.Count == 0)
                {
                    return StatusCode(404,new { result = "Nincs elérhető rekord"}); 
                }
                return StatusCode(200, new { result = "Sikeres lekérés", lessons });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Hiba történt a rekordok lekérdezése közben", error = ex.Message, innerError = ex.InnerException?.Message });
            }
        }

        [HttpGet("ById")]

        public async Task<IActionResult> GetById([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(s => s.Id == id);
                if(lesson == null)
                {
                    return StatusCode(404, new { result = "Nincs ilyen id-val rendelkező lesson" });
                }
                return StatusCode(200, new { result = "Sikeres Lekérés Id alapján", lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Hiba történt a lekérdezés során", error = ex.Message, innerError = ex.InnerException?.Message });
            }
        }

        [HttpPut("update")]

        public async Task<IActionResult> UpdateLessons([FromQuery] Guid id,[FromBody] UpdateLessonDTO updateLessonDTO)
        {
            try
            {
                var lessons = await _context.Lessons.FirstOrDefaultAsync(s => s.Id == id);
                if(lessons == null)
                {
                    StatusCode(404, new { result = "Nincs ilyen Id-val rendelkező rekord" });
                }

                lessons.Name = updateLessonDTO.Name ?? lessons.Name ;
                lessons.Trainer = updateLessonDTO.Trainer ?? lessons.Trainer;
                lessons.DurationMinutes = updateLessonDTO.DurationMinutes ?? lessons.DurationMinutes;
                lessons.Level = updateLessonDTO.Level ?? lessons.Level;

                await _context.SaveChangesAsync();
                return StatusCode(200, new { result = "Sikeres módositás történt", lessons });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Hiba a lekérdezés során", error = ex.Message, innerError = ex.InnerException?.Message });
            }
        }

        [HttpDelete("deleteLesson")]

        public async Task<IActionResult> DeleteLesson([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(s => s.Id == id);
                if(lesson == null)
                {
                    return StatusCode(404, new { result = "Nem található lesson" });
                }
                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();
                return StatusCode(200, new { result = "Sikeres törlés" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Hiba történt a lekérés során", error = ex.Message, innerError = ex.InnerException?.Message });
            }
        }
    }
}