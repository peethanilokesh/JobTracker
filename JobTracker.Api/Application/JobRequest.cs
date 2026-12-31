using System.ComponentModel.DataAnnotations;
using JobTracker.Api.Domain;

namespace JobTracker.Api.Application;

public record JobRequest(
    [Required, MaxLength(200)] string Company,
    [Required, MaxLength(200)] string Position,
    [Required] DateOnly? AppliedOn,
    [EnumDataType(typeof(JobStatus))] JobStatus Status = JobStatus.Applied);

