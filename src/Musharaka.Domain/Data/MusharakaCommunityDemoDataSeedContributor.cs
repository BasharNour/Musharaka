using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Musharaka.Answers;
using Musharaka.Challenges;
using Musharaka.Communities;
using Musharaka.Comments;
using Musharaka.Courses;
using Musharaka.Questions;
using Musharaka.Reputation;
using Musharaka.Tags;
using Musharaka.Votes;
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
    private readonly IRepository<Comment, Guid> _commentRepository;
    private readonly IRepository<Vote, Guid> _voteRepository;
    private readonly IRepository<UserReputation, Guid> _reputationRepository;
    private readonly IRepository<UserBadge, Guid> _badgeRepository;
    private readonly IRepository<StudyCommunity, Guid> _communityRepository;
    private readonly IRepository<StudyCommunityMember> _communityMemberRepository;
    private readonly IRepository<CommunityChannel, Guid> _channelRepository;
    private readonly IRepository<CommunityPost, Guid> _postRepository;
    private readonly IRepository<CommunityResource, Guid> _resourceRepository;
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
        IRepository<Comment, Guid> commentRepository,
        IRepository<Vote, Guid> voteRepository,
        IRepository<UserReputation, Guid> reputationRepository,
        IRepository<UserBadge, Guid> badgeRepository,
        IRepository<StudyCommunity, Guid> communityRepository,
        IRepository<StudyCommunityMember> communityMemberRepository,
        IRepository<CommunityChannel, Guid> channelRepository,
        IRepository<CommunityPost, Guid> postRepository,
        IRepository<CommunityResource, Guid> resourceRepository,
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
        _commentRepository = commentRepository;
        _voteRepository = voteRepository;
        _reputationRepository = reputationRepository;
        _badgeRepository = badgeRepository;
        _communityRepository = communityRepository;
        _communityMemberRepository = communityMemberRepository;
        _channelRepository = channelRepository;
        _postRepository = postRepository;
        _resourceRepository = resourceRepository;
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

        await SeedQuestionsAsync(courses, tags, student1.Id, student2.Id, student3.Id, mentor.Id);
        await SeedReputationAsync(student1.Id, student2.Id, student3.Id, mentor.Id);
        await SeedCommunitiesAsync(courses, student1.Id, student2.Id, student3.Id, mentor.Id);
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
        var definitions = new (string Code, string Name, string Description)[]
        {
            ("CS101", "Introduction to Programming", "Foundations of programming with variables, control flow, and debugging."),
            ("CS201", "Data Structures", "Arrays, linked lists, stacks, queues, trees, and algorithmic analysis."),
            ("CS301", "Database Systems", "Relational databases, SQL, normalization, and data modeling."),
            ("CS330", "Software Engineering", "Object-oriented design, patterns, testing, and team development practices."),
            ("CS350", "Operating Systems", "Processes, scheduling, memory management, and concurrency."),
            ("CS370", "Web Development", "HTML, CSS, JavaScript, server-side development, and modern web frameworks."),
            ("CS410", "AI Fundamentals", "Introduction to artificial intelligence, machine learning concepts, and practical applications.")
        };

        var map = new Dictionary<string, Guid>();

        foreach (var (code, name, description) in definitions)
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
        var definitions = new (string Slug, string Name, string Description)[]
        {
            ("csharp", "C#", "Microsoft C# programming language."),
            ("dotnet", ".NET", "The .NET platform and ecosystem."),
            ("sql", "SQL", "Structured Query Language for databases."),
            ("entity-framework", "Entity Framework", "EF Core ORM for .NET applications."),
            ("database-design", "Database Design", "Schema design, keys, and relationships."),
            ("algorithms", "Algorithms", "Problem-solving techniques and complexity."),
            ("data-structures", "Data Structures", "Organizing and storing data efficiently."),
            ("operating-systems", "Operating Systems", "OS concepts including scheduling and memory."),
            ("html-css", "HTML & CSS", "Web markup and styling."),
            ("javascript", "JavaScript", "Client-side scripting for the web."),
            ("software-engineering", "Software Engineering", "Design principles and development practices."),
            ("abp-framework", "ABP Framework", "Application framework for .NET."),
            ("ai", "AI", "Artificial intelligence concepts and tools."),
            ("machine-learning", "Machine Learning", "Supervised and unsupervised learning techniques."),
            ("exam-prep", "Exam Prep", "Study strategies and review materials for exams.")
        };

        var map = new Dictionary<string, Guid>();

        foreach (var (slug, name, description) in definitions)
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

    private async Task SeedQuestionsAsync(
        Dictionary<string, Guid> courses,
        Dictionary<string, Guid> tags,
        Guid student1Id,
        Guid student2Id,
        Guid student3Id,
        Guid mentorId)
    {
        var scenarios = BuildQuestionScenarios(courses, tags, student1Id, student2Id, student3Id, mentorId);

        foreach (var scenario in scenarios)
        {
            if (await _questionRepository.AnyAsync(q => q.Title == scenario.Title))
            {
                continue;
            }

            var questionId = _guidGenerator.Create();
            var question = new Question(questionId)
            {
                Title = scenario.Title,
                Body = scenario.Body,
                CourseId = scenario.CourseId,
                Status = scenario.Status,
                ViewCount = scenario.ViewCount,
                CreatorId = scenario.AuthorId
            };
            question.SetTags(scenario.TagIds);
            await _questionRepository.InsertAsync(question, autoSave: true);

            foreach (var answerSeed in scenario.Answers)
            {
                var answer = new Answer
                {
                    QuestionId = questionId,
                    Body = answerSeed.Body,
                    IsAccepted = answerSeed.IsAccepted,
                    CreatorId = answerSeed.AuthorId
                };
                await _answerRepository.InsertAsync(answer, autoSave: true);

                foreach (var commentBody in answerSeed.Comments)
                {
                    await _commentRepository.InsertAsync(new Comment
                    {
                        AnswerId = answer.Id,
                        Body = commentBody,
                        CreatorId = answerSeed.AuthorId
                    }, autoSave: true);
                }

                foreach (var vote in answerSeed.Votes)
                {
                    await EnsureVoteAsync(
                        voterId: vote.VoterId,
                        targetType: VoteTargetType.Answer,
                        value: vote.Value,
                        questionId: null,
                        answerId: answer.Id);
                }
            }

            foreach (var commentBody in scenario.QuestionComments)
            {
                await _commentRepository.InsertAsync(new Comment
                {
                    QuestionId = questionId,
                    Body = commentBody,
                    CreatorId = scenario.CommentAuthorId
                }, autoSave: true);
            }

            foreach (var vote in scenario.QuestionVotes)
            {
                await EnsureVoteAsync(
                    voterId: vote.VoterId,
                    targetType: VoteTargetType.Question,
                    value: vote.Value,
                    questionId: questionId,
                    answerId: null);
            }
        }
    }

    private async Task EnsureVoteAsync(
        Guid voterId,
        VoteTargetType targetType,
        VoteValue value,
        Guid? questionId,
        Guid? answerId)
    {
        if (targetType == VoteTargetType.Question && questionId.HasValue)
        {
            if (await _voteRepository.AnyAsync(v =>
                    v.UserId == voterId && v.QuestionId == questionId))
            {
                return;
            }
        }
        else if (targetType == VoteTargetType.Answer && answerId.HasValue)
        {
            if (await _voteRepository.AnyAsync(v =>
                    v.UserId == voterId && v.AnswerId == answerId))
            {
                return;
            }
        }

        await _voteRepository.InsertAsync(new Vote
        {
            UserId = voterId,
            TargetType = targetType,
            Value = value,
            QuestionId = questionId,
            AnswerId = answerId,
            CreatorId = voterId
        }, autoSave: true);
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
        Guid student1Id,
        Guid student2Id,
        Guid student3Id,
        Guid mentorId)
    {
        var definitions = new CommunitySeedDefinition[]
        {
            new(
                Name: "CS101 Programming Circle",
                Description: "A welcoming space for CS101 students to practice programming fundamentals together.",
                CourseCode: "CS101",
                IsPublic: true,
                JoinCode: "",
                Rules: "Be respectful. Share code snippets with explanations. Help beginners.",
                OwnerId: mentorId,
                MemberIds: new[] { student1Id, student2Id, student3Id },
                Posts: new[]
                {
                    new PostSeed("Welcome to CS101 Programming Circle!", "Introduce yourself in #general and share what you are learning this week.", "announcements", true),
                    new PostSeed("Debugging workshop", "Bring one bug you could not solve alone — we will walk through it together.", "general", false),
                    new PostSeed("Week 1 study plan", "Review variables, loops, and debugging basics before the lab.", "study-plan", false),
                    new PostSeed("Null reference tips", "Check out the pinned question about NullReferenceException in the Q&A section.", "questions", false)
                },
                Resources: new[]
                {
                    new ResourceSeed("C# Docs", "https://learn.microsoft.com/dotnet/csharp/", "Official C# language reference.", CommunityResourceType.Link),
                    new ResourceSeed("Debugging checklist", "#", "Reproduce, isolate, inspect variables, fix, retest.", CommunityResourceType.Note),
                    new ResourceSeed("CS101 syllabus", "#", "Weekly topics and assignment deadlines.", CommunityResourceType.Book)
                }),
            new(
                Name: "Database Study Hub",
                Description: "Collaborative SQL practice, schema design reviews, and exam preparation.",
                CourseCode: "CS301",
                IsPublic: true,
                JoinCode: "",
                Rules: "Cite sources. Use sample schemas when explaining queries.",
                OwnerId: student2Id,
                MemberIds: new[] { student1Id, student3Id, mentorId },
                Posts: new[]
                {
                    new PostSeed("Welcome to Database Study Hub", "Use #questions for SQL help and #resources for cheat sheets.", "announcements", true),
                    new PostSeed("Normalization reminder", "Review 1NF through 3NF before the midterm.", "study-plan", false),
                    new PostSeed("JOIN practice", "Try writing INNER vs LEFT JOIN examples on the enrollments table.", "questions", false)
                },
                Resources: new[]
                {
                    new ResourceSeed("SQLBolt", "https://sqlbolt.com/", "Interactive SQL tutorials.", CommunityResourceType.Link),
                    new ResourceSeed("ER diagram template", "#", "Blank template for modeling entities and relationships.", CommunityResourceType.Note)
                }),
            new(
                Name: "Operating Systems Research Group",
                Description: "Private group for operating systems deep dives and paper discussions.",
                CourseCode: "CS350",
                IsPublic: false,
                JoinCode: "OS-RESEARCH-2026",
                Rules: "Invite-only. Summarize papers before discussion threads.",
                OwnerId: mentorId,
                MemberIds: new[] { student2Id, student3Id },
                Posts: new[]
                {
                    new PostSeed("Welcome — OS Research Group", "This community is private. Use join code OS-RESEARCH-2026 to enter.", "announcements", true),
                    new PostSeed("Scheduling readings", "Read the Round Robin vs MLFQ comparison before Friday.", "study-plan", false),
                    new PostSeed("Process synchronization", "Share one real-world example of a race condition you found.", "general", false)
                },
                Resources: new[]
                {
                    new ResourceSeed("OS Concepts companion", "#", "Chapter notes on processes and scheduling.", CommunityResourceType.Book),
                    new ResourceSeed("Scheduling visualizer", "https://visualgo.net/", "Visualize queue-based scheduling algorithms.", CommunityResourceType.Video)
                }),
            new(
                Name: "Web Development Lab",
                Description: "Build and review web projects with peers in CS370.",
                CourseCode: "CS370",
                IsPublic: true,
                JoinCode: "",
                Rules: "Share constructive feedback on projects. Credit collaborators.",
                OwnerId: student3Id,
                MemberIds: new[] { student1Id, student2Id, mentorId },
                Posts: new[]
                {
                    new PostSeed("Welcome to Web Development Lab", "Post your project demos in #resources and ask layout questions in #questions.", "announcements", true),
                    new PostSeed("Portfolio sprint", "Share your project repos in #resources this week.", "study-plan", false),
                    new PostSeed("Flexbox tips", "Use gap and align-items before custom margins.", "general", false)
                },
                Resources: new[]
                {
                    new ResourceSeed("MDN Web Docs", "https://developer.mozilla.org/", "Trusted web platform documentation.", CommunityResourceType.Link),
                    new ResourceSeed("CSS Flexbox guide", "#", "Quick reference for centering and responsive layouts.", CommunityResourceType.Note)
                }),
            new(
                Name: "Software Engineering Team Space",
                Description: "Private team room for CS330 group projects and design discussions.",
                CourseCode: "CS330",
                IsPublic: false,
                JoinCode: "SE-TEAM-2026",
                Rules: "Keep sprint notes in #study-plan. Design reviews happen in #general.",
                OwnerId: student1Id,
                MemberIds: new[] { student2Id, mentorId },
                Posts: new[]
                {
                    new PostSeed("Team space opened", "Use join code SE-TEAM-2026. Sprint planning notes go in #study-plan.", "announcements", true),
                    new PostSeed("Requirements review", "Draft functional and non-functional requirements before Friday.", "study-plan", false),
                    new PostSeed("Interface vs abstract class", "See the related Q&A thread for design guidance.", "questions", false)
                },
                Resources: new[]
                {
                    new ResourceSeed("UML cheat sheet", "#", "Class, sequence, and use-case diagram quick reference.", CommunityResourceType.Note),
                    new ResourceSeed("Clean Code notes", "#", "Readable naming and small function guidelines.", CommunityResourceType.Book)
                }),
            new(
                Name: "AI Study Circle",
                Description: "Explore AI fundamentals, ML concepts, and exam prep together.",
                CourseCode: "CS410",
                IsPublic: true,
                JoinCode: "",
                Rules: "Explain concepts in plain language. Link papers and tutorials in #resources.",
                OwnerId: mentorId,
                MemberIds: new[] { student1Id, student3Id },
                Posts: new[]
                {
                    new PostSeed("Welcome to AI Study Circle", "Introduce yourself and share which ML topic you want to explore first.", "announcements", true),
                    new PostSeed("Supervised vs unsupervised", "Read the pinned Q&A thread and add your own examples.", "questions", false),
                    new PostSeed("Exam prep week", "Focus on definitions, use cases, and short practice questions.", "study-plan", false)
                },
                Resources: new[]
                {
                    new ResourceSeed("ML glossary", "#", "Key terms for supervised learning, clustering, and evaluation.", CommunityResourceType.Note),
                    new ResourceSeed("Google ML Crash Course", "https://developers.google.com/machine-learning/crash-course", "Introductory ML concepts.", CommunityResourceType.Link)
                })
        };

        foreach (var definition in definitions)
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

                await EnsureMembershipAsync(community.Id, definition.OwnerId, isOwner: true);
                foreach (var memberId in definition.MemberIds)
                {
                    await EnsureMembershipAsync(community.Id, memberId);
                }
            }

            await EnsureDefaultChannelsAsync(community.Id);
            await SeedCommunityPostsAsync(community.Id, definition.OwnerId, definition.Posts);
            await SeedCommunityResourcesAsync(community.Id, definition.Resources);
        }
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
            ("announcements", "Important updates from community leaders.", CommunityChannelType.Announcements, 1, true),
            ("questions", "Ask and discuss course-related questions.", CommunityChannelType.Questions, 2, false),
            ("resources", "Share helpful links and study materials.", CommunityChannelType.Resources, 3, false),
            ("study-plan", "Weekly goals and study schedules.", CommunityChannelType.StudyPlan, 4, false)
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

    private async Task SeedCommunityPostsAsync(Guid communityId, Guid authorId, IEnumerable<PostSeed> posts)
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
                post.IsPinned)
            {
                CreatorId = authorId
            };

            await _postRepository.InsertAsync(entity, autoSave: true);
        }
    }

    private async Task SeedCommunityResourcesAsync(Guid communityId, IEnumerable<ResourceSeed> resources)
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

    private sealed record CommunitySeedDefinition(
        string Name,
        string Description,
        string CourseCode,
        bool IsPublic,
        string JoinCode,
        string Rules,
        Guid OwnerId,
        Guid[] MemberIds,
        PostSeed[] Posts,
        ResourceSeed[] Resources);

    private sealed record PostSeed(string Title, string Body, string ChannelName, bool IsPinned);

    private sealed record ResourceSeed(
        string Title,
        string Url,
        string Description,
        CommunityResourceType Type);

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

    private static List<QuestionSeed> BuildQuestionScenarios(
        Dictionary<string, Guid> courses,
        Dictionary<string, Guid> tags,
        Guid student1Id,
        Guid student2Id,
        Guid student3Id,
        Guid mentorId)
    {
        return new List<QuestionSeed>
        {
            new(
                Title: "How do I fix a null reference exception in C#?",
                Body: "I keep getting a NullReferenceException when I try to access a property on an object returned from a method. What is the safest way to prevent this as a beginner?",
                CourseId: courses["CS101"],
                TagIds: new[] { tags["csharp"], tags["dotnet"] },
                Status: QuestionStatus.Answered,
                ViewCount: 42,
                AuthorId: student1Id,
                CommentAuthorId: student3Id,
                QuestionComments: new[] { "This explanation helped, thank you." },
                QuestionVotes: new[] { (VoterId: student2Id, Value: VoteValue.Upvote) },
                Answers: new[]
                {
                    new AnswerSeed(
                        Body: "Check whether the object is null before using it. A simple if (obj != null) guard or the null-conditional operator (?.) can prevent the exception.",
                        AuthorId: student2Id,
                        IsAccepted: true,
                        Comments: new[] { "Can you add a small example?" },
                        Votes: new[] { (VoterId: student1Id, Value: VoteValue.Upvote), (VoterId: student3Id, Value: VoteValue.Upvote) }),
                    new AnswerSeed(
                        Body: "Enable nullable reference types in your project. The compiler will warn you when a reference might be null before runtime.",
                        AuthorId: student3Id,
                        IsAccepted: false,
                        Comments: Array.Empty<string>(),
                        Votes: new[] { (VoterId: student2Id, Value: VoteValue.Upvote) })
                }),
            new(
                Title: "What is the difference between primary key and foreign key?",
                Body: "In our database class we discussed keys, but I am still confused. Can someone explain the difference with a practical example?",
                CourseId: courses["CS301"],
                TagIds: new[] { tags["sql"], tags["database-design"] },
                Status: QuestionStatus.Answered,
                ViewCount: 35,
                AuthorId: student2Id,
                CommentAuthorId: student1Id,
                QuestionComments: new[] { "I think the foreign key example makes it clearer." },
                QuestionVotes: new[] { (VoterId: student3Id, Value: VoteValue.Upvote) },
                Answers: new[]
                {
                    new AnswerSeed(
                        Body: "A primary key uniquely identifies a row in its own table. A foreign key references a primary key in another table to link related records, such as CourseId in a Questions table.",
                        AuthorId: student1Id,
                        IsAccepted: true,
                        Comments: new[] { "This is similar to what we discussed in class." },
                        Votes: new[] { (VoterId: student2Id, Value: VoteValue.Upvote) }),
                    new AnswerSeed(
                        Body: "Think of the primary key as the student ID on a campus card, and the foreign key as a course enrollment record pointing to that student.",
                        AuthorId: student3Id,
                        IsAccepted: false,
                        Comments: Array.Empty<string>(),
                        Votes: Array.Empty<(Guid, VoteValue)>())
                }),
            new(
                Title: "Why does Entity Framework create a new migration?",
                Body: "Every time I change a property in my entity class, EF Core adds a new migration. What exactly is it detecting and why does it happen?",
                CourseId: courses["CS370"],
                TagIds: new[] { tags["entity-framework"], tags["dotnet"] },
                Status: QuestionStatus.Answered,
                ViewCount: 28,
                AuthorId: student3Id,
                CommentAuthorId: student2Id,
                QuestionComments: new[] { "Can you add a small example?" },
                QuestionVotes: new[] { (VoterId: student1Id, Value: VoteValue.Upvote) },
                Answers: new[]
                {
                    new AnswerSeed(
                        Body: "EF Core compares your current entity model with the previous snapshot. Any change to properties, relationships, or indexes becomes a schema change that needs a migration.",
                        AuthorId: student1Id,
                        IsAccepted: true,
                        Comments: new[] { "This explanation helped, thank you." },
                        Votes: new[] { (VoterId: student3Id, Value: VoteValue.Upvote) })
                }),
            new(
                Title: "How does Round Robin scheduling work in Operating Systems?",
                Body: "Our professor mentioned Round Robin with a time quantum, but I am not sure how the CPU switches between processes. Can someone explain step by step?",
                CourseId: courses["CS350"],
                TagIds: new[] { tags["operating-systems"] },
                Status: QuestionStatus.Answered,
                ViewCount: 31,
                AuthorId: student1Id,
                CommentAuthorId: student2Id,
                QuestionComments: new[] { "This is similar to what we discussed in class." },
                QuestionVotes: new[] { (VoterId: student2Id, Value: VoteValue.Upvote), (VoterId: student3Id, Value: VoteValue.Upvote) },
                Answers: new[]
                {
                    new AnswerSeed(
                        Body: "Each process gets a fixed time slice called a quantum. When the timer expires, the scheduler moves the process to the back of the ready queue and gives the CPU to the next process.",
                        AuthorId: student2Id,
                        IsAccepted: true,
                        Comments: new[] { "This explanation helped, thank you." },
                        Votes: new[] { (VoterId: student1Id, Value: VoteValue.Upvote) })
                }),
            new(
                Title: "When should I use an interface instead of an abstract class?",
                Body: "In software engineering we learned both interfaces and abstract classes. When is one a better design choice than the other?",
                CourseId: courses["CS330"],
                TagIds: new[] { tags["csharp"], tags["software-engineering"] },
                Status: QuestionStatus.Answered,
                ViewCount: 39,
                AuthorId: student2Id,
                CommentAuthorId: student3Id,
                QuestionComments: new[] { "Can you add a small example?" },
                QuestionVotes: new[] { (VoterId: student1Id, Value: VoteValue.Upvote) },
                Answers: new[]
                {
                    new AnswerSeed(
                        Body: "Use an interface when you only need a contract shared by unrelated types. Use an abstract class when related types should share common state or base behavior.",
                        AuthorId: student3Id,
                        IsAccepted: true,
                        Comments: new[] { "I think the foreign key example makes it clearer." },
                        Votes: new[] { (VoterId: student2Id, Value: VoteValue.Upvote) }),
                    new AnswerSeed(
                        Body: "A class can implement multiple interfaces but inherit from only one abstract class, so interfaces are better for flexible capability composition.",
                        AuthorId: student1Id,
                        IsAccepted: false,
                        Comments: Array.Empty<string>(),
                        Votes: new[] { (VoterId: student3Id, Value: VoteValue.Upvote) })
                }),
            new(
                Title: "How can I center a div using CSS?",
                Body: "For my web development assignment I need to center a card both horizontally and vertically. What is a modern CSS approach?",
                CourseId: courses["CS370"],
                TagIds: new[] { tags["html-css"] },
                Status: QuestionStatus.Answered,
                ViewCount: 47,
                AuthorId: student3Id,
                CommentAuthorId: student1Id,
                QuestionComments: new[] { "This explanation helped, thank you." },
                QuestionVotes: new[] { (VoterId: student2Id, Value: VoteValue.Upvote) },
                Answers: new[]
                {
                    new AnswerSeed(
                        Body: "Use Flexbox on the parent container: display: flex; align-items: center; justify-content: center; and give the parent a defined height.",
                        AuthorId: student1Id,
                        IsAccepted: true,
                        Comments: new[] { "Can you add a small example?" },
                        Votes: new[] { (VoterId: student3Id, Value: VoteValue.Upvote), (VoterId: student2Id, Value: VoteValue.Upvote) })
                }),
            new(
                Title: "What is the difference between stack and queue?",
                Body: "I understand the definitions, but I struggle to remember when to use each one. Can someone give real-life examples?",
                CourseId: courses["CS201"],
                TagIds: new[] { tags["data-structures"], tags["algorithms"] },
                Status: QuestionStatus.Answered,
                ViewCount: 33,
                AuthorId: student1Id,
                CommentAuthorId: student2Id,
                QuestionComments: new[] { "This is similar to what we discussed in class." },
                QuestionVotes: new[] { (VoterId: student3Id, Value: VoteValue.Upvote) },
                Answers: new[]
                {
                    new AnswerSeed(
                        Body: "A stack is LIFO, like undo actions in an editor. A queue is FIFO, like students waiting in line to submit an assignment.",
                        AuthorId: student2Id,
                        IsAccepted: true,
                        Comments: new[] { "This explanation helped, thank you." },
                        Votes: new[] { (VoterId: student1Id, Value: VoteValue.Upvote) }),
                    new AnswerSeed(
                        Body: "Stacks are useful for backtracking problems like maze solving. Queues are useful for breadth-first traversal and scheduling tasks fairly.",
                        AuthorId: student3Id,
                        IsAccepted: false,
                        Comments: Array.Empty<string>(),
                        Votes: new[] { (VoterId: student2Id, Value: VoteValue.Upvote) })
                }),
            new(
                Title: "What is normalization in database design?",
                Body: "We covered 1NF, 2NF, and 3NF in class. Can someone explain why normalization matters with a simple enrollment example?",
                CourseId: courses["CS301"],
                TagIds: new[] { tags["database-design"], tags["sql"], tags["exam-prep"] },
                Status: QuestionStatus.Answered,
                ViewCount: 29,
                AuthorId: student2Id,
                CommentAuthorId: mentorId,
                QuestionComments: new[] { "The enrollment example made this click for me." },
                QuestionVotes: new[] { (VoterId: student1Id, Value: VoteValue.Upvote), (VoterId: mentorId, Value: VoteValue.Upvote) },
                Answers: new[]
                {
                    new AnswerSeed(
                        Body: "Normalization reduces redundant data and update anomalies. Split repeating groups into separate tables so each fact is stored once, such as moving course details out of an enrollment row.",
                        AuthorId: mentorId,
                        IsAccepted: true,
                        Comments: new[] { "Could you show a before/after table layout?" },
                        Votes: new[] { (VoterId: student2Id, Value: VoteValue.Upvote), (VoterId: student3Id, Value: VoteValue.Upvote) }),
                    new AnswerSeed(
                        Body: "Start by identifying partial and transitive dependencies. If a non-key column depends on only part of a composite key, move it to another table.",
                        AuthorId: student1Id,
                        IsAccepted: false,
                        Comments: Array.Empty<string>(),
                        Votes: new[] { (VoterId: student2Id, Value: VoteValue.Upvote) })
                }),
            new(
                Title: "How does dependency injection work in ASP.NET Core?",
                Body: "I see services registered in Program.cs, but I do not understand how controllers receive them automatically.",
                CourseId: courses["CS370"],
                TagIds: new[] { tags["dotnet"], tags["abp-framework"], tags["software-engineering"] },
                Status: QuestionStatus.Answered,
                ViewCount: 36,
                AuthorId: student3Id,
                CommentAuthorId: student1Id,
                QuestionComments: new[] { "The constructor example helped a lot." },
                QuestionVotes: new[] { (VoterId: mentorId, Value: VoteValue.Upvote) },
                Answers: new[]
                {
                    new AnswerSeed(
                        Body: "ASP.NET Core builds a service container at startup. When a controller is created, the framework resolves constructor parameters from that container based on the registrations you defined.",
                        AuthorId: mentorId,
                        IsAccepted: true,
                        Comments: new[] { "ABP uses the same pattern for application services." },
                        Votes: new[] { (VoterId: student3Id, Value: VoteValue.Upvote), (VoterId: student1Id, Value: VoteValue.Upvote) })
                }),
            new(
                Title: "What is the difference between supervised and unsupervised learning?",
                Body: "CS410 introduced both learning types, but I am struggling to match algorithms to the right category.",
                CourseId: courses["CS410"],
                TagIds: new[] { tags["ai"], tags["machine-learning"], tags["exam-prep"] },
                Status: QuestionStatus.Answered,
                ViewCount: 41,
                AuthorId: student1Id,
                CommentAuthorId: student3Id,
                QuestionComments: new[] { "The labeled vs unlabeled data distinction is clear now." },
                QuestionVotes: new[] { (VoterId: student2Id, Value: VoteValue.Upvote), (VoterId: mentorId, Value: VoteValue.Upvote) },
                Answers: new[]
                {
                    new AnswerSeed(
                        Body: "Supervised learning trains on labeled examples to predict outcomes, such as spam classification. Unsupervised learning finds structure in unlabeled data, such as customer clustering.",
                        AuthorId: mentorId,
                        IsAccepted: true,
                        Comments: new[] { "Regression and classification are supervised tasks." },
                        Votes: new[] { (VoterId: student1Id, Value: VoteValue.Upvote), (VoterId: student2Id, Value: VoteValue.Upvote) }),
                    new AnswerSeed(
                        Body: "If you know the target variable during training, it is supervised. If you are exploring patterns without a target label, it is unsupervised.",
                        AuthorId: student3Id,
                        IsAccepted: false,
                        Comments: Array.Empty<string>(),
                        Votes: new[] { (VoterId: student1Id, Value: VoteValue.Upvote) })
                }),
            new(
                Title: "How do I choose the right data structure for a problem?",
                Body: "When solving algorithm problems I default to arrays, but I know other structures might be better. What should I consider first?",
                CourseId: courses["CS201"],
                TagIds: new[] { tags["data-structures"], tags["algorithms"], tags["exam-prep"] },
                Status: QuestionStatus.Answered,
                ViewCount: 38,
                AuthorId: student2Id,
                CommentAuthorId: mentorId,
                QuestionComments: new[] { "Listing operations by frequency is a great heuristic." },
                QuestionVotes: new[] { (VoterId: student1Id, Value: VoteValue.Upvote) },
                Answers: new[]
                {
                    new AnswerSeed(
                        Body: "List the operations your solution needs most often: fast lookup, ordered traversal, frequent insert/delete at ends, or priority ordering. Match those needs to arrays, hash maps, linked lists, stacks, queues, or heaps.",
                        AuthorId: mentorId,
                        IsAccepted: true,
                        Comments: new[] { "Also consider memory usage and implementation complexity." },
                        Votes: new[] { (VoterId: student2Id, Value: VoteValue.Upvote), (VoterId: student3Id, Value: VoteValue.Upvote) })
                }),
            new(
                Title: "What are functional and non-functional requirements?",
                Body: "For our software engineering project we need to document requirements, but I am unsure how to separate functional from non-functional ones.",
                CourseId: courses["CS330"],
                TagIds: new[] { tags["software-engineering"], tags["exam-prep"] },
                Status: QuestionStatus.Answered,
                ViewCount: 27,
                AuthorId: student3Id,
                CommentAuthorId: student2Id,
                QuestionComments: new[] { "The performance example is easy to remember." },
                QuestionVotes: new[] { (VoterId: student1Id, Value: VoteValue.Upvote), (VoterId: mentorId, Value: VoteValue.Upvote) },
                Answers: new[]
                {
                    new AnswerSeed(
                        Body: "Functional requirements describe what the system must do, such as allowing students to post questions. Non-functional requirements describe quality attributes, such as response time, security, usability, and availability.",
                        AuthorId: student1Id,
                        IsAccepted: true,
                        Comments: new[] { "We should list both types in our SRS document." },
                        Votes: new[] { (VoterId: student3Id, Value: VoteValue.Upvote), (VoterId: mentorId, Value: VoteValue.Upvote) }),
                    new AnswerSeed(
                        Body: "A helpful test: if removing the requirement changes a user-visible feature, it is functional. If it changes how well the system performs that feature, it is non-functional.",
                        AuthorId: mentorId,
                        IsAccepted: false,
                        Comments: Array.Empty<string>(),
                        Votes: new[] { (VoterId: student2Id, Value: VoteValue.Upvote) })
                })
        };
    }

    private sealed record QuestionSeed(
        string Title,
        string Body,
        Guid CourseId,
        Guid[] TagIds,
        QuestionStatus Status,
        int ViewCount,
        Guid AuthorId,
        Guid CommentAuthorId,
        string[] QuestionComments,
        (Guid VoterId, VoteValue Value)[] QuestionVotes,
        AnswerSeed[] Answers);

    private sealed record AnswerSeed(
        string Body,
        Guid AuthorId,
        bool IsAccepted,
        string[] Comments,
        (Guid VoterId, VoteValue Value)[] Votes);
}
