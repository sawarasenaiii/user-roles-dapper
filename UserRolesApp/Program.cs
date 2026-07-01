using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Npgsql;

string connectionString = "Host=localhost;Port=5432;Database=userroles_db;Username=sawarasenaiii;Password=";

using var connection = new NpgsqlConnection(connectionString);
connection.Open();

Console.WriteLine("=== Task 1: All users and their roles ===");
Console.WriteLine();

string queryUsersWithRoles = @"
    SELECT u.Name AS UserName, u.Email AS UserEmail, r.Name AS RoleName
    FROM Users u
    INNER JOIN UserRoles ur ON u.Id = ur.UserId
    INNER JOIN Roles r ON ur.RoleId = r.Id
    ORDER BY u.Name, r.Name
";

var usersWithRoles = connection.Query<UserRoleRow>(queryUsersWithRoles).ToList();

var groupedByUser = usersWithRoles.GroupBy(row => new { row.UserName, row.UserEmail });

foreach (var userGroup in groupedByUser)
{
    var roles = string.Join(", ", userGroup.Select(row => row.RoleName));
    Console.WriteLine($"User: {userGroup.Key.UserName} ({userGroup.Key.UserEmail})");
    Console.WriteLine($"  Roles: {roles}");
    Console.WriteLine();
}

Console.WriteLine("=== Task 2: Number of users per role ===");
Console.WriteLine();

string queryUserCountPerRole = @"
    SELECT r.Name AS RoleName, COUNT(ur.UserId) AS UserCount
    FROM Roles r
    LEFT JOIN UserRoles ur ON r.Id = ur.RoleId
    GROUP BY r.Id, r.Name
    ORDER BY UserCount DESC, r.Name
";

var roleUserCounts = connection.Query<RoleUserCountRow>(queryUserCountPerRole).ToList();

foreach (var row in roleUserCounts)
{
    Console.WriteLine($"Role: {row.RoleName} — {row.UserCount} user(s)");
}

Console.WriteLine();
Console.WriteLine("Done.");

class UserRoleRow
{
    public string UserName { get; set; } = "";
    public string UserEmail { get; set; } = "";
    public string RoleName { get; set; } = "";
}

class RoleUserCountRow
{
    public string RoleName { get; set; } = "";
    public int UserCount { get; set; }
}
