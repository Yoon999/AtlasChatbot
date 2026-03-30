using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace AtlasChatbot.Helpers;

public static class RichTextBoxHelper
{
    public static readonly DependencyProperty DocumentProperty =
        DependencyProperty.RegisterAttached("Document", typeof(FlowDocument), typeof(RichTextBoxHelper),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, DocumentChanged));

    public static FlowDocument GetDocument(DependencyObject obj) => (FlowDocument)obj.GetValue(DocumentProperty);
    public static void SetDocument(DependencyObject obj, FlowDocument value) => obj.SetValue(DocumentProperty, value);

    private static void DocumentChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
    {
        if (obj is RichTextBox rtb)
        {
            if (e.NewValue is FlowDocument newDoc)
                rtb.Document = newDoc;
            else
                rtb.Document = new FlowDocument();
        }
    }
}
