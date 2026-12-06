namespace TextEditor.Windows;

public class Application : System.Windows.Application
{
    [STAThread]
    static void Main()
    {
        (new TextEditor.Windows.Application()).Run();
    }
    public Application()
    {
        this.ShutdownMode = System.Windows.ShutdownMode.OnMainWindowClose;
    }
    private const String GUID = "AA29FA7E-E4F1-49E0-9F54-83B3B777B442";
    private const String MutexName = $"Local\\Yyita.TextEditor.{{{GUID}}}";
    private static System.Threading.Mutex? Mutex;
    protected override void OnStartup(System.Windows.StartupEventArgs evt)
    {
        base.OnStartup(evt);

        TextEditor.Windows.Application.Mutex = new System.Threading.Mutex(true, TextEditor.Windows.Application.MutexName, out bool noInstance);
        if (!noInstance)
        {
            System.Windows.MessageBox.Show("Only one instance of this app is allowed.");
            this.Shutdown();
            return;
        }

        var oldWorkingDirectory = Environment.CurrentDirectory;
        var newWorkingDirectory = AppDomain.CurrentDomain.BaseDirectory;

        if (String.Equals(System.IO.Path.TrimEndingDirectorySeparator(oldWorkingDirectory),
                          System.IO.Path.TrimEndingDirectorySeparator(newWorkingDirectory),
                          StringComparison.OrdinalIgnoreCase))
            Console.WriteLine($"Current working directory: {oldWorkingDirectory}");
        else
        {
            Environment.CurrentDirectory = newWorkingDirectory;
            Console.WriteLine($"Current working directory: {oldWorkingDirectory} -→ {newWorkingDirectory}");
        }

        var editor = new TextEditor.Windows.EditorWindow();
        if (evt.Args.Length != 0)
        {
            var fullFilePaths = new List<String>();
            var failedArguments = new List<String>();
            foreach (String argument in evt.Args)
            {
                try
                {
                    var fullFilePath = System.IO.Path.GetFullPath(argument, oldWorkingDirectory);
                    if (!System.IO.File.Exists(fullFilePath))
                        throw new Exception();
                    fullFilePaths.Add(fullFilePath);
                }
                catch (Exception)
                {
                    failedArguments.Add(argument);
                }
            }
            if (failedArguments.Count() > 0)
            {
                System.Windows.MessageBox.Show(String.Format("Failed:\n{0}",  String.Join(Environment.NewLine, failedArguments)));
                this.Shutdown();
                return;
            }
            editor.TabControl.New(fullFilePaths.ToArray());
        }
        this.MainWindow = editor;
        this.MainWindow.Show();
    }
}
public class EditorWindow : System.Windows.Window
{
    static EditorWindow()
    {
        System.Windows.Input.CommandManager.RegisterClassCommandBinding(typeof(TextEditor.Windows.EditorWindow), new System.Windows.Input.CommandBinding(TextEditor.FileCommands.Open,    TextEditor.Windows.EditorWindow.Open_Execute));
        System.Windows.Input.CommandManager.RegisterClassCommandBinding(typeof(TextEditor.Windows.EditorWindow), new System.Windows.Input.CommandBinding(TextEditor.EditCommands.Find,    TextEditor.Windows.EditorWindow.OpenFindReplaceWindowCallback(TextEditor.SearchMode.Find),    TextEditor.Windows.EditorWindow.FindReplace_CanExecute));
        System.Windows.Input.CommandManager.RegisterClassCommandBinding(typeof(TextEditor.Windows.EditorWindow), new System.Windows.Input.CommandBinding(TextEditor.EditCommands.Replace, TextEditor.Windows.EditorWindow.OpenFindReplaceWindowCallback(TextEditor.SearchMode.Replace), TextEditor.Windows.EditorWindow.FindReplace_CanExecute));
        System.Windows.Input.CommandManager.RegisterClassCommandBinding(typeof(TextEditor.Windows.EditorWindow), new System.Windows.Input.CommandBinding(TextEditor.EditCommands.Jump, TextEditor.Windows.EditorWindow.Jump_Execute, TextEditor.Windows.EditorWindow.Jump_CanExecute));
    }
    public EditorWindow()
    {
        this.Title = "文本编辑器";
        this.Width = 600D;
        this.Height = 650D;
        this.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
        this.Content = this.BuildGridLayout();
    }
    public TextEditor.Controls.TabControl TabControl = null!;
    private TextEditor.Windows.FindReplaceWindow? FindReplaceWindow = null;
    private static void Open_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        if (sender is TextEditor.Windows.EditorWindow editorWindow)
        {
            var tabControl= editorWindow.TabControl;
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "所有文件|*.*",
                Multiselect = true,
            };
            if (dialog.ShowDialog() == false)
                return;
            tabControl.New(dialog.FileNames);
        }
    }
    private static System.Windows.Input.ExecutedRoutedEventHandler OpenFindReplaceWindowCallback(TextEditor.SearchMode mode)
    {
        return (object sender, System.Windows.Input.ExecutedRoutedEventArgs evt) =>
        {
            var editor = (TextEditor.Windows.EditorWindow) sender;
            var window = new TextEditor.Windows.FindReplaceWindow(editor.TabControl, mode){ Owner = editor };
            editor.FindReplaceWindow = window;
            window.Closed += (object? sender, EventArgs evt) =>
            {
                editor.FindReplaceWindow = null;
            };
            window.Show();
        };
    }
    private static void FindReplace_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs evt)
    {
        if (sender is TextEditor.Windows.EditorWindow editor
         && editor.TabControl.SelectedItem != null
         && editor.FindReplaceWindow == null)
           evt.CanExecute = true;
    }
    private static void Jump_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        var editor = (TextEditor.Windows.EditorWindow) sender;
        var tab = (TextEditor.Controls.TabItem) editor.TabControl.SelectedItem;
        var window = new TextEditor.Windows.JumpWindow(tab.EditBox){ Owner = editor }.ShowDialog();
    }
    private static void Jump_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs evt)
    {
        if (sender is TextEditor.Windows.EditorWindow editor
         && editor.TabControl.SelectedItem != null)
           evt.CanExecute = true;
    }
    private System.Windows.Controls.Grid BuildGridLayout()
    {
        var gridLayout = new System.Windows.Controls.Grid();
        gridLayout.RowDefinitions.Add(new System.Windows.Controls.RowDefinition{ Height = System.Windows.GridLength.Auto });
        gridLayout.RowDefinitions.Add(new System.Windows.Controls.RowDefinition{ Height = new System.Windows.GridLength(1D, System.Windows.GridUnitType.Star) });

        this.TabControl = this.BuildTabControl();
        System.Windows.Controls.Grid.SetRow(this.TabControl, 1);
        System.Windows.Controls.Grid.SetColumn(this.TabControl, 0);
        gridLayout.Children.Add(this.TabControl);

        var mainMenu = this.BuildMainMenu();
        System.Windows.Controls.Grid.SetRow(mainMenu, 0);
        System.Windows.Controls.Grid.SetColumn(mainMenu, 0);
        gridLayout.Children.Add(mainMenu);

        return gridLayout;
    }
    private TextEditor.Controls.TabControl BuildTabControl()
    {
        return new TextEditor.Controls.TabControl();
    }
    private TextEditor.Controls.MainMenu BuildMainMenu()
    {
        return new TextEditor.Controls.MainMenu(this.TabControl);
    }
}
public class FindReplaceWindow : System.Windows.Window
{
    static FindReplaceWindow()
    {
        System.Windows.Input.CommandManager.RegisterClassCommandBinding(typeof(TextEditor.Windows.FindReplaceWindow), new System.Windows.Input.CommandBinding(TextEditor.SearchCommands.FindPrevious, FindPrevious_Execute, FindPrevious_CanExecute));
        System.Windows.Input.CommandManager.RegisterClassCommandBinding(typeof(TextEditor.Windows.FindReplaceWindow), new System.Windows.Input.CommandBinding(TextEditor.SearchCommands.FindNext,     FindNext_Execute,     FindNext_CanExecute));
        System.Windows.Input.CommandManager.RegisterClassCommandBinding(typeof(TextEditor.Windows.FindReplaceWindow), new System.Windows.Input.CommandBinding(TextEditor.ReplacementCommands.Replace,    Replace_Execute,    Found_CanExecute));
        System.Windows.Input.CommandManager.RegisterClassCommandBinding(typeof(TextEditor.Windows.FindReplaceWindow), new System.Windows.Input.CommandBinding(TextEditor.ReplacementCommands.ReplaceAll, ReplaceAll_Execute, Found_CanExecute));
    }
    public FindReplaceWindow(TextEditor.Controls.TabControl tabControl, TextEditor.SearchMode mode)
    {
        this.SizeToContent = System.Windows.SizeToContent.WidthAndHeight;
        this.UseLayoutRounding = true;
        this.WindowStyle = System.Windows.WindowStyle.None;
        this.ResizeMode = System.Windows.ResizeMode.NoResize;
        this.ShowInTaskbar = false;
        this.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;

        this.TabControl = tabControl;

        System.Windows.Shell.WindowChrome.SetWindowChrome(this, new System.Windows.Shell.WindowChrome{ CaptionHeight = 20D });
        this.Content = this.BuildGridLayout();

        var tabItem = tabControl.SelectedItem as TextEditor.Controls.TabItem;
        var hasTextBoxSelection = (tabItem != null
                                && tabItem.EditBox.SelectionLength != 0);

        if (hasTextBoxSelection)
            this.FindInput.Text = tabItem!.EditBox.SelectedText;

        if (mode == TextEditor.SearchMode.Find)
        {
            this.FindInput.Focus();
            this.FindInput.CaretMoveToDocumentEnd();
            this.ChangeReplacementAreaVisibility(false);
        }
        else if (mode == TextEditor.SearchMode.Replace)
        {
            if (hasTextBoxSelection)
                this.ReplaceInput.Focus();
            else
                this.FindInput.Focus();
            this.ChangeReplacementAreaVisibility(true);
        }
    }
    private TextEditor.Controls.TabControl TabControl = null!;
    private TextEditor.Controls.TextBox FindInput = null!;
    private TextEditor.Controls.TextBox ReplaceInput = null!;
    private System.Windows.Controls.CheckBox IgnoreCaseCheckBox = null!;
    private System.Windows.Controls.RowDefinition ReplaceRow = null!;
    private System.Windows.Controls.Button ToggleButton = null!;
    private System.Windows.Controls.Button ReplaceButton = null!;
    private System.Windows.Controls.Button ReplaceAllButton = null!;
    private Boolean? IsReplacementAreaVisible = null;
    public TextEditor.Direction LastSearchDirection = TextEditor.Direction.Forward;
    private static void FindPrevious_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        var window = ((TextEditor.Windows.FindReplaceWindow) sender);
        if (!window.TrySearch(TextEditor.Direction.Backward))
        {
            System.Windows.MessageBox.Show(window, "Text not found.");
            return;
        }
    }
    private static void FindPrevious_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs evt)
    {
        var window = ((TextEditor.Windows.FindReplaceWindow) sender);
        if (window.TabControl.SelectedItem is TextEditor.Controls.TabItem tabItem)
        {
            if (window.FindInput.Text != ""
             && tabItem.EditBox.SelectionStart != 0)
                evt.CanExecute = true;
        }
    }
    private static void FindNext_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        var window = ((TextEditor.Windows.FindReplaceWindow) sender);
        if (!window.TrySearch(TextEditor.Direction.Forward))
        {
            System.Windows.MessageBox.Show(window, "Text not found.");
            return;
        }
    }
    private static void FindNext_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs evt)
    {
        var window = ((TextEditor.Windows.FindReplaceWindow) sender);
        if (window.TabControl.SelectedItem is TextEditor.Controls.TabItem tabItem)
        {
            if (window.FindInput.Text != ""
             && tabItem.EditBox.SelectionEnd != tabItem.EditBox.Text.Length)
                evt.CanExecute = true;
        }
    }
    private static void Replace_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        var window = ((TextEditor.Windows.FindReplaceWindow) sender);
        ((TextEditor.Controls.TabItem) window.TabControl.SelectedItem).EditBox.SelectedText = window.ReplaceInput.Text;
        window.TrySearch(window.LastSearchDirection);
    }
    private static void ReplaceAll_Execute(object sender, System.Windows.Input.ExecutedRoutedEventArgs evt)
    {
        var window = ((TextEditor.Windows.FindReplaceWindow) sender);
        var editBox = ((TextEditor.Controls.TabItem) window.TabControl.SelectedItem).EditBox;
        var stringComparison = window.IgnoreCaseCheckBox.IsChecked == true ? StringComparison.OrdinalIgnoreCase
                                                                           : StringComparison.Ordinal;
        editBox.Text = editBox.Text.Replace(window.FindInput.Text, window.ReplaceInput.Text, stringComparison);
    }
    private static void Found_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs evt)
    {
        var window = ((TextEditor.Windows.FindReplaceWindow) sender);
        if (window.TabControl.SelectedItem is TextEditor.Controls.TabItem tabItem)
        {
            var stringComparison = window.IgnoreCaseCheckBox.IsChecked == true ? StringComparison.OrdinalIgnoreCase
                                                                               : StringComparison.Ordinal;
            if (tabItem.EditBox.SelectedText.Equals(window.FindInput.Text, stringComparison))
                evt.CanExecute = true;
        }
    }
    private void ChangeReplacementAreaVisibility(Boolean value)
    {
        System.Windows.GridLength height;
        String toggleButtonContent;
        String toolTipContent;
        System.Windows.Visibility visibility;

        if (value)
        {
            height = System.Windows.GridLength.Auto;
            toggleButtonContent = "▲";
            toolTipContent = "隐藏替换功能";
            visibility = System.Windows.Visibility.Visible;
        }
        else
        {
            height = new System.Windows.GridLength(0D);
            toggleButtonContent = "▼";
            toolTipContent = "显示替换功能";
            visibility = System.Windows.Visibility.Collapsed;
        }

        this.ReplaceRow.Height = height;
        this.ToggleButton.Content = toggleButtonContent;
        this.ToggleButton.ToolTip = new System.Windows.Controls.ToolTip{ Content = toolTipContent };
        this.ReplaceInput.Visibility = visibility;
        this.ReplaceButton.Visibility = visibility;
        this.ReplaceAllButton.Visibility = visibility;
        this.IsReplacementAreaVisible = value;
    }
    protected override void OnClosing(System.ComponentModel.CancelEventArgs evt)
    {
        base.OnClosing(evt);
        if (this.Owner != null)
            this.Owner.Activate();
    }
    private System.Windows.Controls.Grid BuildGridLayout()
    {
        var gridLayout = new System.Windows.Controls.Grid();

        this.ReplaceRow = new System.Windows.Controls.RowDefinition();
        gridLayout.RowDefinitions.Add( new System.Windows.Controls.RowDefinition{ Height = System.Windows.GridLength.Auto } );
        gridLayout.RowDefinitions.Add( new System.Windows.Controls.RowDefinition{ Height = System.Windows.GridLength.Auto } );
        gridLayout.RowDefinitions.Add(this.ReplaceRow);

        gridLayout.ColumnDefinitions.Add( new System.Windows.Controls.ColumnDefinition{ Width = new System.Windows.GridLength(20D) } );
        gridLayout.ColumnDefinitions.Add( new System.Windows.Controls.ColumnDefinition{ Width = new System.Windows.GridLength(150D) } );
        gridLayout.ColumnDefinitions.Add( new System.Windows.Controls.ColumnDefinition{ Width = System.Windows.GridLength.Auto } );
        gridLayout.ColumnDefinitions.Add( new System.Windows.Controls.ColumnDefinition{ Width = new System.Windows.GridLength(20D) } );
        gridLayout.ColumnDefinitions.Add( new System.Windows.Controls.ColumnDefinition{ Width = new System.Windows.GridLength(20D) } );

        var titleBar = this.BuildTitleBar();
        System.Windows.Controls.Grid.SetRow(titleBar, 0);
        System.Windows.Controls.Grid.SetColumn(titleBar, 0);
        System.Windows.Controls.Grid.SetColumnSpan(titleBar, 6);
        gridLayout.Children.Add(titleBar);

        var closeButton = this.BuildCloseButton();
        System.Windows.Shell.WindowChrome.SetIsHitTestVisibleInChrome(closeButton, true);
        System.Windows.Controls.Grid.SetRow(closeButton, 0);
        System.Windows.Controls.Grid.SetColumn(closeButton, 4);
        gridLayout.Children.Add(closeButton);

        this.ToggleButton = this.BuildToggleButton();
        System.Windows.Controls.Grid.SetRow(this.ToggleButton, 1);
        System.Windows.Controls.Grid.SetRowSpan(this.ToggleButton, 2);
        System.Windows.Controls.Grid.SetColumn(this.ToggleButton, 0);
        gridLayout.Children.Add(this.ToggleButton);

        this.FindInput = this.BuildFindInputBox();
        System.Windows.Controls.Grid.SetRow(this.FindInput, 1);
        System.Windows.Controls.Grid.SetColumn(this.FindInput, 1);
        gridLayout.Children.Add(this.FindInput);

        this.IgnoreCaseCheckBox = this.BuildIgnoreCaseCheckBox();
        System.Windows.Controls.Grid.SetRow(this.IgnoreCaseCheckBox, 1);
        System.Windows.Controls.Grid.SetColumn(this.IgnoreCaseCheckBox, 2);
        gridLayout.Children.Add(this.IgnoreCaseCheckBox);

        var findPreviousButton = this.BuildFindPreviousButton();
        System.Windows.Controls.Grid.SetRow(findPreviousButton, 1);
        System.Windows.Controls.Grid.SetColumn(findPreviousButton, 3);
        gridLayout.Children.Add(findPreviousButton);

        var findNextButton = this.BuildFindNextButton();
        System.Windows.Controls.Grid.SetRow(findNextButton, 1);
        System.Windows.Controls.Grid.SetColumn(findNextButton, 4);
        gridLayout.Children.Add(findNextButton);

        this.ReplaceInput = this.BuildReplaceInputBox();
        System.Windows.Controls.Grid.SetRow(this.ReplaceInput, 2);
        System.Windows.Controls.Grid.SetColumn(this.ReplaceInput, 1);
        gridLayout.Children.Add(this.ReplaceInput);

        this.ReplaceButton = this.BuildReplaceButton();
        System.Windows.Controls.Grid.SetRow(this.ReplaceButton, 2);
        System.Windows.Controls.Grid.SetColumn(this.ReplaceButton, 3);
        gridLayout.Children.Add(this.ReplaceButton);

        this.ReplaceAllButton = this.BuildReplaceAllButton();
        System.Windows.Controls.Grid.SetRow(this.ReplaceAllButton, 2);
        System.Windows.Controls.Grid.SetColumn(this.ReplaceAllButton, 4);
        gridLayout.Children.Add(this.ReplaceAllButton);

        return gridLayout;
    }
    private System.Windows.Controls.DockPanel BuildTitleBar()
    {
        return new System.Windows.Controls.DockPanel
        {
            Height = 20D
        };
    }
    private System.Windows.Controls.Button BuildCloseButton()
    {
        var closeButton = new TextEditor.Windows.FindReplaceWindow.CloseButton();
        closeButton.Click += (object sender, System.Windows.RoutedEventArgs evt) =>
        {
            this.Close();
        };
        return closeButton;
    }
    private System.Windows.Controls.Button BuildToggleButton()
    {
        var toggleButton = new System.Windows.Controls.Button();
        toggleButton.Click += (object sender, System.Windows.RoutedEventArgs evt) =>
        {
            this.ChangeReplacementAreaVisibility(this.IsReplacementAreaVisible == false);
        };
        return toggleButton;
    }
    private TextEditor.Controls.TextBox BuildFindInputBox()
    {
        return new TextEditor.Controls.TextBox
        {
            AcceptsReturn = true,
            Margin = new System.Windows.Thickness(0D, 0D, 2D, 0D),
            ToolTip = new System.Windows.Controls.ToolTip{ Content = "搜索对象" }
        };
    }
    private System.Windows.Controls.CheckBox BuildIgnoreCaseCheckBox()
    {
        return new System.Windows.Controls.CheckBox
        {
            IsChecked = true,
            Content = "忽略大小写",
            VerticalAlignment = System.Windows.VerticalAlignment.Center,
            Margin = new System.Windows.Thickness(2D, 0D, 2D, 0D)
        };
    }
    private System.Windows.Controls.Button BuildFindPreviousButton()
    {
        return new System.Windows.Controls.Button
        {
            Content = "↑",
            Command = TextEditor.SearchCommands.FindPrevious,
            CommandTarget = this,
            Margin = new System.Windows.Thickness(2D, 0D, 0D, 0D),
            ToolTip = new System.Windows.Controls.ToolTip{ Content = "查找上一个 (Ctrl+Up)" }
        };
    }
    private System.Windows.Controls.Button BuildFindNextButton()
    {
        return new System.Windows.Controls.Button
        {
            Content = "↓",
            Command = TextEditor.SearchCommands.FindNext,
            CommandTarget = this,
            ToolTip = new System.Windows.Controls.ToolTip{ Content = "查找下一个 (Ctrl+Down)" }
        };
    }
    private TextEditor.Controls.TextBox BuildReplaceInputBox()
    {
        return new TextEditor.Controls.TextBox
        {
            AcceptsReturn = true,
            Margin = new System.Windows.Thickness(0D, 0D, 2D, 0D),
            ToolTip = new System.Windows.Controls.ToolTip{ Content = "替换结果" }
        };
    }
    private System.Windows.Controls.Button BuildReplaceButton()
    {
        return new System.Windows.Controls.Button
        {
            Content = "↓",
            Command = TextEditor.ReplacementCommands.Replace,
            CommandTarget = this,
            Margin = new System.Windows.Thickness(2D, 0D, 0D, 0D),
            ToolTip = new System.Windows.Controls.ToolTip{ Content = "替换当前 (Ctrl+Enter)" }
        };
    }
    private System.Windows.Controls.Button BuildReplaceAllButton()
    {
        return new System.Windows.Controls.Button
        {
            Content = "⇊",
            Command = TextEditor.ReplacementCommands.ReplaceAll,
            CommandTarget = this,
            ToolTip = new System.Windows.Controls.ToolTip{ Content = "替换全部 (Ctrl+Shift+Enter)" }
        };
    }
    public Boolean TrySearch(TextEditor.Direction direction)
    {
        String searchTarget;
        StringComparison stringComparison;
        TextEditor.Controls.TextBox editBox;
        Int32 searchStart, resultFirst;

        searchTarget = this.FindInput.Text;
        editBox = ((TextEditor.Controls.TabItem) this.TabControl.SelectedItem).EditBox;
        stringComparison = this.IgnoreCaseCheckBox.IsChecked == true ? StringComparison.OrdinalIgnoreCase
                                                                     : StringComparison.Ordinal;
        if (direction == TextEditor.Direction.Forward)
        {
            searchStart = editBox.SelectionEnd;
            resultFirst = editBox.Text.IndexOf(searchTarget, searchStart, stringComparison);
        }
        else
        {
            searchStart = editBox.SelectionStart - 1;
            resultFirst = editBox.Text.LastIndexOf(searchTarget, searchStart, stringComparison);
        }
        try
        {
            if (resultFirst == -1)
                return false;
            else
            {
                editBox.Focus();
                editBox.Select(resultFirst, searchTarget.Length);
                this.Focus();
                return true;
            }
        }
        finally
        {
            this.LastSearchDirection = direction;
        }
    }
    private class CloseButton : System.Windows.Controls.Button
    {
        public CloseButton()
        {
            this.Content = "✕";
            this.Background = System.Windows.Media.Brushes.White;
            this.BorderThickness = new System.Windows.Thickness(0D);
            this.ToolTip = new System.Windows.Controls.ToolTip{Content="关闭 (Esc)"};
            this.Template = this.BuildTemplate();
        }
        private System.Windows.Controls.ControlTemplate BuildTemplate()
        {
            var border = new System.Windows.FrameworkElementFactory(typeof(System.Windows.Controls.Border), "border");
            border.SetBinding(System.Windows.Controls.Border.BackgroundProperty, new System.Windows.Data.Binding("Background"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});
            border.SetBinding(System.Windows.Controls.Border.BorderBrushProperty, new System.Windows.Data.Binding("BorderBrush"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});
            border.SetBinding(System.Windows.Controls.Border.BorderThicknessProperty, new System.Windows.Data.Binding("BorderThickness"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});
            border.SetBinding(System.Windows.Controls.Border.PaddingProperty, new System.Windows.Data.Binding("Padding"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});

            var presenter = new System.Windows.FrameworkElementFactory(typeof(System.Windows.Controls.ContentPresenter));
            presenter.SetValue(System.Windows.FrameworkElement.HorizontalAlignmentProperty, System.Windows.HorizontalAlignment.Center);
            presenter.SetValue(System.Windows.FrameworkElement.VerticalAlignmentProperty, System.Windows.VerticalAlignment.Center);
            border.AppendChild(presenter);

            var template = new System.Windows.Controls.ControlTemplate(typeof(System.Windows.Controls.Button)){VisualTree = border};

            var mouseHoverTrigger = new System.Windows.Trigger{Property=System.Windows.Controls.Button.IsMouseOverProperty, Value=true};
            mouseHoverTrigger.Setters.Add(new System.Windows.Setter(System.Windows.Controls.Border.BackgroundProperty, new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xC4, 0x2B, 0x1C)), "border"));
            mouseHoverTrigger.Setters.Add(new System.Windows.Setter(System.Windows.Controls.Button.ForegroundProperty, new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xFF, 0xFF, 0xFF))));
            template.Triggers.Add(mouseHoverTrigger);

            return template;
        }
    }
}
public class JumpWindow : System.Windows.Window
{
    public JumpWindow(System.Windows.Controls.TextBox editBox)
    {
        this.Title = "跳转";
        this.ResizeMode = System.Windows.ResizeMode.NoResize;
        this.SizeToContent = System.Windows.SizeToContent.WidthAndHeight;
        this.UseLayoutRounding = true;
        this.ShowInTaskbar = false;
        this.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
        this.Content = this.BuildGridLayout();
        this.EditBox = editBox;
        this.Loaded += this.OnLoaded;
    }
    private System.Windows.Controls.TextBox RowInputBox = null!;
    private System.Windows.Controls.TextBox ColumnInputBox = null!;
    private System.Windows.Controls.TextBox EditBox = null!;
    public const Double PADDING = 4D;
    public const Double HALF_OF_PADDING = PADDING / 2;
    public const Double INPUT_BOX_WIDTH_MAXIMUM = 76D;  // 10位
    protected override void OnPreviewKeyDown(System.Windows.Input.KeyEventArgs evt)
    {
        if (evt.Key == System.Windows.Input.Key.Escape)
        {
            this.Close();
            evt.Handled = true;
        }
        else if (evt.Key == System.Windows.Input.Key.Enter)
        {
            this.TryJump();
            evt.Handled = true;
        }
    }
    private void OnLoaded(object sender, System.Windows.RoutedEventArgs evt)
    {
        this.RowInputBox.Focus();
    }
    private System.Windows.Controls.Grid BuildGridLayout()
    {
        var gridLayout = new System.Windows.Controls.Grid{Margin=new System.Windows.Thickness(JumpWindow.PADDING)};

        gridLayout.RowDefinitions.Add(new System.Windows.Controls.RowDefinition{Height=System.Windows.GridLength.Auto});

        gridLayout.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition{Width=System.Windows.GridLength.Auto});
        gridLayout.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition{Width=System.Windows.GridLength.Auto});
        gridLayout.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition{Width=System.Windows.GridLength.Auto});
        gridLayout.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition{Width=System.Windows.GridLength.Auto});
        gridLayout.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition{Width=System.Windows.GridLength.Auto});
        gridLayout.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition{Width=System.Windows.GridLength.Auto});
        gridLayout.ColumnDefinitions.Add(new System.Windows.Controls.ColumnDefinition{Width=System.Windows.GridLength.Auto});

        var rowThTextBlock = this.BuildThTextBlock();
        System.Windows.Controls.Grid.SetRow(rowThTextBlock, 0);
        System.Windows.Controls.Grid.SetColumn(rowThTextBlock, 0);
        gridLayout.Children.Add(rowThTextBlock);

        this.RowInputBox = this.BuildInputBox();
        System.Windows.Controls.Grid.SetRow(this.RowInputBox, 0);
        System.Windows.Controls.Grid.SetColumn(this.RowInputBox, 1);
        gridLayout.Children.Add(this.RowInputBox);

        var rowTextBlock = this.BuildRowTextBlock();
        System.Windows.Controls.Grid.SetRow(rowTextBlock, 0);
        System.Windows.Controls.Grid.SetColumn(rowTextBlock, 2);
        gridLayout.Children.Add(rowTextBlock);

        var commaTextBlock = this.BuildCommaTextBlock();
        System.Windows.Controls.Grid.SetRow(commaTextBlock, 0);
        System.Windows.Controls.Grid.SetColumn(commaTextBlock, 3);
        gridLayout.Children.Add(commaTextBlock);

        var columnThTextBlock = this.BuildThTextBlock();
        System.Windows.Controls.Grid.SetRow(columnThTextBlock, 0);
        System.Windows.Controls.Grid.SetColumn(columnThTextBlock, 4);
        gridLayout.Children.Add(columnThTextBlock);

        this.ColumnInputBox = this.BuildInputBox();
        System.Windows.Controls.Grid.SetRow(this.ColumnInputBox, 0);
        System.Windows.Controls.Grid.SetColumn(this.ColumnInputBox, 5);
        gridLayout.Children.Add(this.ColumnInputBox);

        var columnTextBlock = this.BuildColumnTextBlock();
        System.Windows.Controls.Grid.SetRow(columnTextBlock, 0);
        System.Windows.Controls.Grid.SetColumn(columnTextBlock, 6);
        gridLayout.Children.Add(columnTextBlock);

        return gridLayout;
    }
    private System.Windows.Controls.TextBlock BuildThTextBlock()
    {
        return new System.Windows.Controls.TextBlock
        {
            Text="第",
            HorizontalAlignment=System.Windows.HorizontalAlignment.Center,
            VerticalAlignment=System.Windows.VerticalAlignment.Center,
            Margin=new System.Windows.Thickness(0D, 0D, JumpWindow.HALF_OF_PADDING, 0D)
        };
    }
    private System.Windows.Controls.TextBox BuildInputBox()
    {
        var textBox = new System.Windows.Controls.TextBox
        {
            MaxWidth=JumpWindow.INPUT_BOX_WIDTH_MAXIMUM,
            HorizontalAlignment=System.Windows.HorizontalAlignment.Center,
            VerticalAlignment=System.Windows.VerticalAlignment.Center,
            Margin=new System.Windows.Thickness(JumpWindow.HALF_OF_PADDING, 0D, JumpWindow.HALF_OF_PADDING, 0D)
        };
        System.Windows.Input.InputMethod.SetIsInputMethodEnabled(textBox, false);
        textBox.PreviewTextInput += (object sender, System.Windows.Input.TextCompositionEventArgs evt) =>
        {
            var textBox = (System.Windows.Controls.TextBox) sender;
            var oldText = textBox.Text;
            var newText = oldText.Remove(textBox.SelectionStart, textBox.SelectionLength).Insert(textBox.SelectionStart, evt.Text);
            evt.Handled = !Int32.TryParse(newText, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out _);
        };
        return textBox;
    }
    private System.Windows.Controls.TextBlock BuildRowTextBlock()
    {
        return new System.Windows.Controls.TextBlock
        {
            Text="行",
            HorizontalAlignment=System.Windows.HorizontalAlignment.Center,
            VerticalAlignment=System.Windows.VerticalAlignment.Center,
            Margin=new System.Windows.Thickness(JumpWindow.HALF_OF_PADDING, 0D, 0D, 0D)
        };
    }
    private System.Windows.Controls.TextBlock BuildColumnTextBlock()
    {
        return new System.Windows.Controls.TextBlock
        {
            Text="列",
            HorizontalAlignment=System.Windows.HorizontalAlignment.Center,
            VerticalAlignment=System.Windows.VerticalAlignment.Center,
            Margin=new System.Windows.Thickness(JumpWindow.HALF_OF_PADDING, 0D, 0D, 0D)
        };
    }
    private System.Windows.Controls.TextBlock BuildCommaTextBlock()
    {
        return new System.Windows.Controls.TextBlock
        {
            Text="，",
            HorizontalAlignment=System.Windows.HorizontalAlignment.Center,
            VerticalAlignment=System.Windows.VerticalAlignment.Center
        };
    }
    private void TryJump()
    {
        var editBox = this.EditBox;
        if (!Int32.TryParse(this.RowInputBox.Text, out Int32 row))
        {
            System.Windows.MessageBox.Show(this, "行号： 你的输入不是一个整数。");
            return;
        }
        if (row <= 0)
        {
            System.Windows.MessageBox.Show(this, "行号： 你的输入超出范围下限。");
            return;
        }
        if (row > editBox.LineCount)
        {
            System.Windows.MessageBox.Show(this, "行号： 你的输入超出范围上限。");
            return;
        }
        row--;
        if (!Int32.TryParse(this.ColumnInputBox.Text, out Int32 column))
        {
            System.Windows.MessageBox.Show(this, "列号： 你的输入不是一个整数。");
            return;
        }
        if (column <= 0)
        {
            System.Windows.MessageBox.Show(this, "列号： 你的输入超出范围下限。");
            return;
        }
        if (column > editBox.CountColumn(row))
        {
            System.Windows.MessageBox.Show(this, "列号： 你的输入超出范围上限。");
            return;
        }
        column--;
        this.Close();
        editBox.See(row, column);
    }
}
