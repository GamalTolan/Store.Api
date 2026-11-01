namespace Store.Domain.Constans;

public class Roles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Admin = "Admin";
    public const string User = "User";

    public static IReadOnlyList<string> All = [SuperAdmin, Admin, User];

}
