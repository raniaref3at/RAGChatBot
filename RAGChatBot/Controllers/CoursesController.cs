using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using RAGChatBot.Models;
using RAGChatBot.Services;

namespace RAGChatBot.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ElearningDBContext _context;
        private readonly RAGService _RAGService;
        public CoursesController(ElearningDBContext context, RAGService ragService)
        {
            _context = context;
            _RAGService = ragService;
        }
        public IActionResult Index()
        {
            return View(_context.Courses.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Course course)
        {
            if (ModelState.IsValid)
            {
                _context.Add(course);  
                _context.SaveChanges();
                await _RAGService.AddNewCourse(course);
                return RedirectToAction("Index");
            }
            else            
            {
                return View("Create");
            }
        }
    }
}
