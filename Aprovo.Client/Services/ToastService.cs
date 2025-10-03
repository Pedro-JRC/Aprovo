namespace Aprovo.Client.Services;

public record ToastItem(Guid Id, string Message, string Level = "primary");

public class ToastService
{
    public event Action<ToastItem>? OnShow;

    public void Show(string message, string level = "primary") => OnShow?.Invoke(new ToastItem(Guid.NewGuid(), message, level));
    public void Info(string m) => Show(m, "primary");
    public void Success(string m) => Show(m, "success");
    public void Warning(string m) => Show(m, "warning");
    public void Error(string m) => Show(m, "danger");
}
