using HyggyProject.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("translations")]
    public class TranslationsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<TranslationsDto> Get()
        {
            return Ok(new TranslationsDto
            {
                Routes = new Dictionary<string, string>
                {
                    ["/"] = "Головна",
                    ["blog"] = "Блог",
                    ["shops"] = "Магазини",
                    ["qa"] = "Питання-відповідь",
                    ["work"] = "Робота",
                    ["category"] = "Категорія",
                    ["login"] = "Вхід",
                    ["register"] = "Реєстрація",
                    ["profile"] = "Профіль"
                },
                Categories = new Dictionary<string, string>
                {
                    ["kitchen"] = "Кухня",
                    ["bedroom"] = "Спальня",
                    ["living-room"] = "Вітальня",
                    ["office"] = "Офіс",
                    ["bathroom"] = "Ванна",
                    ["garden"] = "Для саду"
                }
            });
        }
    }
}
