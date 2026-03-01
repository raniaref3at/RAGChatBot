using Microsoft.AspNetCore.Mvc;
using RAGChatBot.Services;

namespace RAGChatBot.Controllers
{
    public class ChatController : Controller
    {
        private readonly RAGService _RAGService;
        public ChatController(RAGService RAGService)
        {
            _RAGService = RAGService;
        }

        public IActionResult Index()
        {
            ViewBag.History = new List<(string, string)>();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(
            string message,
            List<string> historyQuestions,
            List<string> historyAnswers)
        {
            var history = new List<(string Question, string Answer)>();
            if (historyQuestions != null)
            {
                for (int i = 0; i < historyQuestions.Count; i++)
                {
                    history.Add((historyQuestions[i], historyAnswers[i]));
                }
            }

            var answer = await _RAGService.chat(message);
            history.Add((message, answer));

            ViewBag.History = history;
            return View();
        }
    }
}
