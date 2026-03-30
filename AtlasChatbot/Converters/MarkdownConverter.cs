using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AtlasChatbot.Models;

namespace AtlasChatbot.Converters;

public class MarkdownConverter : IValueConverter
{
    private static readonly Dictionary<string, BitmapImage> _streamingImageCache = new Dictionary<string, BitmapImage>();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is ChatMessage message)
        {
            return ParseMarkdown(message.Content, message.IsStreaming);
        }
        else if (value is string text)
        {
            // Fallback if just string is passed
            return ParseMarkdown(text, false);
        }
        
        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }

    private FlowDocument ParseMarkdown(string text, bool isStreaming)
    {
        var document = new FlowDocument();
        document.PagePadding = new Thickness(0);
        document.Background = Brushes.Transparent;

        if (string.IsNullOrEmpty(text)) return document;

        // Split text into lines to handle block elements
        var lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

        bool inCodeBlock = false;
        Paragraph? codeBlockParagraph = null;
        StringBuilder paragraphBuffer = new StringBuilder();

        void FlushParagraph()
        {
            if (paragraphBuffer.Length > 0)
            {
                var p = new Paragraph();
                p.Margin = new Thickness(0, 0, 0, 5);
                string content = paragraphBuffer.ToString();
                // Remove last newline added by loop
                if (content.EndsWith("\n")) content = content.Substring(0, int.Max(content.Length - 1, 0));
                
                ProcessInlineMarkdown(p, content, isStreaming);
                document.Blocks.Add(p);
                paragraphBuffer.Clear();
            }
        }

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            
            // Code Block
            if (line.Trim().StartsWith("```"))
            {
                FlushParagraph(); // Flush pending text

                if (inCodeBlock)
                {
                    inCodeBlock = false;
                    if (codeBlockParagraph != null)
                    {
                        document.Blocks.Add(codeBlockParagraph);
                        codeBlockParagraph = null;
                    }
                }
                else
                {
                    inCodeBlock = true;
                    codeBlockParagraph = new Paragraph();
                    codeBlockParagraph.FontFamily = new FontFamily("Consolas, Courier New, Monospace");
                    codeBlockParagraph.Background = new SolidColorBrush(Color.FromRgb(240, 240, 240));
                    codeBlockParagraph.Padding = new Thickness(10);
                    codeBlockParagraph.Margin = new Thickness(0, 5, 0, 5);
                    codeBlockParagraph.BorderThickness = new Thickness(1);
                    codeBlockParagraph.BorderBrush = Brushes.LightGray;
                }
                continue;
            }

            if (inCodeBlock)
            {
                if (codeBlockParagraph != null)
                {
                    codeBlockParagraph.Inlines.Add(new Run(line + "\n"));
                }
                continue;
            }

            // Check for block types
            bool isHeader = line.StartsWith("#");
            bool isQuote = line.StartsWith("> ");
            bool isList = line.TrimStart().StartsWith("- ") || line.TrimStart().StartsWith("* ");

            if (isHeader || isQuote || isList)
            {
                FlushParagraph();

                string textContent = line;
                Block? block = null;

                if (isHeader)
                {
                    int level = 0;
                    while (level < line.Length && line[level] == '#') level++;
                    if (level > 0 && level <= 6 && level < line.Length && line[level] == ' ')
                    {
                        textContent = line.Substring(level + 1);
                        var header = new Paragraph();
                        header.FontSize = 26 - (level * 2); 
                        header.FontWeight = FontWeights.Bold;
                        header.Margin = new Thickness(0, 10, 0, 5);
                        ProcessInlineMarkdown(header, textContent, isStreaming);
                        block = header;
                    }
                }
                
                if (block == null && isQuote)
                {
                    textContent = line.Substring(2);
                    var quote = new Paragraph();
                    quote.BorderThickness = new Thickness(4, 0, 0, 0);
                    quote.BorderBrush = Brushes.LightGray;
                    quote.Padding = new Thickness(10, 0, 0, 0);
                    quote.Margin = new Thickness(0, 5, 0, 5);
                    ProcessInlineMarkdown(quote, textContent, isStreaming);
                    block = quote;
                }
                
                if (block == null && isList)
                {
                    var listItem = new Paragraph();
                    listItem.Margin = new Thickness(20, 0, 0, 2);
                    string content = line.TrimStart();
                    if (content.StartsWith("- ")) content = content.Substring(2);
                    else if (content.StartsWith("* ")) content = content.Substring(2);
                    
                    listItem.Inlines.Add(new Run("• "));
                    ProcessInlineMarkdown(listItem, content, isStreaming);
                    block = listItem;
                }

                if (block != null)
                {
                    document.Blocks.Add(block);
                }
                else
                {
                    // Fallback if header parsing failed (e.g. "###NoSpace")
                    paragraphBuffer.Append(line).Append("\n");
                }
            }
            else
            {
                paragraphBuffer.Append(line).Append("\n");
            }
        }
        
        FlushParagraph();
        
        if (inCodeBlock && codeBlockParagraph != null)
        {
            document.Blocks.Add(codeBlockParagraph);
        }

        return document;
    }

    private void ProcessInlineMarkdown(Paragraph p, string text, bool isStreaming)
    {
        // Regex for Image: ![alt](url)
        // Regex for Comment: []: # (text)
        // Regex for Bold: **text**
        // Regex for Gray (Italic): *text*
        
        // Use RegexOptions.Singleline to allow . to match newlines
        // Updated patterns to be non-greedy and allow newlines
        string pattern = @"(!\[.*?\]\(.*?\))|(\[.*?\]: # \(.*?\))|(\*\*(?:.|\n)*?\*\*)|(\*(?:.|\n)*?\*)";
        
        var matches = Regex.Matches(text, pattern, RegexOptions.Singleline);
        
        int lastIndex = 0;
        
        foreach (Match match in matches)
        {
            string val = match.Value;
            
            if (match.Index > lastIndex)
            {
                string beforeText = text.Substring(lastIndex, int.Max(match.Index - lastIndex, 0));
                AddTextWithLineBreaks(p.Inlines, beforeText);
            }
            
            if (val.StartsWith("![") && val.Contains("](") && val.EndsWith(")"))
            {
                var imgMatch = Regex.Match(val, @"!\[(.*?)\]\((.*?)\)", RegexOptions.Singleline);
                if (imgMatch.Success)
                {
                    string altText = imgMatch.Groups[1].Value;
                    string url = imgMatch.Groups[2].Value;
                    try
                    {
                        var image = new Image();
                        BitmapImage bitmap = null;

                        if (isStreaming && _streamingImageCache.TryGetValue(url, out var cached))
                        {
                            bitmap = cached;
                        }
                        else
                        {
                            bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.UriSource = new Uri(url, UriKind.RelativeOrAbsolute);
                            bitmap.CacheOption = BitmapCacheOption.OnLoad; 
                            
                            // If streaming, use default caching (don't ignore cache) to prevent flickering.
                            // If NOT streaming (finished), ignore cache to ensure we see the latest file.
                            if (!isStreaming)
                            {
                                Console.WriteLine("Ignoring cache for image");
                                bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                                _streamingImageCache.Remove(url);
                            }
                            
                            bitmap.EndInit();
                            if (bitmap.CanFreeze) bitmap.Freeze();
                            
                            if (isStreaming)
                            {
                                _streamingImageCache[url] = bitmap;
                            }
                        }
                        
                        image.Source = bitmap;
                        image.Stretch = Stretch.Uniform;
                        image.MaxWidth = 2048;
                        if (!string.IsNullOrEmpty(altText)) image.ToolTip = altText;
                        p.Inlines.Add(new InlineUIContainer(image));
                    }
                    catch
                    {
                        AddTextWithLineBreaks(p.Inlines, val);
                    }
                }
                else
                {
                     AddTextWithLineBreaks(p.Inlines, val);
                }
            }
            else if (val.StartsWith("[") && val.Contains("]: # ("))
            {
                var commentMatch = Regex.Match(val, @"\[(.*?)\]\((.*?)\)", RegexOptions.Singleline);
                if (commentMatch.Success)
                {
                    var run = new Run(commentMatch.Groups[2].Value);
                    run.Foreground = Brushes.Transparent;
                    run.FontSize = 0.001;
                    p.Inlines.Add(run);
                }
                
            }
            else if (val.StartsWith("**"))
            {
                string content = val.Substring(2, int.Max(val.Length - 4, 0));
                AddTextWithLineBreaks(p.Inlines, content, fontWeight: FontWeights.Bold);
            }
            else if (val.StartsWith("*"))
            {
                string content = val.Substring(1, int.Max(val.Length - 2, 0));
                AddTextWithLineBreaks(p.Inlines, content, foreground: Brushes.Gray);
            }
            
            lastIndex = match.Index + match.Length;
        }
        
        if (lastIndex < text.Length)
        {
            AddTextWithLineBreaks(p.Inlines, text.Substring(lastIndex));
        }
    }

    private void AddTextWithLineBreaks(InlineCollection inlines, string text, FontWeight? fontWeight = null, Brush? foreground = null)
    {
        var parts = text.Split('\n');
        for (int i = 0; i < parts.Length; i++)
        {
            if (i > 0) inlines.Add(new LineBreak());
            
            string part = parts[i];
            if (part.EndsWith("\r")) part = part.Substring(0, int.Max(part.Length - 1, 0));
            
            // Even empty strings need to be processed if they are part of multiline content to maintain structure,
            // but LineBreak handles the newline.
            
            if (!string.IsNullOrEmpty(part))
            {
                var run = new Run(part);
                if (fontWeight.HasValue) run.FontWeight = fontWeight.Value;
                if (foreground != null) run.Foreground = foreground;
                inlines.Add(run);
            }
        }
    }
}
