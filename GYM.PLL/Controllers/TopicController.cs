using GYM.BLL.ModelVM.Topic;
using GYM.BLL.Services.Abstraction;
using GYM.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GYM.PLL.Controllers;

[Authorize(Roles = "Admin")]
public class TopicController : Controller
{
    private readonly ITopicServices _topicServices;

    public TopicController(ITopicServices topicServices)
    {
        _topicServices = topicServices;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(Category? category)
    {
        var topics = category.HasValue
            ? await _topicServices.GetByCategory(category.Value)
            : await _topicServices.GetAll();
        ViewBag.SelectedCategory = category;
        return View(topics);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateTopicVM());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTopicVM model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _topicServices.Create(model);
        if (result.Success)
        {
            return RedirectToAction(nameof(Index));
        }
        ModelState.AddModelError(string.Empty, result.Message);
        return View(model);
    }
}

