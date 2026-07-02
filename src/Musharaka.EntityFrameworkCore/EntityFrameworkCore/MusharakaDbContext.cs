using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Musharaka.Achievements;
using Musharaka.Answers;
using Musharaka.Challenges;
using Musharaka.Comments;
using Musharaka.Communities;
using Musharaka.Courses;
using Musharaka.Questions;
using Musharaka.Reputation;
using Musharaka.Tags;
using Musharaka.Votes;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace Musharaka.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class MusharakaDbContext :
    AbpDbContext<MusharakaDbContext>,
    ITenantManagementDbContext,
    IIdentityDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    public DbSet<Course> Courses { get; set; }

    public DbSet<CourseResource> CourseResources { get; set; }

    public DbSet<Tag> Tags { get; set; }

    public DbSet<Question> Questions { get; set; }

    public DbSet<QuestionTag> QuestionTags { get; set; }

    public DbSet<Answer> Answers { get; set; }

    public DbSet<Vote> Votes { get; set; }

    public DbSet<UserReputation> UserReputations { get; set; }

    public DbSet<UserBadge> UserBadges { get; set; }

    public DbSet<Comment> Comments { get; set; }

    public DbSet<StudyCommunity> StudyCommunities { get; set; }

    public DbSet<StudyCommunityMember> StudyCommunityMembers { get; set; }

    public DbSet<StudyCommunityJoinRequest> StudyCommunityJoinRequests { get; set; }

    public DbSet<CommunityChannel> CommunityChannels { get; set; }

    public DbSet<CommunityPost> CommunityPosts { get; set; }

    public DbSet<CommunityChatMessage> CommunityChatMessages { get; set; }

    public DbSet<CommunityChatAttachment> CommunityChatAttachments { get; set; }

    public DbSet<CommunityResource> CommunityResources { get; set; }

    public DbSet<StudyChallenge> StudyChallenges { get; set; }

    public DbSet<ChallengeParticipant> ChallengeParticipants { get; set; }

    public DbSet<AchievementRule> AchievementRules { get; set; }

    public DbSet<CertificateRule> CertificateRules { get; set; }

    #region Entities from the modules

    /* Notice: We only implemented IIdentityProDbContext and ISaasDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityProDbContext and ISaasDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    // Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }

    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public MusharakaDbContext(DbContextOptions<MusharakaDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureTenantManagement();
        builder.ConfigureBlobStoring();
        
        builder.Entity<Course>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "Courses",
                MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Code).IsRequired().HasMaxLength(32);
            b.Property(x => x.Name).IsRequired().HasMaxLength(128);
            b.Property(x => x.Description).HasMaxLength(512);
            b.HasIndex(x => x.Code).IsUnique();
        });

        builder.Entity<CourseResource>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "CourseResources",
                MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Title).IsRequired().HasMaxLength(128);
            b.Property(x => x.Description).HasMaxLength(512);
            b.Property(x => x.Type).IsRequired();
            b.Property(x => x.Url).IsRequired().HasMaxLength(512);
            b.HasOne<Course>()
                .WithMany()
                .HasForeignKey(x => x.CourseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(x => x.CourseId);
        });

        builder.Entity<Tag>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "Tags",
                MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(64);
            b.Property(x => x.Slug).IsRequired().HasMaxLength(64);
            b.Property(x => x.Description).HasMaxLength(256);
            b.HasIndex(x => x.Slug).IsUnique();
        });

        builder.Entity<Question>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "Questions",
                MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Title).IsRequired().HasMaxLength(256);
            b.Property(x => x.Body).IsRequired().HasMaxLength(8000);
            b.Property(x => x.Status).IsRequired();
            b.Property(x => x.ViewCount).IsRequired().HasDefaultValue(0);
            b.HasOne<Course>()
                .WithMany()
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasMany(x => x.Tags)
                .WithOne()
                .HasForeignKey(x => x.QuestionId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<QuestionTag>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "QuestionTags",
                MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.HasKey(x => new { x.QuestionId, x.TagId });
            b.HasIndex(x => x.TagId);
        });

        builder.Entity<Answer>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "Answers",
                MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Body).IsRequired().HasMaxLength(8000);
            b.Property(x => x.IsAccepted).IsRequired().HasDefaultValue(false);
            b.HasOne<Question>()
                .WithMany(x => x.Answers)
                .HasForeignKey(x => x.QuestionId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(x => x.QuestionId);
        });

        builder.Entity<Vote>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "Votes",
                MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.UserId).IsRequired();
            b.Property(x => x.TargetType).IsRequired();
            b.Property(x => x.Value).IsRequired();
            b.HasOne<Question>()
                .WithMany()
                .HasForeignKey(x => x.QuestionId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasOne<Answer>()
                .WithMany()
                .HasForeignKey(x => x.AnswerId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasIndex(x => new { x.UserId, x.QuestionId })
                .IsUnique()
                .HasFilter("[QuestionId] IS NOT NULL");
            b.HasIndex(x => new { x.UserId, x.AnswerId })
                .IsUnique()
                .HasFilter("[AnswerId] IS NOT NULL");
        });

        builder.Entity<UserReputation>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "UserReputations",
                MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.UserId).IsRequired();
            b.Property(x => x.Score).IsRequired();
            b.HasIndex(x => x.UserId).IsUnique();
        });

        builder.Entity<UserBadge>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "UserBadges",
                MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.UserId).IsRequired();
            b.Property(x => x.BadgeType).IsRequired();
            b.Property(x => x.AwardedAt).IsRequired();
            b.HasIndex(x => new { x.UserId, x.BadgeType }).IsUnique();
        });

        builder.Entity<Comment>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "Comments",
                MusharakaConsts.DbSchema,
                table => table.HasCheckConstraint(
                    "CK_AppComments_OneTarget",
                    "([QuestionId] IS NOT NULL AND [AnswerId] IS NULL) OR ([QuestionId] IS NULL AND [AnswerId] IS NOT NULL)"));
            b.ConfigureByConvention();
            b.Property(x => x.Body).IsRequired().HasMaxLength(1000);
            b.HasOne<Question>()
                .WithMany()
                .HasForeignKey(x => x.QuestionId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasOne<Answer>()
                .WithMany()
                .HasForeignKey(x => x.AnswerId)
                .OnDelete(DeleteBehavior.NoAction);
            b.HasIndex(x => x.QuestionId);
            b.HasIndex(x => x.AnswerId);
        });

        builder.Entity<StudyCommunity>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "StudyCommunities", MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(CommunityConsts.MaxNameLength);
            b.Property(x => x.Description).HasMaxLength(CommunityConsts.MaxDescriptionLength);
            b.Property(x => x.JoinCode).HasMaxLength(CommunityConsts.MaxJoinCodeLength);
            b.Property(x => x.Rules).HasMaxLength(CommunityConsts.MaxRulesLength);
            b.HasMany(x => x.Members)
                .WithOne()
                .HasForeignKey(x => x.CommunityId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CommunityChannel>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "CommunityChannels", MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(CommunityConsts.MaxChannelNameLength);
            b.Property(x => x.Description).HasMaxLength(CommunityConsts.MaxChannelDescriptionLength);
            b.Property(x => x.Type).IsRequired();
            b.HasOne<StudyCommunity>()
                .WithMany()
                .HasForeignKey(x => x.CommunityId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);
            b.HasIndex(x => x.CommunityId);
        });

        builder.Entity<CommunityPost>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "CommunityPosts", MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Title).HasMaxLength(CommunityConsts.MaxPostTitleLength);
            b.Property(x => x.Body).IsRequired().HasMaxLength(CommunityConsts.MaxPostBodyLength);
            b.HasOne<StudyCommunity>()
                .WithMany()
                .HasForeignKey(x => x.CommunityId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);
            b.HasOne<CommunityChannel>()
                .WithMany()
                .HasForeignKey(x => x.ChannelId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);
            b.HasIndex(x => new { x.CommunityId, x.ChannelId });
        });

        builder.Entity<CommunityChatMessage>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "CommunityChatMessages", MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Body).IsRequired().HasMaxLength(CommunityChatConsts.MaxMessageBodyLength);
            b.HasOne<StudyCommunity>()
                .WithMany()
                .HasForeignKey(x => x.CommunityId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);
            b.HasOne<CommunityChannel>()
                .WithMany()
                .HasForeignKey(x => x.ChannelId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);
            b.HasIndex(x => new { x.ChannelId, x.CreationTime });
            b.HasIndex(x => new { x.ChannelId, x.IsPinned, x.PinnedAt });
            b.HasIndex(x => x.ReplyToMessageId);
        });

        builder.Entity<CommunityChatAttachment>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "CommunityChatAttachments", MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.BlobName).IsRequired().HasMaxLength(CommunityChatConsts.MaxBlobNameLength);
            b.Property(x => x.FileName).IsRequired().HasMaxLength(CommunityChatConsts.MaxFileNameLength);
            b.Property(x => x.ContentType).IsRequired().HasMaxLength(CommunityChatConsts.MaxContentTypeLength);
            b.Property(x => x.Kind).IsRequired();
            b.HasOne<CommunityChatMessage>()
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.MessageId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(x => x.MessageId);
            b.HasIndex(x => new { x.CommunityId, x.ChannelId });
        });

        builder.Entity<CommunityResource>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "CommunityResources", MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Title).IsRequired().HasMaxLength(CommunityConsts.MaxResourceTitleLength);
            b.Property(x => x.Url).HasMaxLength(CommunityConsts.MaxResourceUrlLength);
            b.Property(x => x.Description).HasMaxLength(CommunityConsts.MaxResourceDescriptionLength);
            b.Property(x => x.Type).IsRequired();
            b.HasOne<StudyCommunity>()
                .WithMany()
                .HasForeignKey(x => x.CommunityId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);
            b.HasIndex(x => x.CommunityId);
        });

        builder.Entity<StudyCommunityMember>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "StudyCommunityMembers", MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.HasKey(x => new { x.CommunityId, x.UserId });
            b.HasIndex(x => x.UserId);
        });

        builder.Entity<StudyCommunityJoinRequest>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "StudyCommunityJoinRequests", MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Status).IsRequired();
            b.Property(x => x.RequestedAt).IsRequired();
            b.HasOne<StudyCommunity>()
                .WithMany()
                .HasForeignKey(x => x.CommunityId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(x => x.CommunityId);
            b.HasIndex(x => x.UserId);
            b.HasIndex(x => new { x.CommunityId, x.UserId }).IsUnique();
        });

        builder.Entity<StudyChallenge>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "StudyChallenges", MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Title).IsRequired().HasMaxLength(128);
            b.Property(x => x.Description).HasMaxLength(512);
            b.HasMany(x => x.Participants)
                .WithOne()
                .HasForeignKey(x => x.ChallengeId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ChallengeParticipant>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "ChallengeParticipants", MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.HasKey(x => new { x.ChallengeId, x.UserId });
            b.HasIndex(x => x.UserId);
        });

        builder.Entity<AchievementRule>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "AchievementRules", MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Code).IsRequired().HasMaxLength(AchievementConsts.MaxCodeLength);
            b.Property(x => x.Title).IsRequired().HasMaxLength(AchievementConsts.MaxTitleLength);
            b.Property(x => x.Description).IsRequired().HasMaxLength(AchievementConsts.MaxDescriptionLength);
            b.Property(x => x.RequirementText).IsRequired().HasMaxLength(AchievementConsts.MaxRequirementTextLength);
            b.Property(x => x.Icon).IsRequired().HasMaxLength(AchievementConsts.MaxIconLength);
            b.HasIndex(x => x.Code).IsUnique();
        });

        builder.Entity<CertificateRule>(b =>
        {
            b.ToTable(MusharakaConsts.DbTablePrefix + "CertificateRules", MusharakaConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Code).IsRequired().HasMaxLength(AchievementConsts.MaxCodeLength);
            b.Property(x => x.Title).IsRequired().HasMaxLength(AchievementConsts.MaxTitleLength);
            b.Property(x => x.Description).IsRequired().HasMaxLength(AchievementConsts.MaxDescriptionLength);
            b.Property(x => x.RequirementText).IsRequired().HasMaxLength(AchievementConsts.MaxRequirementTextLength);
            b.Property(x => x.Level).IsRequired().HasMaxLength(AchievementConsts.MaxLevelLength);
            b.Property(x => x.Icon).IsRequired().HasMaxLength(AchievementConsts.MaxIconLength);
            b.HasIndex(x => x.Code).IsUnique();
        });

        /* Configure your own tables/entities inside here */

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(MusharakaConsts.DbTablePrefix + "YourEntities", MusharakaConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});
    }
}
