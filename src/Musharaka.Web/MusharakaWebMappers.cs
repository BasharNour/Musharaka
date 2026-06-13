using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using Musharaka.Books;
using Musharaka.Courses;
using Musharaka.Questions;
using Musharaka.Tags;

namespace Musharaka.Web;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MusharakaWebMappers : MapperBase<BookDto, CreateUpdateBookDto>
{
    public override partial CreateUpdateBookDto Map(BookDto source);

    public override partial void Map(BookDto source, CreateUpdateBookDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MusharakaCourseDtoToCreateUpdateCourseDtoMapper : MapperBase<CourseDto, CreateUpdateCourseDto>
{
    public override partial CreateUpdateCourseDto Map(CourseDto source);

    public override partial void Map(CourseDto source, CreateUpdateCourseDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MusharakaTagDtoToCreateUpdateTagDtoMapper : MapperBase<TagDto, CreateUpdateTagDto>
{
    public override partial CreateUpdateTagDto Map(TagDto source);

    public override partial void Map(TagDto source, CreateUpdateTagDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MusharakaQuestionDtoToCreateUpdateQuestionDtoMapper : MapperBase<QuestionDto, CreateUpdateQuestionDto>
{
    public override partial CreateUpdateQuestionDto Map(QuestionDto source);

    public override partial void Map(QuestionDto source, CreateUpdateQuestionDto destination);
}
