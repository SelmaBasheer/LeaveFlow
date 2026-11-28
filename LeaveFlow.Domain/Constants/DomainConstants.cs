namespace LeaveFlow.Domain.Constants;

public static class DomainConstants
{
    // Employee constraints
    public const int MaxFirstNameLength = 100;
    public const int MaxLastNameLength = 100;
    public const int MaxEmailLength = 256;
    public const int MaxKeycloakUserIdLength = 100;

    // Leave type constraints
    public const int MaxLeaveTypeNameLength = 100;
    public const int MaxLeaveTypeDescriptionLength = 500;

    // Leave request constraints
    public const int MaxLeaveReasonLength = 500;

    // Exception messages
    public const string InvalidResultState = "Invalid result state.";

    public const string FailedResultValueAccess = "Cannot access the value of a failed result.";
}
