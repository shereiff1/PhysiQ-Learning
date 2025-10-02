// VideoController.cs
using GYM.BLL.ModelVM.Video;
using GYM.BLL.Services.Abstraction;
using GYM.DAL.Repository.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace GYM.PLL.Controllers;

public class VideoController : Controller
{
    private readonly IVideoServices _videoServices;
    private readonly IWebHostEnvironment _environment;
    private readonly ITopicRepo _topicRepo;

    public VideoController(
        IVideoServices videoServices,
        IWebHostEnvironment environment,
        ITopicRepo topicRepo)
    {
        _videoServices = videoServices;
        _environment = environment;
        _topicRepo = topicRepo;
    }

    // GET
    public async Task<IActionResult> Index()
    {
        var videos = await _videoServices.GetAllVideos();
        return View(videos);
    }

    [HttpGet]
    public async Task<IActionResult> Add()
    {
        var topics = await _topicRepo.GetAll();
        ViewBag.Topics = topics;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(UploadVideo model)
    {
        if (!ModelState.IsValid)
        {
            var topics = await _topicRepo.GetAll();
            ViewBag.Topics = topics;
            return View(model);
        }

        var result = await _videoServices.AddVideo(model);
        if (result.Success)
        {
            return RedirectToAction("Index");
        }

        ModelState.AddModelError("", result.Message);
        var allTopics = await _topicRepo.GetAll();
        ViewBag.Topics = allTopics;
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ByTopic(int id)
    {
        var videos = await _videoServices.GetByTopic(id);
        return View("Index", videos);
    }
}