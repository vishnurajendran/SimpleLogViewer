using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

public static class TextBlockHelper
{
    public static readonly DependencyProperty HighlightedTextProperty =
        DependencyProperty.RegisterAttached(
            "HighlightedText",
            typeof(IEnumerable<Inline>),
            typeof(TextBlockHelper),
            new PropertyMetadata(null, OnHighlightedTextChanged));

    public static void SetHighlightedText(DependencyObject element, IEnumerable<Inline> value)
    {
        element.SetValue(HighlightedTextProperty, value);
    }

    public static IEnumerable<Inline> GetHighlightedText(DependencyObject element)
    {
        return (IEnumerable<Inline>)element.GetValue(HighlightedTextProperty);
    }

    private static void OnHighlightedTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TextBlock tb)
        {
            tb.Inlines.Clear();
            if (e.NewValue is IEnumerable<Inline> inlines)
            {
                foreach (var inline in inlines.ToList()) // force materialization
                {
                    tb.Inlines.Add(inline);
                }
            }
        }
    }
}