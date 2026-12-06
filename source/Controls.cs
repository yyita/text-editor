namespace TextEditor.Controls;

public class MainMenu : System.Windows.Controls.Menu
{
    public MainMenu(TextEditor.Controls.TabControl tabControl)
    {
        this.Items.Add(this.FileMenu_Build(tabControl));
        this.Items.Add(this.EditMenu_Build(tabControl));
        this.Items.Add(this.FormatMenu_Build());
    }
    private System.Windows.Controls.MenuItem FileMenu_Build( TextEditor.Controls.TabControl tabControl )
    {
        var menu = new System.Windows.Controls.MenuItem{ Header = "文件" };
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.FileCommands.Open,  CommandTarget = tabControl });
        menu.Items.Add(new System.Windows.Controls.Separator());
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.FileCommands.Save,  CommandTarget = tabControl });
        menu.Items.Add(new System.Windows.Controls.Separator());
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.FileCommands.Close, CommandTarget = tabControl });
        return menu;
    }
    private System.Windows.Controls.MenuItem EditMenu_Build( TextEditor.Controls.TabControl tabControl )
    {
        var menu = new System.Windows.Controls.MenuItem{ Header = "编辑" };
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.EditCommands.Undo });
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.EditCommands.Redo });
        menu.Items.Add(new System.Windows.Controls.Separator());
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.EditCommands.Cut });
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.EditCommands.Copy });
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.EditCommands.Paste });
        menu.Items.Add(new System.Windows.Controls.Separator());
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.EditCommands.Find,    CommandTarget = tabControl });
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.EditCommands.Replace, CommandTarget = tabControl });
        menu.Items.Add(new System.Windows.Controls.Separator());
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.EditCommands.Jump });
        return menu;
    }
    private System.Windows.Controls.MenuItem FormatMenu_Build()
    {
        var menu = new System.Windows.Controls.MenuItem{ Header = "格式" };
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.FormatCommands.Upper });
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.FormatCommands.Lower });
        menu.Items.Add(new System.Windows.Controls.Separator());
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.FormatCommands.Indent });
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.FormatCommands.Dedent });
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.FormatCommands.IndentRegion });
        menu.Items.Add(new System.Windows.Controls.MenuItem{ Command = TextEditor.FormatCommands.DedentRegion });
        return menu;
    }
}
public class StatusBar : System.Windows.Controls.Primitives.StatusBar
{
    public StatusBar()
    {
        this.Items.Add(BuildCoordinatesArea());
        this.Items.Add(BuildCodingArea());
        this.Items.Add(BuildRightSeparator());
        this.Items.Add(BuildLineBreakArea());
        this.Items.Add(BuildRightSeparator());
        this.Items.Add(BuildTextModeArea());

        this.Coordinates = TextEditor.Controls.StatusBar.DefaultCoordinates;
        this.TextMode = TextEditor.Controls.StatusBar.DefaultTextMode;
        this.LineBreak = TextEditor.Controls.StatusBar.DefaultLineBreak;
        this.Coding = TextEditor.Controls.StatusBar.DefaultCoding;
    }
    private static (Int32, Int32, Int32, Int32) DefaultCoordinates = (0, 1, 0, 1);
    private static TextEditor.TextMode DefaultTextMode = TextEditor.TextMode.Insert;
    private static String DefaultLineBreak = Environment.NewLine;
    private static System.Text.Encoding DefaultCoding = new System.Text.UTF8Encoding();
    private System.Windows.Controls.TextBlock? CoordinatesTextBlock;
    private System.Windows.Controls.TextBlock? TextModeTextBlock;
    private System.Windows.Controls.TextBlock? LineBreakTextBlock;
    private System.Windows.Controls.TextBlock? CodingTextBlock;
    public (Int32, Int32, Int32, Int32) Coordinates
    {
        get;
        set
        {
            var (row, rowCount, column, columnCount) = value;
            this.CoordinatesTextBlock!.Text = $"第 {row + 1} 行，共 {rowCount} 行；第 {column + 1} 列，共 {columnCount} 列";
            field = value;
        }
    }
    public TextEditor.TextMode TextMode
    {
        get;
        set
        {
            string displayText;
            if      (value == TextEditor.TextMode.Insert)    { displayText = "插入"; }
            else if (value == TextEditor.TextMode.Overwrite) { displayText = "覆写"; }
            else                                             { displayText = "只读"; }
            this.TextModeTextBlock!.Text = displayText;
            field = value;
        }
    }
    public string LineBreak
    {
        get;
        set
        {
            string displayText;
            if      (value == "\r\n") { displayText = "CRLF"; }
            else if (value == "\n")   { displayText = "LF"; }
            else { throw new ArgumentException("Only accept '\r\n' and '\n'."); }
            this.LineBreakTextBlock!.Text = displayText;
            field = value;
        }
    }
    public System.Text.Encoding Coding
    {
        get;
        set
        {
            this.CodingTextBlock!.Text = value.EncodingName;
            field = value;
        }
    }
    private System.Windows.Controls.Separator BuildRightSeparator()
    {
        var separator = new System.Windows.Controls.Separator
        {
            HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
            Margin = new System.Windows.Thickness(2D, 0D, 2D, 0D)
        };
        System.Windows.Controls.DockPanel.SetDock(separator, System.Windows.Controls.Dock.Right);
        return separator;
    }
    private System.Windows.Controls.Primitives.StatusBarItem BuildCoordinatesArea()
    {
        this.CoordinatesTextBlock = new System.Windows.Controls.TextBlock();
        return new System.Windows.Controls.Primitives.StatusBarItem
        {
            Content = this.CoordinatesTextBlock,
            Margin = new System.Windows.Thickness(2D, 0D, 2D, 0D)
        };
    }
    private System.Windows.Controls.Primitives.StatusBarItem BuildTextModeArea()
    {
        this.TextModeTextBlock = new System.Windows.Controls.TextBlock{ Text = "插入" };
        var statusBarItem = new System.Windows.Controls.Primitives.StatusBarItem
        {
            Content = this.TextModeTextBlock,
            HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
            Margin = new System.Windows.Thickness(2D, 0D, 2D, 0D)
        };
        System.Windows.Controls.DockPanel.SetDock(statusBarItem, System.Windows.Controls.Dock.Right);
        return statusBarItem;
    }
    private System.Windows.Controls.Primitives.StatusBarItem BuildLineBreakArea()
    {
        this.LineBreakTextBlock = new System.Windows.Controls.TextBlock();
        var statusBarItem = new System.Windows.Controls.Primitives.StatusBarItem
        {
            Content = this.LineBreakTextBlock,
            HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
            Margin = new System.Windows.Thickness(2D, 0D, 2D, 0D)
        };
        System.Windows.Controls.DockPanel.SetDock(statusBarItem, System.Windows.Controls.Dock.Right);
        return statusBarItem;
    }
    private System.Windows.Controls.Primitives.StatusBarItem BuildCodingArea()
    {
        this.CodingTextBlock = new System.Windows.Controls.TextBlock();
        var statusBarItem = new System.Windows.Controls.Primitives.StatusBarItem
        {
            Content = this.CodingTextBlock,
            Margin = new System.Windows.Thickness(2D, 0D, 2D, 0D)
        };
        System.Windows.Controls.DockPanel.SetDock(statusBarItem, System.Windows.Controls.Dock.Right);
        return statusBarItem;
    }
}
public class TabControl : System.Windows.Controls.TabControl
{
    static TabControl()
    {
        System.Windows.Input.CommandManager.RegisterClassCommandBinding(typeof(TextEditor.Controls.TabControl), new System.Windows.Input.CommandBinding(TextEditor.FileCommands.Save,  Save_Execute,  Save_CanExecute));
        System.Windows.Input.CommandManager.RegisterClassCommandBinding(typeof(TextEditor.Controls.TabControl), new System.Windows.Input.CommandBinding(TextEditor.FileCommands.Close, Close_Execute, Close_CanExecute));
    }
    public TabControl()
    {
        this.AllowDrop = true;
        this.Loaded += OnLoaded;
    }
    private static void Save_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        if (evt.OriginalSource is TextEditor.Controls.TabControl tabControl)
            ((TextEditor.Controls.TabItem) tabControl.SelectedItem).Save();
    }
    private static void Save_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs evt)
    {
        if (evt.OriginalSource is TextEditor.Controls.TabControl tabControl)
        {
            TabItem? selectedItem = tabControl.SelectedItem as TabItem;
            evt.CanExecute = selectedItem != null && selectedItem.IsDirty;
        }
    }
    private static void Close_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        if (evt.OriginalSource is TextEditor.Controls.TabControl tabControl)
            tabControl.CloseTab( (TextEditor.Controls.TabItem) tabControl.SelectedItem );
    }
    private static void Close_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs evt)
    {
        if (evt.OriginalSource is TextEditor.Controls.TabControl tabControl && tabControl.SelectedItem != null)
            evt.CanExecute = true;
    }
    protected override void OnPreviewDragOver(System.Windows.DragEventArgs evt)
    {
        if (!evt.Data.GetDataPresent(System.Windows.DataFormats.FileDrop, true))
            return;
        var filePaths = evt.Data.GetData(System.Windows.DataFormats.FileDrop, true) as string[];
        evt.Effects = filePaths!.All(filePath => System.IO.File.Exists(filePath)) ? System.Windows.DragDropEffects.Copy
                                                                                  : System.Windows.DragDropEffects.None;
        evt.Handled = true;
    }
    protected override void OnPreviewDrop(System.Windows.DragEventArgs evt)
    {
        if (!evt.Data.GetDataPresent(System.Windows.DataFormats.FileDrop, true))
            return;
        System.Windows.Window.GetWindow(this).Activate();
        var filePaths = evt.Data.GetData(System.Windows.DataFormats.FileDrop, true) as string[];
        this.New(filePaths!);
        evt.Handled = true;
    }
    private void OnLoaded(object sender, System.Windows.RoutedEventArgs evt)
    {
        this.MouseDown += this.OnMiddleButtonPressed;
    }
    private void OnMiddleButtonPressed(object sender, System.Windows.Input.MouseButtonEventArgs evt)
    {
        if (evt.MiddleButton != System.Windows.Input.MouseButtonState.Pressed || evt.Handled)
            return;
        if (evt.Source is TextEditor.Controls.TabItem tab)
            this.CloseTab(tab);
    }
    public void CloseTab(TextEditor.Controls.TabItem tab)
    {
        tab.CleanUp();
        this.Items.Remove(tab);
    }
    public TextEditor.Controls.TabItem? TryGetTabItem(string filePath)
    {
        foreach (TextEditor.Controls.TabItem existing in this.Items)
            if (existing.FilePath == filePath)
                return existing;
        return null;
    }
    public void New(string[] filePaths)
    {
        if (filePaths.Length == 1)
        {
            var filePath = filePaths[0];
            var tabItem = this.TryGetTabItem(filePath);
            if (tabItem == null)
            {
                tabItem = new TextEditor.Controls.TabItem(filePath);
                this.Items.Add(tabItem);
                this.SelectedItem = tabItem;
            }
            else
            {
                if (tabItem == this.SelectedItem)
                    System.Windows.MessageBox.Show(System.Windows.Window.GetWindow(this), "当前已选中对应标签页，未对其进行重载。");
                else
                    this.SelectedItem = tabItem;
            }
        }
        else
        {
            TextEditor.Controls.TabItem? firstNewTab = null;
            var newTabFiles = new List<String>();
            var existingTabItemFiles = new List<String>();
            foreach (string filePath in filePaths)
            {
                var tabItem = this.TryGetTabItem(filePath);
                if (tabItem == null)
                {
                    tabItem = new TextEditor.Controls.TabItem(filePath);
                    this.Items.Add(tabItem);
                    firstNewTab ??= tabItem;
                    newTabFiles.Add(filePath);
                }
                else existingTabItemFiles.Add(filePath);
            }
            if (firstNewTab != null)
                this.SelectedItem = firstNewTab;
            if (existingTabItemFiles.Count > 0)
            {
                var messages = new System.Text.StringBuilder();
                if (newTabFiles.Count > 0)
                    messages.Append($"已加载以下 {newTabFiles.Count} 个文件：\n{String.Join('\n', newTabFiles)}\n");
                messages.Append($"未重载以下 {existingTabItemFiles.Count} 个文件：\n{String.Join('\n', existingTabItemFiles)}");
                System.Windows.MessageBox.Show(System.Windows.Window.GetWindow(this), messages.ToString());
            }
        }
    }
}
public class TabItem : System.Windows.Controls.TabItem
{
    public TabItem(string filePath)
    {
        this.Header = new System.Windows.Controls.TextBlock
        {
            IsHitTestVisible = false
        };
        this.Content = this.BuildGridLayout();

        this.FilePath = filePath;

        var attributes = System.IO.File.GetAttributes(filePath);
        if( (attributes & System.IO.FileAttributes.ReadOnly) > 0 )
        {
            this.EditBox.IsReadOnly = true;
            this.StatusBar.TextMode = TextEditor.TextMode.ReadOnly;
        }

        this.FileStream = new System.IO.FileStream
        (
            filePath,
            System.IO.FileMode.Open,
            System.IO.FileAccess.ReadWrite,
            System.IO.FileShare.Read
        );
        this.EditBox.BeginChange();
        using ( var reader = new System.IO.StreamReader(
            this.FileStream, new System.Text.UTF8Encoding(),
            detectEncodingFromByteOrderMarks: false,
            bufferSize: 1024, leaveOpen: true) )
        {
            string? line;
            while ( (line = reader.ReadLine()) != null )
                this.EditBox.AppendText($"{line}{Environment.NewLine}");
        }
        this.EditBox.EndChange();

        this.RawData = this.EditBox.Text;

        this.Loaded += this.OnLoaded;
    }
    private TextEditor.Controls.TextBox PathBox = null!;
    private String RawData = null!;
    private TextEditor.Controls.StatusBar StatusBar = null!;
    public System.IO.FileStream? FileStream = null;
    public TextEditor.Controls.TextBox EditBox = null!;
    public String FilePath
    {
        get
        {
            return this.PathBox.Text;
        }
        private set
        {
            this.Title = System.IO.Path.GetFileName(value);
            this.PathBox.Text = value;
        }
    }
    public Boolean IsDirty
    {
        get
        {
            return this.RawData != this.EditBox.Text;
        }
    }
    public String Title
    {
        get
        {
            return ((System.Windows.Controls.TextBlock) this.Header).Text;
        }
        set
        {
            ((System.Windows.Controls.TextBlock) this.Header).Text = value;
        }
    }
    private System.Windows.Controls.Grid BuildGridLayout()
    {
        var gridLayout = new System.Windows.Controls.Grid();
        gridLayout.RowDefinitions.Add(new System.Windows.Controls.RowDefinition{ Height = System.Windows.GridLength.Auto });
        gridLayout.RowDefinitions.Add(new System.Windows.Controls.RowDefinition{ Height = new System.Windows.GridLength(1D, System.Windows.GridUnitType.Star) });
        gridLayout.RowDefinitions.Add(new System.Windows.Controls.RowDefinition{ Height = System.Windows.GridLength.Auto });

        this.PathBox = this.BuildPathBox();
        System.Windows.Controls.Grid.SetRow(this.PathBox, 0);
        System.Windows.Controls.Grid.SetColumn(this.PathBox, 0);
        gridLayout.Children.Add(this.PathBox);

        this.EditBox = this.BuildEditBox();
        System.Windows.Controls.Grid.SetRow(this.EditBox, 1);
        System.Windows.Controls.Grid.SetColumn(this.EditBox, 0);
        gridLayout.Children.Add(this.EditBox);

        this.StatusBar = new TextEditor.Controls.StatusBar();
        System.Windows.Controls.Grid.SetRow(this.StatusBar, 2);
        System.Windows.Controls.Grid.SetColumn(this.StatusBar, 0);
        gridLayout.Children.Add(this.StatusBar);

        return gridLayout;
    }
    private TextEditor.Controls.TextBox BuildPathBox()
    {
        return new TextEditor.Controls.TextBox
        {
            BorderThickness = new System.Windows.Thickness(0D),
            IsReadOnly = true,
            TabIndex = 1,
        };
    }
    private TextEditor.Controls.TextBox BuildEditBox()
    {
        return new TextEditor.Controls.TextBox
        {
            AcceptsReturn = true,
            TextWrapping = System.Windows.TextWrapping.NoWrap,
            VerticalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Visible,
            HorizontalScrollBarVisibility = System.Windows.Controls.ScrollBarVisibility.Visible,
            FontFamily = new System.Windows.Media.FontFamily( "Fira Code" ),
            FontSize = 16D,
            TabIndex = 0,  // 将 Tab 序提至最前，使切换至当前选项卡时的自动焦点落至自身
        };
    }
    private void OnLoaded(object sender, System.Windows.RoutedEventArgs evt)
    {
        if (this.EditBox.IsVisible)
            this.EditBox.Focus();
        this.EditBox.TextChanged += this.EditBox_OnTextChanged;
        this.EditBox.SelectionChanged += (object sender, System.Windows.RoutedEventArgs evt) =>
        {
            this.UpdateStatusBar();
        };
        this.EditBox.PreviewKeyDown += (object sender, System.Windows.Input.KeyEventArgs evt) =>
        {
            if (evt.Key == System.Windows.Input.Key.Insert)
            {
                if (this.StatusBar.TextMode == TextEditor.TextMode.Insert)
                    this.StatusBar.TextMode = TextEditor.TextMode.Overwrite;
                else
                    this.StatusBar.TextMode = TextEditor.TextMode.Insert;
            }
        };
        this.UpdateStatusBar();
    }
    private void UpdateStatusBar()
    {
        var editBox = this.EditBox;
        var (row, column) = editBox.GetCoordinatesFromCharacterIndex(editBox.CaretIndex);
        this.StatusBar.Coordinates = (row,  editBox.LineCount, column,  editBox.CountColumn(row));
    }
    private void EditBox_OnTextChanged(object sender, System.Windows.Controls.TextChangedEventArgs evt)
    {
        var title = this.Title;

        if (this.IsDirty)
        {
            if (!title.StartsWith("*"))
                this.Title = $"*{title}";
        }
        else if (title.StartsWith("*"))
            this.Title = title.Substring(1);
    }
    public void CleanUp()
    {
        this.FileStream?.Dispose();
    }
    public void Save()
    {
        if (this.IsDirty && this.FileStream != null)
        {
            var editBox = this.EditBox;
            var fileStream = this.FileStream;

            byte[] bytes = this.StatusBar.Coding.GetBytes(editBox.Text);
            fileStream.Seek(0, System.IO.SeekOrigin.Begin);
            fileStream.Write(bytes, 0, bytes.Length);
            fileStream.SetLength(bytes.Length);
            fileStream.Flush();

            this.RawData = editBox.Text;
            this.Title = this.Title.Substring(1);
        }
    }
}
public class TextBox : System.Windows.Controls.TextBox
{
    public TextBox()
    {
        this.IsInactiveSelectionHighlightEnabled = true;
        this.Style = this.BuildStyle();
        this.BindingCommands();
    }
    public Int32 IndentWidth = 4;
    public Int32 SelectionEnd
    {
        get
        {
            return this.SelectionStart + this.SelectionLength;
        }
    }
    private static void Indent_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        ((TextEditor.Controls.TextBox) sender).Indent(TextEditor.Direction.Forward);
    }
    private static void Dedent_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        ((TextEditor.Controls.TextBox) sender).Indent(TextEditor.Direction.Backward);
    }
    private static void IndentRegion_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        ((TextEditor.Controls.TextBox) sender).IndentRegion(TextEditor.Direction.Forward);
    }
    private static void DedentRegion_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        ((TextEditor.Controls.TextBox) sender).IndentRegion(TextEditor.Direction.Backward);
    }
    private static void Focused_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs evt)
    {
        if (sender is System.Windows.Controls.TextBox)
            evt.CanExecute = true;
    }
    private static void HasSelection_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs evt)
    {
        var textBox = (System.Windows.Controls.TextBox) sender;
        if (textBox.SelectionLength > 0)
            evt.CanExecute = true;
    }
    private static void Undo_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        var textBox = (System.Windows.Controls.TextBox) sender;
        textBox.Undo();
    }
    private static void Undo_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs evt)
    {
        if (sender is System.Windows.Controls.TextBox textBox)
            evt.CanExecute = textBox.CanUndo;
    }
    private static void Redo_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        var textBox = (System.Windows.Controls.TextBox) sender;
        textBox.Redo();
    }
    private static void Redo_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs evt)
    {
        if (sender is System.Windows.Controls.TextBox textBox)
            evt.CanExecute = textBox.CanRedo;
    }
    private static void Cut_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        var textBox = (System.Windows.Controls.TextBox) sender;
        textBox.Cut();
    }
    private static void Copy_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        var textBox = (System.Windows.Controls.TextBox) sender;
        textBox.Copy();
    }
    private static void Paste_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        var textBox = (System.Windows.Controls.TextBox) sender;
        textBox.Paste();
    }
    private static void Paste_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs evt)
    {
        if (sender is System.Windows.Controls.TextBox textBox)
            evt.CanExecute = System.Windows.Clipboard.ContainsText();
    }
    private static void Upper_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        var textBox = (System.Windows.Controls.TextBox) sender;
        textBox.SelectedText = textBox.SelectedText.ToUpper();
    }
    private static void Lower_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        var textBox = (System.Windows.Controls.TextBox) sender;
        textBox.SelectedText = textBox.SelectedText.ToLower();
    }
    protected override void OnPreviewKeyDown(System.Windows.Input.KeyEventArgs evt)
    {
        if (evt.ImeProcessedKey != System.Windows.Input.Key.None)
        {
            if (evt.ImeProcessedKey == System.Windows.Input.Key.Back
             || evt.ImeProcessedKey == System.Windows.Input.Key.Delete
             || evt.ImeProcessedKey == System.Windows.Input.Key.Escape)
            {
                this.Dispatcher.BeginInvoke(() => this.Select(this.CaretIndex, 0), null);
            }
        }
        else if ((evt.Key == System.Windows.Input.Key.Space)
         && (System.Windows.Input.Keyboard.Modifiers == System.Windows.Input.ModifierKeys.Shift))
        {
            evt.Handled = true;
            if (TextEditor.FormatCommands.Dedent.CanExecute(null, this))
                TextEditor.FormatCommands.Dedent.Execute(null, this);
        }
        base.OnPreviewKeyDown(evt);
    }
    private System.Windows.Style BuildStyle()
    {
        var style = new System.Windows.Style(typeof(TextEditor.Controls.TextBox));

        var noKeyboardFocusTrigger = new System.Windows.Trigger{Property=TextEditor.Controls.TextBox.IsKeyboardFocusedProperty, Value=false};
        noKeyboardFocusTrigger.Setters.Add(new System.Windows.Setter{Property=SelectionBrushProperty, Value=System.Windows.Media.Brushes.Gray});
        style.Triggers.Add(noKeyboardFocusTrigger);

        return style;
    }
    private void BindingCommands()
    {
        this.CommandBindings.Add(new System.Windows.Input.CommandBinding(TextEditor.EditCommands.Undo,  Undo_Execute,  Undo_CanExecute));
        this.CommandBindings.Add(new System.Windows.Input.CommandBinding(TextEditor.EditCommands.Redo,  Redo_Execute,  Redo_CanExecute));
        this.CommandBindings.Add(new System.Windows.Input.CommandBinding(TextEditor.EditCommands.Cut,   Cut_Execute,   HasSelection_CanExecute));
        this.CommandBindings.Add(new System.Windows.Input.CommandBinding(TextEditor.EditCommands.Copy,  Copy_Execute,  HasSelection_CanExecute));
        this.CommandBindings.Add(new System.Windows.Input.CommandBinding(TextEditor.EditCommands.Paste, Paste_Execute, Paste_CanExecute));
        this.CommandBindings.Add(new System.Windows.Input.CommandBinding(TextEditor.FormatCommands.Upper,        Upper_Execute,         HasSelection_CanExecute));
        this.CommandBindings.Add(new System.Windows.Input.CommandBinding(TextEditor.FormatCommands.Lower,        Lower_Execute,         HasSelection_CanExecute));
        this.CommandBindings.Add(new System.Windows.Input.CommandBinding(TextEditor.FormatCommands.Indent,       Indent_Execute,        Focused_CanExecute));
        this.CommandBindings.Add(new System.Windows.Input.CommandBinding(TextEditor.FormatCommands.Dedent,       Dedent_Execute,        Focused_CanExecute));
        this.CommandBindings.Add(new System.Windows.Input.CommandBinding(TextEditor.FormatCommands.IndentRegion, IndentRegion_Execute,  Focused_CanExecute));
        this.CommandBindings.Add(new System.Windows.Input.CommandBinding(TextEditor.FormatCommands.DedentRegion, DedentRegion_Execute,  Focused_CanExecute));
    }
    public void Write(String content)
    {
        this.BeginChange();
        this.SelectedText = content;
        this.CaretIndex += content.Length;  // 移除选区
        this.EndChange();
    }
    public void Remove(Int32 startIndex, Int32 length)
    {
        this.BeginChange();
        this.Select(startIndex, length);
        this.SelectedText = "";
        this.EndChange();
    }
    public (Int32, Int32) GetCoordinatesFromCharacterIndex(Int32 characterIndex)
    {
        var row = this.GetLineIndexFromCharacterIndex(characterIndex);
        var rowStart = this.GetCharacterIndexFromLineIndex(row);
        return (row, characterIndex - rowStart);
    }
    public (Int32, Int32) GetSelectionLineRange()
    {
        var start = this.GetLineIndexFromCharacterIndex(this.SelectionStart);
        var end = this.GetLineIndexFromCharacterIndex(this.SelectionEnd);

        // 换行符会被归入下一行，因此还需要进行修正：
        if (this.SelectedText.EndsWith('\r') || this.SelectedText.EndsWith('\n'))
            end--;

        return (start, end);
    }
    public void CaretMoveToDocumentEnd()
    {
        this.Select(this.Text.Length, 0);
    }
    public void CaretMoveToCharacterIndex(Int32 characterIndex)
    {
        this.Select(characterIndex, 0);
    }
    public void CaretMoveToLineIndex(Int32 lineIndex)
    {
        this.Select(this.GetCharacterIndexFromLineIndex(lineIndex), 0);
    }
    public void Indent(TextEditor.Direction direction)
    {
        if (direction == TextEditor.Direction.Forward)
        {
            this.Write(new String(' ', this.IndentWidth));
        }
        else
        {
            var caretIndex = this.CaretIndex;
            var (row, column) = this.GetCoordinatesFromCharacterIndex(caretIndex);
            var lineText = this.GetLineText(row);
            Int32 removeSpaceCount = 0;
            Int32 leftSpaceCount = 0;
            for (Int32 index = column - 1;  0 <= index;  index--)
            {
                if (removeSpaceCount == this.IndentWidth)
                    break;
                if (lineText[index] == ' ')
                {
                    leftSpaceCount++;
                    removeSpaceCount++;
                }
                else break;
            }
            for (Int32 index = column;  index < lineText.Length;  index++)
            {
                if (removeSpaceCount == this.IndentWidth)
                    break;
                if (lineText[index] == ' ')
                    removeSpaceCount++;
                else break;
            }
            if (removeSpaceCount > 0)
                this.Remove(caretIndex - leftSpaceCount, removeSpaceCount);
        }
    }
    public void IndentRegion(TextEditor.Direction direction)
    {
        var (selectionFirstLine, selectionFinalLine) = this.GetSelectionLineRange();
        var lineCount = selectionFinalLine - selectionFirstLine + 1;
        var lines = new List<String>(lineCount);
        if (direction == TextEditor.Direction.Forward)
        {
            bool? hasNonEmptyLine = null;
            for (Int32 row = selectionFirstLine;  row <= selectionFinalLine;  row++)
            {
                var lineText = this.GetLineText(row);
                lines.Add(lineText);
                if (hasNonEmptyLine is null && lineText != Environment.NewLine)
                    hasNonEmptyLine = true;
            }
            var indent = new String(' ', this.IndentWidth);
            for (Int32 index = 0;  index < lineCount;  index++)
            {
                var lineText = lines[index];
                if (hasNonEmptyLine is null || lineText != Environment.NewLine)
                    lines[index] = lineText.Insert(0, indent);
            }
        }
        else
        {
            for (Int32 row = selectionFirstLine;  row <= selectionFinalLine;  row++)
            {
                var lineText = this.GetLineText(row);
                var leadingSpaceCount = lineText.CountLeadingSpaces();
                if (leadingSpaceCount != 0)
                    lineText = lineText.Remove(0, Math.Min(leadingSpaceCount, this.IndentWidth));
                lines.Add(lineText);
            }
        }
        var selectionStart = this.GetCharacterIndexFromLineIndex(selectionFirstLine);
        var selectionEnd = this.GetCharacterIndexFromLineIndex(selectionFinalLine);
        var endLineLength = this.GetLineText(selectionFinalLine).Length;
        this.BeginChange();
        this.Select(selectionStart,  selectionEnd + endLineLength - selectionStart);
        this.SelectedText = String.Concat(lines);
        this.EndChange();
    }
}
