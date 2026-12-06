using System.Windows.Input;

namespace TextEditor;

public class CaretCommands
{
    public static readonly RoutedUICommand MoveRightByCharacter = new RoutedUICommand("按字符右移", "MoveRightByCharacter", typeof(CaretCommands), new InputGestureCollection{ new KeyGesture(Key.Right) });
    public static readonly RoutedUICommand MoveLeftByCharacter  = new RoutedUICommand("按字符左移", "MoveLeftByCharacter",  typeof(CaretCommands), new InputGestureCollection{ new KeyGesture(Key.Left) });
    public static readonly RoutedUICommand MoveRightByWord = new RoutedUICommand("按单词右移", "MoveRightByWord", typeof(CaretCommands), new InputGestureCollection{ new KeyGesture(Key.Right, ModifierKeys.Control) });
    public static readonly RoutedUICommand MoveLeftByWord  = new RoutedUICommand("按单词左移", "MoveLeftByWord",  typeof(CaretCommands), new InputGestureCollection{ new KeyGesture(Key.Left,  ModifierKeys.Control) });
    public static readonly RoutedUICommand MoveToLineEnd   = new RoutedUICommand("移至行末", "MoveToLineEnd",   typeof(CaretCommands), new InputGestureCollection{ new KeyGesture(Key.End) });
    public static readonly RoutedUICommand MoveToLineStart = new RoutedUICommand("移至行首", "MoveToLineStart", typeof(CaretCommands), new InputGestureCollection{ new KeyGesture(Key.Home) });
    public static readonly RoutedUICommand MoveDownByLine = new RoutedUICommand("按行下移", "MoveDownByLine", typeof(CaretCommands), new InputGestureCollection{ new KeyGesture(Key.Down) });
    public static readonly RoutedUICommand MoveUpByLine   = new RoutedUICommand("按行上移", "MoveUpByLine",   typeof(CaretCommands), new InputGestureCollection{ new KeyGesture(Key.Up) });
    public static readonly RoutedUICommand MoveToDocumentEnd   = new RoutedUICommand("移至文件末尾", "MoveToDocumentEnd",   typeof(CaretCommands), new InputGestureCollection{ new KeyGesture(Key.End, ModifierKeys.Control) });
    public static readonly RoutedUICommand MoveToDocumentStart = new RoutedUICommand("移至文件开头", "MoveToDocumentStart", typeof(CaretCommands), new InputGestureCollection{ new KeyGesture(Key.Home, ModifierKeys.Control) });
}
public class EditCommands
{
    public static readonly RoutedUICommand Undo  = new RoutedUICommand("撤销", "Undo", typeof(EditCommands), new InputGestureCollection{ new KeyGesture(Key.Z, ModifierKeys.Control) });
    public static readonly RoutedUICommand Redo  = new RoutedUICommand("重做", "Redo", typeof(EditCommands), new InputGestureCollection{ new KeyGesture(Key.Y, ModifierKeys.Control) });
    public static readonly RoutedUICommand Cut   = new RoutedUICommand("剪切", "Cut",   typeof(EditCommands), new InputGestureCollection{ new KeyGesture(Key.X, ModifierKeys.Control), new KeyGesture(Key.Delete, ModifierKeys.Control) });
    public static readonly RoutedUICommand Copy  = new RoutedUICommand("复制", "Copy",  typeof(EditCommands), new InputGestureCollection{ new KeyGesture(Key.C, ModifierKeys.Control), new KeyGesture(Key.Insert, ModifierKeys.Control) });
    public static readonly RoutedUICommand Paste = new RoutedUICommand("粘贴", "Paste", typeof(EditCommands), new InputGestureCollection{ new KeyGesture(Key.V, ModifierKeys.Control), new KeyGesture(Key.Insert, ModifierKeys.Shift) });
    public static readonly RoutedUICommand Find    = new RoutedUICommand("查找", "Find",    typeof(EditCommands), new InputGestureCollection{ new KeyGesture(Key.F, ModifierKeys.Control), });
    public static readonly RoutedUICommand Replace = new RoutedUICommand("替换", "Replace", typeof(EditCommands), new InputGestureCollection{ new KeyGesture(Key.R, ModifierKeys.Control), });
    public static readonly RoutedUICommand Jump = new RoutedUICommand("跳转", "Jump", typeof(EditCommands), new InputGestureCollection{ new KeyGesture(Key.G, ModifierKeys.Control), });
}
public class FileCommands
{
    public static readonly RoutedUICommand Open = new RoutedUICommand("打开", "Open", typeof(FileCommands), new InputGestureCollection{ new KeyGesture(Key.O, ModifierKeys.Control), });
    public static readonly RoutedUICommand Save = new RoutedUICommand("保存", "Save", typeof(FileCommands), new InputGestureCollection{ new KeyGesture(Key.S, ModifierKeys.Control), });
    public static readonly RoutedUICommand Close = new RoutedUICommand("关闭", "Close", typeof(FileCommands), new InputGestureCollection{ new KeyGesture(Key.W, ModifierKeys.Control), });
}
public class FormatCommands
{
    public static readonly RoutedUICommand Upper = new RoutedUICommand("大写", "Upper", typeof(FormatCommands), new InputGestureCollection{ new KeyGesture(Key.U, ModifierKeys.Control), });
    public static readonly RoutedUICommand Lower = new RoutedUICommand("小写", "Lower", typeof(FormatCommands), new InputGestureCollection{ new KeyGesture(Key.L, ModifierKeys.Control), });
    public static readonly RoutedUICommand Indent       = new RoutedUICommand("延伸",    "Indent",       typeof(FormatCommands), new InputGestureCollection{ new KeyGesture(Key.Space, ModifierKeys.Control), });
    public static readonly RoutedUICommand Dedent       = new RoutedUICommand("收缩",    "Dedent",       typeof(FormatCommands), new InputGestureCollection{ new KeyGesture(Key.Space, ModifierKeys.Shift), });
    public static readonly RoutedUICommand IndentRegion = new RoutedUICommand("区域延伸", "IndentRegion", typeof(FormatCommands), new InputGestureCollection{ new KeyGesture(Key.OemCloseBrackets, ModifierKeys.Control, "Ctrl+]"), });
    public static readonly RoutedUICommand DedentRegion = new RoutedUICommand("区域收缩", "DedentRegion", typeof(FormatCommands), new InputGestureCollection{ new KeyGesture(Key.OemOpenBrackets,  ModifierKeys.Control, "Ctrl+["), });
}
public class ReplacementCommands
{
    public static readonly RoutedCommand Replace    = new RoutedCommand("Replace",    typeof(ReplacementCommands), new InputGestureCollection{ new KeyGesture(Key.Enter, ModifierKeys.Control), });
    public static readonly RoutedCommand ReplaceAll = new RoutedCommand("ReplaceAll", typeof(ReplacementCommands), new InputGestureCollection{ new KeyGesture(Key.Enter, ModifierKeys.Control | ModifierKeys.Shift), });
}
public class SearchCommands
{
    public static readonly RoutedCommand FindPrevious = new RoutedCommand("FindPrevious", typeof(SearchCommands), new InputGestureCollection{ new KeyGesture(Key.Up,    ModifierKeys.Control), });
    public static readonly RoutedCommand FindNext     = new RoutedCommand("FindNext",     typeof(SearchCommands), new InputGestureCollection{ new KeyGesture(Key.Down,  ModifierKeys.Control), });
}
public class SelectionCommands
{
    public static readonly RoutedUICommand SelectRightByCharacter = new RoutedUICommand("按字符向右拓展选区", "SelectRightByCharacter", typeof(SelectionCommands), new InputGestureCollection{ new KeyGesture(Key.Right, ModifierKeys.Shift) });
    public static readonly RoutedUICommand SelectLeftByCharacter  = new RoutedUICommand("按字符向左拓展选区", "SelectLeftByCharacter",  typeof(SelectionCommands), new InputGestureCollection{ new KeyGesture(Key.Left, ModifierKeys.Shift) });
    public static readonly RoutedUICommand SelectRightByWord = new RoutedUICommand("按单词向右拓展选区", "SelectRightByWord", typeof(SelectionCommands), new InputGestureCollection{ new KeyGesture(Key.Right, ModifierKeys.Control | ModifierKeys.Shift) });
    public static readonly RoutedUICommand SelectLeftByWord  = new RoutedUICommand("按单词向左拓展选区", "SelectLeftByWord",  typeof(SelectionCommands), new InputGestureCollection{ new KeyGesture(Key.Left, ModifierKeys.Control | ModifierKeys.Shift) });
    public static readonly RoutedUICommand SelectToLineEnd   = new RoutedUICommand("拓展选区至行末", "SelectToLineEnd",   typeof(SelectionCommands), new InputGestureCollection{ new KeyGesture(Key.End, ModifierKeys.Shift) });
    public static readonly RoutedUICommand SelectToLineStart = new RoutedUICommand("拓展选区至行首", "SelectToLineStart", typeof(SelectionCommands), new InputGestureCollection{ new KeyGesture(Key.Home, ModifierKeys.Shift) });
    public static readonly RoutedUICommand SelectDownByLine = new RoutedUICommand("按行向下拓展选区", "SelectDownByLine", typeof(SelectionCommands), new InputGestureCollection{ new KeyGesture(Key.Down, ModifierKeys.Shift) });
    public static readonly RoutedUICommand SelectUpByLine   = new RoutedUICommand("按行向上拓展选区", "SelectUpByLine",   typeof(SelectionCommands), new InputGestureCollection{ new KeyGesture(Key.Up, ModifierKeys.Shift) });
}
