namespace LeaveFlow.Domain.Constants;

public static class DomainConstants
{
    // Employee constraints
    public const int MaxFirstNameLength = 100;
    public const int MaxLastNameLength = 100;
    public const int MaxEmailLength = 256;

    // ASP.NET Core Identity user IDs are strings. 450 matches the default SQL Server column size.
    public const int MaxIdentityUserIdLength = 450;

    // Leave type constraints
    public const int MaxLeaveTypeNameLength = 100;
    public const int MaxLeaveTypeDescriptionLength = 500;

    // Upper bound for any day-based limit on a leave type (one leap year).
    public const int MaxLeaveDaysLimit = 366;

    // Leave request constraints
    public const int MaxLeaveReasonLength = 500;

    // Exception messages
    public const string InvalidResultState = "Invalid result state.";

    public const string FailedResultValueAccess = "Cannot access the value of a failed result.";
}
