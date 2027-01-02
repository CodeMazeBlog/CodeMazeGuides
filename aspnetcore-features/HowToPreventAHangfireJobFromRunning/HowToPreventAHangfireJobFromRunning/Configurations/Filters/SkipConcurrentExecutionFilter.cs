namespace HowToPreventAHangfireJobFromRunning.Configurations.Filters;

public class SkipConcurrentExecutionFilter : IClientFilter, IApplyStateFilter
{
    private readonly ILogger<SkipConcurrentExecutionFilter> _logger;
    private readonly TimeSpan _lockTimeout = TimeSpan.FromSeconds(5);
    private readonly TimeSpan _fingerprintTimeout = TimeSpan.FromHours(1);

    public SkipConcurrentExecutionFilter(ILogger<SkipConcurrentExecutionFilter> logger)
    {
        _logger = logger;
    }

    public void OnCreating(CreatingContext filterContext)
    {
        if (!filterContext.Job.SkipConcurrentExecution())
        {
            return;
        }

        _logger.LogInformation("Creating job '{JobName}'...", filterContext.Job.Method.Name);

        if (!AddFingerprintIfNotExists(filterContext.Connection, filterContext.Job))
        {
            _logger.LogWarning("Job '{JobName}' is already running, skipping...",
                filterContext.Job.Method.Name);

            filterContext.Canceled = true;
        }
    }

    public void OnCreated(CreatedContext filterContext)
    {
    }

    public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
    {
        if (context.BackgroundJob.Job is not { } job || !job.SkipConcurrentExecution())
        {
            return;
        }

        if (context.NewState is SucceededState or DeletedState or FailedState)
        {
            _logger.LogInformation("Removing fingerprint for job '{JobName}'...", job.Method.Name);

            transaction.RemoveHash(job.GetFingerprintKey());
        }
    }

    public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
    {
    }

    private bool AddFingerprintIfNotExists(IStorageConnection connection, Job job)
    {
        _logger.LogInformation("Adding fingerprint for job '{JobName}'...", job.Method.Name);

        using (connection.AcquireDistributedLock(job.GetFingerprintLockKey(), _lockTimeout))
        {
            var fingerprint = connection.GetAllEntriesFromHash(job.GetFingerprintKey());

            if (fingerprint is not null && fingerprint.ContainsKey("Timestamp") &&
                DateTimeOffset.TryParseExact(
                    fingerprint["Timestamp"], "o", CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out var timestamp) &&
                DateTimeOffset.UtcNow <= timestamp.Add(_fingerprintTimeout))
            {
                _logger.LogInformation("Fingerprint for job '{JobName}' already exists, skipping...", job.Method.Name);

                return false;
            }

            _logger.LogInformation("Fingerprint for job '{JobName}' does not exist, adding...", job.Method.Name);

            connection.SetRangeInHash(job.GetFingerprintKey(), new Dictionary<string, string>
            {
                { "Timestamp", DateTimeOffset.UtcNow.ToString("o", CultureInfo.InvariantCulture) }
            });

            return true;
        }
    }
}