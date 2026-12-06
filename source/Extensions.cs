namespace TextEditor;

public static class StringExtensions
{
    public static Int32 CountLeadingSpaces(this String str)
    {
        int counter = 0;
        for (int index = 0;  index < str.Length;  index++)
        {
            var character = str[index];
            if (character == ' ')
                counter++;
            else break;
        }
        return counter;
    }
    public static Int32 CountTrailingSpaces(this String str)
    {
        int counter = 0;
        for (int index = str.Length - 1;  index >= 0;  index--)
        {
            var character = str[index];
            if (character == ' ')
                counter++;
            else break;
        }
        return counter;
    }
    public static Int32 CountAdjoiningSpaces(this String str, Int32 index)
    {
        return str.Substring(0, index).CountTrailingSpaces()
             + str.Substring(index).CountLeadingSpaces();
    }
}
public static class TextBoxExtensions
{
    public static Int32 CountColumn(this System.Windows.Controls.TextBox textBox, Int32 row)
    {
        return textBox.GetLineText(row).TrimEnd(Environment.NewLine).Length + 1;
    }
    public static Int32 CalculateCharacterIndexFromCoordinates(this System.Windows.Controls.TextBox textBox, Int32 row, Int32 column)
    {
        return textBox.GetCharacterIndexFromLineIndex(row) + column;
    }
    public static void See(this System.Windows.Controls.TextBox textBox, Int32 row, Int32 column)
    {
        textBox.Focus();
        textBox.Select(textBox.CalculateCharacterIndexFromCoordinates(row, column), 0);
    }
}
