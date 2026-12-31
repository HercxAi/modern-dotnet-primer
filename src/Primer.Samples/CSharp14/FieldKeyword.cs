using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Primer.Samples.CSharp14;

/// <summary>
/// C# 14 <c>field</c> keyword for compiler-synthesized backing fields.
/// Why it matters: you can add validation, trimming, or change notification
/// without declaring a private field and rewriting both accessors.
/// </summary>
public static class FieldKeyword
{
    public static string Example1_NullGuard()
    {
        var model = new MessageModel { Message = "hello" };
        try
        {
            model.Message = null!;
            return "accepted";
        }
        catch (ArgumentNullException)
        {
            return model.Message;
        }
    }

    public static string Example2_NormalizeEmail()
    {
        var model = new MessageModel { Email = "  Ada@Example.COM " };
        return model.Email;
    }

    public static string Example3_LazyConnectionString()
    {
        var model = new MessageModel();
        return model.DisplayName;
    }

    public static string Example4_ChangeNotification()
    {
        var model = new MessageModel();
        string? observed = null;
        model.PropertyChanged += (_, e) => observed = e.PropertyName;
        model.Status = "ready";
        model.Status = "ready";
        return observed ?? "none";
    }

    public static string Before_ExplicitBackingField()
    {
        var model = new ClassicMessage();
        model.Message = "hello";
        return model.Message;
    }
}

public sealed class MessageModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Message
    {
        get;
        set => field = value ?? throw new ArgumentNullException(nameof(value));
    } = string.Empty;

    public string Email
    {
        get;
        set => field = value?.Trim().ToLowerInvariant() ?? string.Empty;
    } = string.Empty;

    public string DisplayName => field ??= "anonymous";

    public string Status
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
        }
    } = string.Empty;
}

file sealed class ClassicMessage
{
    private string _message = string.Empty;

    public string Message
    {
        get => _message;
        set => _message = value ?? throw new ArgumentNullException(nameof(value));
    }
}
