namespace Taskflow.App.ViewModels.Editors;

/// <summary>Implemented by editor view models hosted in the generic EditorWindow.</summary>
public interface IEditor
{
    /// <summary>Validates the current input. Returns null when valid, otherwise an error message.</summary>
    string? Validate();
}
