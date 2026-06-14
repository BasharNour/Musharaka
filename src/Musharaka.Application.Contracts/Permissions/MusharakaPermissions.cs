namespace Musharaka.Permissions;

public static class MusharakaPermissions
{
    public const string GroupName = "Musharaka";


    public static class Books
    {
        public const string Default = GroupName + ".Books";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Courses
    {
        public const string Default = GroupName + ".Courses";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";

        public static class Resources
        {
            public const string Default = Courses.Default + ".Resources";
            public const string Create = Default + ".Create";
            public const string Edit = Default + ".Edit";
            public const string Delete = Default + ".Delete";
        }
    }

    public static class Tags
    {
        public const string Default = GroupName + ".Tags";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Questions
    {
        public const string Default = GroupName + ".Questions";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Answers
    {
        public const string Default = GroupName + ".Answers";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
        public const string Accept = Default + ".Accept";
    }

    public static class Votes
    {
        public const string Default = GroupName + ".Votes";
        public const string Create = Default + ".Create";
    }

    public static class Reputation
    {
        public const string Default = GroupName + ".Reputation";
    }

    public static class Comments
    {
        public const string Default = GroupName + ".Comments";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Profile
    {
        public const string Default = GroupName + ".Profile";
    }

    public static class Dashboard
    {
        public const string Default = GroupName + ".Dashboard";
    }

    public static class Certificates
    {
        public const string Default = GroupName + ".Certificates";
    }

    public static class Achievements
    {
        public const string Default = GroupName + ".Achievements";
        public const string Manage = Default + ".Manage";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class CertificateRules
    {
        public const string Default = GroupName + ".CertificateRules";
        public const string Manage = Default + ".Manage";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Communities
    {
        public const string Default = GroupName + ".Communities";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Join = Default + ".Join";
        public const string Manage = Default + ".Manage";
        public const string Delete = Default + ".Delete";
    }

    public static class Challenges
    {
        public const string Default = GroupName + ".Challenges";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
        public const string Join = Default + ".Join";
    }

    public static class AiAssistant
    {
        public const string Default = GroupName + ".AiAssistant";
    }
}
