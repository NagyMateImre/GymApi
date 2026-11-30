using EdzőteremApi.Models;
using EdzőteremApi.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Pkcs;
using ZstdSharp.Unsafe;

namespace EdzőteremApi.Controllers
{
    [ApiController]
    [Route("/memberlesson")]
    public class MemberLessonController : ControllerBase
    {

        private readonly GymdbContext _gydbcontext;

        public MemberLessonController(GymdbContext gydbcontext)
        {
            _gydbcontext = gydbcontext;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> Postmemberlesson([FromBody] NewMemberLessonDTO newMemberLessonDTO)
        {
            try
            {
                var memberExists = await _gydbcontext.Members.AnyAsync(s => s.Id == newMemberLessonDTO.MemberId);
                var lessonExists = await _gydbcontext.Lessons.AnyAsync(s => s.Id == newMemberLessonDTO.LessonId);

                if (!memberExists || !lessonExists)
                {
                    return StatusCode(404, new { result = "Hibás azonositó" });
                }

                var alreadyAssigned = await _gydbcontext.Lessons
                    .Where(s => s.Id == newMemberLessonDTO.LessonId)
                    .SelectMany(s => s.Members)
                    .AnyAsync(s => s.Id == newMemberLessonDTO.MemberId);

                if (alreadyAssigned)
                {
                    return StatusCode(409, new { result = "Már létezik ilyen összeköttetés" });
                }

                var lesson = await _gydbcontext.Lessons
                    .Include(s => s.Members)
                    .FirstAsync(s => s.Id == newMemberLessonDTO.LessonId);

                var member = await _gydbcontext.Members
                    .FirstAsync(s => s.Id == newMemberLessonDTO.MemberId);

                lesson.Members.Add(member);

                await _gydbcontext.SaveChangesAsync();

                return StatusCode(200, new { result = "Sikeres hozzárendelés" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Hiba történt a kérés közben", error = ex.Message, innerError = ex.InnerException?.Message });
            }
        }

        [HttpDelete("deleteLessons")]

        public async Task<IActionResult> DeleteMembesLessons([FromBody] NewMemberLessonDTO newMemberLessonDTO)
        {
            try
            {
                var memberExists = await _gydbcontext.Members.AnyAsync(s => s.Id == newMemberLessonDTO.MemberId);
                var lessonExists = await _gydbcontext.Lessons.AnyAsync(s => s.Id == newMemberLessonDTO.LessonId);

                if (!memberExists || !lessonExists)
                {
                    return StatusCode(404, new { result = "Hibás azonositó" });
                }

                var existLessonsMember = await _gydbcontext.Lessons
                    .Where(s => s.Id == newMemberLessonDTO.LessonId)
                    .SelectMany(s => s.Members)
                    .AnyAsync(s => s.Id == newMemberLessonDTO.MemberId);

                if (!existLessonsMember)
                {
                    return StatusCode(409, new { result = "Nem létezik ilyen összeköttetés" });
                }

                var lesson = await _gydbcontext.Lessons
                    .Include(s => s.Members)
                    .FirstAsync(s => s.Id == newMemberLessonDTO.LessonId);

                var member = await _gydbcontext.Members
                    .FirstAsync(s => s.Id == newMemberLessonDTO.MemberId);

                lesson.Members.Remove(member);
                await _gydbcontext.SaveChangesAsync();

                return StatusCode(200, new { result = "Sikeres Törlés" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Hiba történt a törlés közben", error = ex.Message, innerError = ex.InnerException?.Message });
            }
        }
    }
}
