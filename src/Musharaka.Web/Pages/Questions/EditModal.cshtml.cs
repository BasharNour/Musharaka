using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Musharaka.Courses;
using Musharaka.Questions;
using Musharaka.Tags;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Musharaka.Web.Pages.Questions;

public class EditModalModel : MusharakaPageModel
{
    [HiddenInput]
    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public CreateUpdateQuestionDto Question { get; set; }

    public List<SelectListItem> Courses { get; set; }

    public List<SelectListItem> AllTags { get; set; }

    public List<SelectListItem> Statuses { get; set; }

    private readonly IQuestionAppService _questionAppService;
    private readonly ICourseAppService _courseAppService;
    private readonly ITagAppService _tagAppService;

    public EditModalModel(
        IQuestionAppService questionAppService,
        ICourseAppService courseAppService,
        ITagAppService tagAppService)
    {
        _questionAppService = questionAppService;
        _courseAppService = courseAppService;
        _tagAppService = tagAppService;
    }

    public async Task OnGetAsync()
    {
        var dto = await _questionAppService.GetAsync(Id);
        Question = ObjectMapper.Map<QuestionDto, CreateUpdateQuestionDto>(dto);
        await PopulateSelectListsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Question.TagIds ??= new List<Guid>();

        if (!ModelState.IsValid)
        {
            await PopulateSelectListsAsync();
            return Page();
        }

        await _questionAppService.UpdateAsync(Id, Question);
        return NoContent();
    }

    private async Task PopulateSelectListsAsync()
    {
        var coursesResult = await _courseAppService.GetListAsync(
            new CourseListFilterDto { MaxResultCount = 1000, Sorting = "Code" });

        Courses = new List<SelectListItem> { new SelectListItem(string.Empty, string.Empty) }
            .Concat(coursesResult.Items.Select(c =>
                new SelectListItem($"{c.Code} — {c.Name}", c.Id.ToString())))
            .ToList();

        var tagsResult = await _tagAppService.GetListAsync(
            new TagListFilterDto { MaxResultCount = 1000, Sorting = "Name" });

        AllTags = tagsResult.Items
            .Select(t => new SelectListItem(t.Name, t.Id.ToString()))
            .ToList();

        Statuses = Enum.GetValues<QuestionStatus>()
            .Select(s => new SelectListItem(s.ToString(), ((int)s).ToString()))
            .ToList();
    }
}
