using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using Musharaka.Courses;
using Musharaka.Tags;

namespace Musharaka;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MusharakaCourseToCourseDtoMapper : MapperBase<Course, CourseDto>
{
    public override partial CourseDto Map(Course source);

    public override partial void Map(Course source, CourseDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MusharakaCreateUpdateCourseDtoToCourseMapper : MapperBase<CreateUpdateCourseDto, Course>
{
    public override partial Course Map(CreateUpdateCourseDto source);

    public override partial void Map(CreateUpdateCourseDto source, Course destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MusharakaTagToTagDtoMapper : MapperBase<Tag, TagDto>
{
    public override partial TagDto Map(Tag source);

    public override partial void Map(Tag source, TagDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class MusharakaCreateUpdateTagDtoToTagMapper : MapperBase<CreateUpdateTagDto, Tag>
{
    public override partial Tag Map(CreateUpdateTagDto source);

    public override partial void Map(CreateUpdateTagDto source, Tag destination);
}
