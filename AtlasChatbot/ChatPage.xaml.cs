using AtlasChatbot.Models;
using AtlasChatbot.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace AtlasChatbot;

public partial class ChatPage : Page
{
    public ChatPage()
    {
        InitializeComponent();
    }
    
    private void MessageInput_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
            {
                return; // Shift + Enter인 경우, 그냥 리턴하여 줄바꿈 처리
            }
            
            e.Handled = true; // TextBox에 줄바꿈 기호가 들어가는 것을 막음

            if (DataContext is ChatViewModel viewModel)
            {
                if (viewModel.SendMessageCommand.CanExecute(null))
                {
                    viewModel.SendMessageCommand.Execute(null);
                }
            }
        }
    }

    private void SessionTitle_LostFocus(object sender, System.Windows.RoutedEventArgs e)
    {
        if (sender is TextBox textBox && textBox.DataContext is ChatSession session)
        {
            if (DataContext is ChatViewModel viewModel)
            {
                viewModel.UpdateSessionTitleCommand.Execute(session);
            }
        }
    }

    private void SessionTitle_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            // Remove focus to trigger LostFocus and update
            if (sender is TextBox textBox)
            {
                // Move focus to parent or somewhere else
                Keyboard.ClearFocus();
            }
            e.Handled = true;
        }
    }

    private void ScrollToTop_Click(object sender, RoutedEventArgs e)
    {
        AnimateScroll(ChatScrollViewer, 0);
    }

    private void ScrollToBottom_Click(object sender, RoutedEventArgs e)
    {
        AnimateScroll(ChatScrollViewer, ChatScrollViewer.ScrollableHeight);
    }

    private void AnimateScroll(ScrollViewer scrollViewer, double toValue)
    {
        DoubleAnimation verticalAnimation = new DoubleAnimation();
        verticalAnimation.From = scrollViewer.VerticalOffset;
        verticalAnimation.To = toValue;
        verticalAnimation.Duration = new Duration(TimeSpan.FromMilliseconds(500));
        verticalAnimation.EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut };

        Storyboard.SetTarget(verticalAnimation, scrollViewer);
        Storyboard.SetTargetProperty(verticalAnimation, new PropertyPath(ScrollViewerBehavior.VerticalOffsetProperty));
        
        Storyboard storyboard = new Storyboard();
        storyboard.Children.Add(verticalAnimation);
        
        storyboard.Begin();
    }
}

public class ScrollViewerBehavior
{
    public static readonly DependencyProperty VerticalOffsetProperty =
        DependencyProperty.RegisterAttached("VerticalOffset", typeof(double), typeof(ScrollViewerBehavior), new UIPropertyMetadata(0.0, OnVerticalOffsetChanged));

    public static void SetVerticalOffset(FrameworkElement target, double value)
    {
        target.SetValue(VerticalOffsetProperty, value);
    }

    public static double GetVerticalOffset(FrameworkElement target)
    {
        return (double)target.GetValue(VerticalOffsetProperty);
    }

    private static void OnVerticalOffsetChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
    {
        if (target is ScrollViewer scrollViewer)
        {
            scrollViewer.ScrollToVerticalOffset((double)e.NewValue);
        }
    }
}
