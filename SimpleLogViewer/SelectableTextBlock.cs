using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Documents;

namespace SimpleLogViewer
{
    public class SelectableTextBlock : TextBlock
    {
        public SelectableTextBlock()
        {
            this.Focusable = true;
            this.IsHitTestVisible = true;
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);
            Keyboard.Focus(this);
        }
    }
}