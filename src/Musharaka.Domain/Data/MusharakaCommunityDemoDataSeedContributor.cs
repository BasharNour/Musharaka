using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Musharaka.Answers;
using Musharaka.Challenges;
using Musharaka.Communities;
using Musharaka.Courses;
using Musharaka.Questions;
using Musharaka.Reputation;
using Musharaka.Tags;
using Microsoft.Extensions.Configuration;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.Timing;

namespace Musharaka.Data;

public class MusharakaCommunityDemoDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    public const string StudentRoleName = StudentRoleDataSeeder.StudentRoleName;

    private readonly IConfiguration _configuration;
    private readonly IGuidGenerator _guidGenerator;
    private readonly IClock _clock;
    private readonly IdentityUserManager _userManager;
    private readonly IdentityRoleManager _roleManager;
    private readonly IRepository<Course, Guid> _courseRepository;
    private readonly IRepository<Tag, Guid> _tagRepository;
    private readonly IRepository<Question, Guid> _questionRepository;
    private readonly IRepository<Answer, Guid> _answerRepository;
    private readonly IRepository<UserReputation, Guid> _reputationRepository;
    private readonly IRepository<UserBadge, Guid> _badgeRepository;
    private readonly IRepository<StudyCommunity, Guid> _communityRepository;
    private readonly IRepository<StudyCommunityMember> _communityMemberRepository;
    private readonly IRepository<CommunityChannel, Guid> _channelRepository;
    private readonly IRepository<CommunityPost, Guid> _postRepository;
    private readonly IRepository<CommunityResource, Guid> _resourceRepository;
    private readonly IRepository<CourseResource, Guid> _courseResourceRepository;
    private readonly IRepository<CommunityChatMessage, Guid> _chatMessageRepository;
    private readonly IRepository<StudyChallenge, Guid> _challengeRepository;
    private readonly IRepository<ChallengeParticipant> _challengeParticipantRepository;
    private readonly MusharakaDemoDataCleanup _demoDataCleanup;

    public MusharakaCommunityDemoDataSeedContributor(
        IConfiguration configuration,
        IGuidGenerator guidGenerator,
        IClock clock,
        IdentityUserManager userManager,
        IdentityRoleManager roleManager,
        IRepository<Course, Guid> courseRepository,
        IRepository<Tag, Guid> tagRepository,
        IRepository<Question, Guid> questionRepository,
        IRepository<Answer, Guid> answerRepository,
        IRepository<UserReputation, Guid> reputationRepository,
        IRepository<UserBadge, Guid> badgeRepository,
        IRepository<StudyCommunity, Guid> communityRepository,
        IRepository<StudyCommunityMember> communityMemberRepository,
        IRepository<CommunityChannel, Guid> channelRepository,
        IRepository<CommunityPost, Guid> postRepository,
        IRepository<CommunityResource, Guid> resourceRepository,
        IRepository<CourseResource, Guid> courseResourceRepository,
        IRepository<CommunityChatMessage, Guid> chatMessageRepository,
        IRepository<StudyChallenge, Guid> challengeRepository,
        IRepository<ChallengeParticipant> challengeParticipantRepository,
        MusharakaDemoDataCleanup demoDataCleanup)
    {
        _configuration = configuration;
        _guidGenerator = guidGenerator;
        _clock = clock;
        _userManager = userManager;
        _roleManager = roleManager;
        _courseRepository = courseRepository;
        _tagRepository = tagRepository;
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _reputationRepository = reputationRepository;
        _badgeRepository = badgeRepository;
        _communityRepository = communityRepository;
        _communityMemberRepository = communityMemberRepository;
        _channelRepository = channelRepository;
        _postRepository = postRepository;
        _resourceRepository = resourceRepository;
        _courseResourceRepository = courseResourceRepository;
        _chatMessageRepository = chatMessageRepository;
        _challengeRepository = challengeRepository;
        _challengeParticipantRepository = challengeParticipantRepository;
        _demoDataCleanup = demoDataCleanup;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        if (!_configuration.GetValue("Seed:EnableDemoData", false))
        {
            return;
        }

        var demoPassword = _configuration["Seed:DemoUserPassword"];
        if (string.IsNullOrWhiteSpace(demoPassword))
        {
            throw new AbpException(
                "Seed:EnableDemoData is true but Seed:DemoUserPassword is not configured. " +
                "Set Seed:DemoUserPassword in configuration or disable demo seeding.");
        }

        await EnsureStudentRoleAsync();
        await _demoDataCleanup.CleanupAsync();

        var student1 = await EnsureUserAsync("student1", "student1@musharaka.demo", "Student One", demoPassword);
        var student2 = await EnsureUserAsync("student2", "student2@musharaka.demo", "Student Two", demoPassword);
        var student3 = await EnsureUserAsync("student3", "student3@musharaka.demo", "Student Three", demoPassword);
        var mentor = await EnsureUserAsync("mentor", "mentor@musharaka.demo", "Mentor", demoPassword);

        var courses = await EnsureCoursesAsync();
        var tags = await EnsureTagsAsync();

        var userIds = new[] { student1.Id, student2.Id, student3.Id, mentor.Id };

        await SeedQuestionsAsync(courses, tags, userIds);
        await SeedCourseResourcesAsync(courses);
        await SeedReputationAsync(student1.Id, student2.Id, student3.Id, mentor.Id);
        await SeedCommunitiesAsync(courses, userIds);
        await SeedChallengesAsync(student1.Id, student2.Id, student3.Id, mentor.Id);
    }

    private Task EnsureStudentRoleAsync()
    {
        return StudentRoleDataSeeder.EnsureStudentRoleAsync(_roleManager, _guidGenerator);
    }

    private async Task<IdentityUser> EnsureUserAsync(string userName, string email, string displayName, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user != null)
        {
            if (!await _userManager.IsInRoleAsync(user, StudentRoleName))
            {
                await _userManager.AddToRoleAsync(user, StudentRoleName);
            }

            return user;
        }

        user = new IdentityUser(_guidGenerator.Create(), userName, email)
        {
            Name = displayName
        };

        await _userManager.CreateAsync(user, password);
        await _userManager.AddToRoleAsync(user, StudentRoleName);

        return user;
    }

    private async Task<Dictionary<string, Guid>> EnsureCoursesAsync()
    {
        var map = new Dictionary<string, Guid>();

        foreach (var (code, name, description) in MusharakaItStudyPlanDemoDefinitions.Courses)
        {
            var existing = await _courseRepository.FindAsync(c => c.Code == code);
            if (existing != null)
            {
                map[code] = existing.Id;
                continue;
            }

            var course = new Course
            {
                Code = code,
                Name = name,
                Description = description
            };

            await _courseRepository.InsertAsync(course, autoSave: true);
            map[code] = course.Id;
        }

        return map;
    }

    private async Task<Dictionary<string, Guid>> EnsureTagsAsync()
    {
        var map = new Dictionary<string, Guid>();

        foreach (var (slug, name, description) in MusharakaItStudyPlanDemoDefinitions.Tags)
        {
            var existing = await _tagRepository.FindAsync(t => t.Slug == slug);
            if (existing != null)
            {
                map[slug] = existing.Id;
                continue;
            }

            var tag = new Tag
            {
                Slug = slug,
                Name = name,
                Description = description
            };

            await _tagRepository.InsertAsync(tag, autoSave: true);
            map[slug] = tag.Id;
        }

        return map;
    }

    private async Task SeedCourseResourcesAsync(Dictionary<string, Guid> courses)
    {
        foreach (var resource in MusharakaItStudyPlanDemoDefinitions.CourseResources)
        {
            if (!courses.TryGetValue(resource.CourseCode, out var courseId))
            {
                continue;
            }

            if (await _courseResourceRepository.AnyAsync(r =>
                    r.CourseId == courseId && r.Title == resource.Title))
            {
                continue;
            }

            await _courseResourceRepository.InsertAsync(
                new CourseResource(
                    _guidGenerator.Create(),
                    courseId,
                    resource.Title,
                    resource.Description,
                    resource.Type,
                    resource.Url),
                autoSave: true);
        }
    }

    private async Task SeedQuestionsAsync(
        Dictionary<string, Guid> courses,
        Dictionary<string, Guid> tags,
        Guid[] userIds)
    {
        foreach (var definition in MusharakaItStudyPlanDemoDefinitions.Questions)
        {
            if (await _questionRepository.AnyAsync(q => q.Title == definition.Title))
            {
                continue;
            }

            if (!courses.TryGetValue(definition.CourseCode, out var courseId))
            {
                continue;
            }

            var tagIds = definition.TagSlugs
                .Where(tags.ContainsKey)
                .Select(slug => tags[slug])
                .ToArray();

            var authorId = ResolveUserId(userIds, definition.AuthorIndex);
            var hasAcceptedAnswer = definition.Answers.Any(a => a.IsAccepted);
            var status = definition.Answers.Length == 0
                ? QuestionStatus.Open
                : hasAcceptedAnswer
                    ? QuestionStatus.Answered
                    : QuestionStatus.Open;
            var viewCount = 20 + (Math.Abs(definition.Title.GetHashCode()) % 35);

            var questionId = _guidGenerator.Create();
            var question = new Question(questionId)
            {
                Title = definition.Title,
                Body = definition.Body,
                CourseId = courseId,
                Status = status,
                ViewCount = viewCount,
                CreatorId = authorId
            };
            question.SetTags(tagIds);
            await _questionRepository.InsertAsync(question, autoSave: true);

            foreach (var answerSeed in definition.Answers)
            {
                await _answerRepository.InsertAsync(new Answer
                {
                    QuestionId = questionId,
                    Body = answerSeed.Body,
                    IsAccepted = answerSeed.IsAccepted,
                    CreatorId = ResolveUserId(userIds, answerSeed.AuthorIndex)
                }, autoSave: true);
            }
        }
    }

    private static Guid ResolveUserId(Guid[] userIds, int index)
    {
        if (index < 0 || index >= userIds.Length)
        {
            return userIds[0];
        }

        return userIds[index];
    }

    private async Task SeedReputationAsync(Guid student1Id, Guid student2Id, Guid student3Id, Guid mentorId)
    {
        await EnsureReputationRecordAsync(student1Id, 68, new[]
        {
            BadgeType.FirstQuestion,
            BadgeType.FirstAnswer,
            BadgeType.AcceptedAnswer,
            BadgeType.HelpfulAnswer
        });

        await EnsureReputationRecordAsync(student2Id, 74, new[]
        {
            BadgeType.FirstQuestion,
            BadgeType.FirstAnswer,
            BadgeType.AcceptedAnswer,
            BadgeType.PopularQuestion
        });

        await EnsureReputationRecordAsync(student3Id, 52, new[]
        {
            BadgeType.FirstQuestion,
            BadgeType.FirstAnswer,
            BadgeType.AcceptedAnswer
        });

        await EnsureReputationRecordAsync(mentorId, 148, new[]
        {
            BadgeType.FirstQuestion,
            BadgeType.FirstAnswer,
            BadgeType.AcceptedAnswer,
            BadgeType.HelpfulAnswer,
            BadgeType.PopularQuestion
        });
    }

    private async Task SeedCommunitiesAsync(
        Dictionary<string, Guid> courses,
        Guid[] userIds)
    {
        var communityByCourseCode = new Dictionary<string, Guid>();

        foreach (var definition in MusharakaItStudyPlanDemoDefinitions.Communities)
        {
            var community = await _communityRepository.FindAsync(c => c.Name == definition.Name);
            if (community == null)
            {
                var communityId = _guidGenerator.Create();
                community = new StudyCommunity(
                    communityId,
                    definition.Name,
                    definition.Description,
                    courses.GetValueOrDefault(definition.CourseCode),
                    definition.IsPublic,
                    definition.JoinCode,
                    definition.Rules);

                await _communityRepository.InsertAsync(community, autoSave: true);

                await EnsureMembershipAsync(community.Id, ResolveUserId(userIds, definition.OwnerIndex), isOwner: true);
                foreach (var memberIndex in definition.MemberIndices)
                {
                    await EnsureMembershipAsync(community.Id, ResolveUserId(userIds, memberIndex));
                }
            }

            communityByCourseCode[definition.CourseCode] = community.Id;

            await EnsureDefaultChannelsAsync(community.Id);
            await SeedCommunityPostsAsync(
                community.Id,
                ResolveUserId(userIds, definition.OwnerIndex),
                definition.Posts);
            await SeedCommunityResourcesAsync(community.Id, definition.Resources);
        }

        await SeedCommunityChatMessagesAsync(communityByCourseCode, userIds);
    }

    private async Task EnsureMembershipAsync(Guid communityId, Guid userId, bool isOwner = false)
    {
        if (await _communityMemberRepository.AnyAsync(m => m.CommunityId == communityId && m.UserId == userId))
        {
            return;
        }

        await _communityMemberRepository.InsertAsync(
            new StudyCommunityMember(communityId, userId, _clock.Now, isOwner),
            autoSave: true);
    }

    private async Task EnsureDefaultChannelsAsync(Guid communityId)
    {
        if (await _channelRepository.AnyAsync(c => c.CommunityId == communityId))
        {
            return;
        }

        var defaults = new (string Name, string Description, CommunityChannelType Type, int Order, bool ReadOnly)[]
        {
            ("general", "General discussion for all members.", CommunityChannelType.General, 0, false),
            ("questions", "Ask and discuss course-related questions.", CommunityChannelType.Questions, 1, false),
            ("resources", "Share helpful links and study materials.", CommunityChannelType.Resources, 2, false)
        };

        foreach (var (name, description, type, order, readOnly) in defaults)
        {
            await _channelRepository.InsertAsync(
                new CommunityChannel(
                    _guidGenerator.Create(),
                    communityId,
                    name,
                    description,
                    type,
                    order,
                    readOnly),
                autoSave: true);
        }
    }

    private async Task SeedCommunityPostsAsync(Guid communityId, Guid authorId, IEnumerable<DemoPostDefinition> posts)
    {
        var channels = await _channelRepository.GetListAsync(c => c.CommunityId == communityId);
        var channelMap = channels.ToDictionary(c => c.Name, c => c.Id);

        foreach (var post in posts)
        {
            if (!channelMap.TryGetValue(post.ChannelName, out var channelId))
            {
                continue;
            }

            var titleKey = post.Title.Trim();
            if (await _postRepository.AnyAsync(p =>
                    p.CommunityId == communityId &&
                    p.ChannelId == channelId &&
                    p.Title == titleKey))
            {
                continue;
            }

            var entity = new CommunityPost(
                _guidGenerator.Create(),
                communityId,
                channelId,
                titleKey,
                post.Body,
                isPinned: false)
            {
                CreatorId = authorId
            };

            await _postRepository.InsertAsync(entity, autoSave: true);
        }
    }

    private async Task SeedCommunityResourcesAsync(Guid communityId, IEnumerable<DemoCommunityResourceDefinition> resources)
    {
        foreach (var resource in resources)
        {
            if (await _resourceRepository.AnyAsync(r =>
                    r.CommunityId == communityId &&
                    r.Title == resource.Title))
            {
                continue;
            }

            await _resourceRepository.InsertAsync(
                new CommunityResource(
                    _guidGenerator.Create(),
                    communityId,
                    resource.Title,
                    resource.Url,
                    resource.Description,
                    resource.Type),
                autoSave: true);
        }
    }

    private async Task SeedCommunityChatMessagesAsync(
        Dictionary<string, Guid> communityByCourseCode,
        Guid[] userIds)
    {
        foreach (var message in MusharakaItStudyPlanDemoDefinitions.ChatMessages)
        {
            if (!communityByCourseCode.TryGetValue(message.CourseCode, out var communityId))
            {
                continue;
            }

            var channels = await _channelRepository.GetListAsync(c => c.CommunityId == communityId);
            var generalChannel = channels.FirstOrDefault(c => c.Name == "general");
            if (generalChannel == null)
            {
                continue;
            }

            if (await _chatMessageRepository.AnyAsync(m =>
                    m.CommunityId == communityId &&
                    m.ChannelId == generalChannel.Id &&
                    m.Body == message.Body))
            {
                continue;
            }

            var entity = new CommunityChatMessage(
                _guidGenerator.Create(),
                communityId,
                generalChannel.Id,
                message.Body)
            {
                CreatorId = ResolveUserId(userIds, message.AuthorIndex)
            };

            await _chatMessageRepository.InsertAsync(entity, autoSave: true);
        }
    }

    private async Task SeedChallengesAsync(Guid student1Id, Guid student2Id, Guid student3Id, Guid mentorId)
    {
        var now = _clock.Now;
        var definitions = new (string Title, string Description, int TargetScore, (Guid UserId, int Score)[] Participants)[]
        {
            (
                "Answer Sprint: Help 3 classmates",
                "Provide three helpful answers this week and support classmates across courses.",
                50,
                new[] { (mentorId, 148), (student2Id, 74), (student1Id, 68), (student3Id, 52) }
            ),
            (
                "Database Week Challenge",
                "Focus on database design and SQL questions during CS301 study week.",
                40,
                new[] { (student2Id, 74), (mentorId, 148), (student1Id, 68) }
            ),
            (
                "Algorithms Practice Tournament",
                "Solve data structure and algorithm problems and compare approaches.",
                45,
                new[] { (mentorId, 148), (student1Id, 68), (student2Id, 74) }
            ),
            (
                "Community Builder Quest",
                "Join communities, post updates, and share useful resources with peers.",
                35,
                new[] { (student3Id, 52), (student1Id, 68), (student2Id, 74), (mentorId, 148) }
            ),
            (
                "Accepted Answer Quest",
                "Earn accepted answers by explaining concepts clearly and completely.",
                55,
                new[] { (mentorId, 148), (student2Id, 74), (student1Id, 68) }
            ),
            (
                "Exam Prep Marathon",
                "Review core topics across courses and help others prepare for finals.",
                60,
                new[] { (mentorId, 148), (student2Id, 74), (student3Id, 52), (student1Id, 68) }
            )
        };

        foreach (var (title, description, targetScore, participants) in definitions)
        {
            if (await _challengeRepository.AnyAsync(c => c.Title == title))
            {
                continue;
            }

            var challengeId = _guidGenerator.Create();
            var challenge = new StudyChallenge(
                challengeId,
                title,
                description,
                now.AddDays(-7),
                now.AddDays(14),
                targetScore);

            await _challengeRepository.InsertAsync(challenge, autoSave: true);

            foreach (var (userId, score) in participants)
            {
                await _challengeParticipantRepository.InsertAsync(
                    new ChallengeParticipant(challengeId, userId, score, now),
                    autoSave: true);
            }
        }
    }

    private async Task EnsureReputationRecordAsync(Guid userId, int score, IEnumerable<BadgeType> badges)
    {
        var reputation = await _reputationRepository.FindAsync(r => r.UserId == userId);
        if (reputation == null)
        {
            reputation = new UserReputation(_guidGenerator.Create())
            {
                UserId = userId,
                Score = score
            };
            await _reputationRepository.InsertAsync(reputation, autoSave: true);
        }
        else if (reputation.Score != score)
        {
            reputation.Score = score;
            await _reputationRepository.UpdateAsync(reputation, autoSave: true);
        }

        foreach (var badgeType in badges)
        {
            if (await _badgeRepository.AnyAsync(b =>
                    b.UserId == userId && b.BadgeType == badgeType))
            {
                continue;
            }

            await _badgeRepository.InsertAsync(new UserBadge(_guidGenerator.Create())
            {
                UserId = userId,
                BadgeType = badgeType,
                AwardedAt = _clock.Now
            }, autoSave: true);
        }
    }
}
