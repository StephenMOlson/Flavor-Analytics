namespace FlavorAnalytics.Infrastructure.Helpers;

public class RetryHelper
{
    public static async Task<T> ExecuteWithRetryAsync<T>(
        Func<Task<T>> operation,
        int maxAttempts = 4,
        int delayMs = 2000,
        Action<int, Exception>? onRetry = null)
    {
        var attempt = 0;
        while (true)
        {
            try
            {
                attempt++;
                return await operation();
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                onRetry?.Invoke(attempt, ex);
                await Task.Delay(delayMs);
            }
        }
    }

    public static async Task ExecuteWithRetryAsync(
        Func<Task> operation,
        int maxAttempts = 4,
        int delayMs = 2000,
        Action<int, Exception>? onRetry = null)
    {
        var attempt = 0;
        while (true)
        {
            try
            {
                attempt++;
                await operation();
                return;
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                onRetry?.Invoke(attempt, ex);
                await Task.Delay(delayMs);
            }
        }
    }
}
