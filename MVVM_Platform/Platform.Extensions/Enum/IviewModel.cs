
namespace Platform.Extensions.Enum
{
    public interface IviewModel
    {
        string? Title { get; set; }

        EDialogResult DialogResult { get; protected set; }
    }
}
