using Musharaka.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Musharaka.Permissions;

public class MusharakaPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(MusharakaPermissions.GroupName);

        var booksPermission = myGroup.AddPermission(MusharakaPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(MusharakaPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(MusharakaPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(MusharakaPermissions.Books.Delete, L("Permission:Books.Delete"));

        var coursesPermission = myGroup.AddPermission(MusharakaPermissions.Courses.Default, L("Permission:Courses"));
        coursesPermission.AddChild(MusharakaPermissions.Courses.Create, L("Permission:Courses.Create"));
        coursesPermission.AddChild(MusharakaPermissions.Courses.Edit, L("Permission:Courses.Edit"));
        coursesPermission.AddChild(MusharakaPermissions.Courses.Delete, L("Permission:Courses.Delete"));
        var courseResourcesPermission = coursesPermission.AddChild(MusharakaPermissions.Courses.Resources.Default, L("Permission:Courses.Resources"));
        courseResourcesPermission.AddChild(MusharakaPermissions.Courses.Resources.Create, L("Permission:Courses.Resources.Create"));
        courseResourcesPermission.AddChild(MusharakaPermissions.Courses.Resources.Edit, L("Permission:Courses.Resources.Edit"));
        courseResourcesPermission.AddChild(MusharakaPermissions.Courses.Resources.Delete, L("Permission:Courses.Resources.Delete"));

        var tagsPermission = myGroup.AddPermission(MusharakaPermissions.Tags.Default, L("Permission:Tags"));
        tagsPermission.AddChild(MusharakaPermissions.Tags.Create, L("Permission:Tags.Create"));
        tagsPermission.AddChild(MusharakaPermissions.Tags.Edit, L("Permission:Tags.Edit"));
        tagsPermission.AddChild(MusharakaPermissions.Tags.Delete, L("Permission:Tags.Delete"));

        var questionsPermission = myGroup.AddPermission(MusharakaPermissions.Questions.Default, L("Permission:Questions"));
        questionsPermission.AddChild(MusharakaPermissions.Questions.Create, L("Permission:Questions.Create"));
        questionsPermission.AddChild(MusharakaPermissions.Questions.Edit, L("Permission:Questions.Edit"));
        questionsPermission.AddChild(MusharakaPermissions.Questions.Delete, L("Permission:Questions.Delete"));

        var answersPermission = myGroup.AddPermission(MusharakaPermissions.Answers.Default, L("Permission:Answers"));
        answersPermission.AddChild(MusharakaPermissions.Answers.Create, L("Permission:Answers.Create"));
        answersPermission.AddChild(MusharakaPermissions.Answers.Edit, L("Permission:Answers.Edit"));
        answersPermission.AddChild(MusharakaPermissions.Answers.Delete, L("Permission:Answers.Delete"));
        answersPermission.AddChild(MusharakaPermissions.Answers.Accept, L("Permission:Answers.Accept"));

        var votesPermission = myGroup.AddPermission(MusharakaPermissions.Votes.Default, L("Permission:Votes"));
        votesPermission.AddChild(MusharakaPermissions.Votes.Create, L("Permission:Votes.Create"));

        myGroup.AddPermission(MusharakaPermissions.Reputation.Default, L("Permission:Reputation"));

        var commentsPermission = myGroup.AddPermission(MusharakaPermissions.Comments.Default, L("Permission:Comments"));
        commentsPermission.AddChild(MusharakaPermissions.Comments.Create, L("Permission:Comments.Create"));
        commentsPermission.AddChild(MusharakaPermissions.Comments.Edit, L("Permission:Comments.Edit"));
        commentsPermission.AddChild(MusharakaPermissions.Comments.Delete, L("Permission:Comments.Delete"));

        myGroup.AddPermission(MusharakaPermissions.Profile.Default, L("Permission:Profile"));

        myGroup.AddPermission(MusharakaPermissions.Dashboard.Default, L("Permission:Dashboard"));

        myGroup.AddPermission(MusharakaPermissions.Certificates.Default, L("Permission:Certificates"));

        var achievementsPermission = myGroup.AddPermission(MusharakaPermissions.Achievements.Default, L("Permission:Achievements"));
        achievementsPermission.AddChild(MusharakaPermissions.Achievements.Manage, L("Permission:Achievements.Manage"));
        achievementsPermission.AddChild(MusharakaPermissions.Achievements.Create, L("Permission:Achievements.Create"));
        achievementsPermission.AddChild(MusharakaPermissions.Achievements.Edit, L("Permission:Achievements.Edit"));
        achievementsPermission.AddChild(MusharakaPermissions.Achievements.Delete, L("Permission:Achievements.Delete"));

        var certificateRulesPermission = myGroup.AddPermission(MusharakaPermissions.CertificateRules.Default, L("Permission:CertificateRules"));
        certificateRulesPermission.AddChild(MusharakaPermissions.CertificateRules.Manage, L("Permission:CertificateRules.Manage"));
        certificateRulesPermission.AddChild(MusharakaPermissions.CertificateRules.Create, L("Permission:CertificateRules.Create"));
        certificateRulesPermission.AddChild(MusharakaPermissions.CertificateRules.Edit, L("Permission:CertificateRules.Edit"));
        certificateRulesPermission.AddChild(MusharakaPermissions.CertificateRules.Delete, L("Permission:CertificateRules.Delete"));

        var communitiesPermission = myGroup.AddPermission(MusharakaPermissions.Communities.Default, L("Permission:Communities"));
        communitiesPermission.AddChild(MusharakaPermissions.Communities.Create, L("Permission:Communities.Create"));
        communitiesPermission.AddChild(MusharakaPermissions.Communities.Edit, L("Permission:Communities.Edit"));
        communitiesPermission.AddChild(MusharakaPermissions.Communities.Join, L("Permission:Communities.Join"));
        communitiesPermission.AddChild(MusharakaPermissions.Communities.Manage, L("Permission:Communities.Manage"));
        communitiesPermission.AddChild(MusharakaPermissions.Communities.Delete, L("Permission:Communities.Delete"));

        var challengesPermission = myGroup.AddPermission(MusharakaPermissions.Challenges.Default, L("Permission:Challenges"));
        challengesPermission.AddChild(MusharakaPermissions.Challenges.Create, L("Permission:Challenges.Create"));
        challengesPermission.AddChild(MusharakaPermissions.Challenges.Edit, L("Permission:Challenges.Edit"));
        challengesPermission.AddChild(MusharakaPermissions.Challenges.Delete, L("Permission:Challenges.Delete"));
        challengesPermission.AddChild(MusharakaPermissions.Challenges.Join, L("Permission:Challenges.Join"));

        myGroup.AddPermission(MusharakaPermissions.AiAssistant.Default, L("Permission:AiAssistant"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<MusharakaResource>(name);
    }
}
