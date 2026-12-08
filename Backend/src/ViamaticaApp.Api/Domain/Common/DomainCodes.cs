namespace ViamaticaApp.Api.Domain.Common;

public static class RoleNames
{
    public const string Admin = "ADMIN", Manager = "GESTOR", Cashier = "CAJERO";
}

public static class UserStatusCodes
{
    public const string Active = "ACT", Pending = "PEN", Blocked = "BLO", Inactive = "INA";
}

public static class ContractStatusCodes
{
    public const string Active = "VIG", Replaced = "SUS", Renewal = "REN", Cancelled = "CAN";
}

public static class AttentionStatusIds
{
    public const int Pending = 1, Attended = 2;
}