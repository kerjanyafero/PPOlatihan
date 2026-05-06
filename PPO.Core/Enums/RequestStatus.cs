namespace PPO.Core.Enums;

public enum RequestStatus
{
    Draft,
    SubmittedByEmployee,
    VerifiedBySupervisor,
    VerifiedByHrUnit,
    ApprovedByUnitHead,
    VerifiedByCentralHr,
    SubmittedToBkn,
    PertekIssuedByBkn,
    SkIssued,
    Rejected,
    Postponed,
    Cancelled
}
