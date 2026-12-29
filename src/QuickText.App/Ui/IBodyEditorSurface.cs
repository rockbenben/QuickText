using System;

namespace QuickText.App.Ui;

/// <summary>
/// What <see cref="BodyEditorWindow"/> needs from whichever editor it is hosting. Implemented by
/// BodyEditor (plain text, native TextBox — keeps full Arabic bidi) and CodeEditor (AvalonEdit,
/// syntax highlighting). Exactly one is alive at a time; switching editor types swaps the instance.
/// </summary>
internal interface IBodyEditorSurface
{
    EditorTools Toolbar { get; }
    string Text { get; set; }
    int CaretIndex { get; set; }
    int SelectionStart { get; }
    int SelectionLength { get; }
    void SelectRange(int start, int length);
    void ReplaceSelection(string text);
    bool WrapText { get; set; }
    bool UseVariables { get; set; }
    Func<string, bool>? SnippetExists { get; set; }
    void FocusEditor();
}
