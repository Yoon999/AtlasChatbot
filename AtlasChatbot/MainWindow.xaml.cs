using System;
using System.Windows;
using Wpf.Ui;
using Wpf.Ui.Controls;
using AtlasChatbot.ViewModels;

namespace AtlasChatbot;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : FluentWindow
{
    public MainWindow()
    {
        InitializeComponent();
        
        var pageService = new PageService();
        
        // NavigationView에 PageService 설정
        RootNavigation.SetPageService(pageService);

        Loaded += (sender, args) =>
        {
            // 초기 페이지 로드
            RootNavigation.Navigate(typeof(ChatPage));
        };
    }
}

public class PageService : IPageService
{
    public T? GetPage<T>() where T : class
    {
        if (!typeof(FrameworkElement).IsAssignableFrom(typeof(T)))
            return null;

        return GetPage(typeof(T)) as T;
    }

    public FrameworkElement? GetPage(Type pageType)
    {
        if (!typeof(FrameworkElement).IsAssignableFrom(pageType))
            return null;

        if (pageType == typeof(ChatPage))
        {
            var page = new ChatPage();
            page.DataContext = App.ChatViewModel;
            return page;
        }
        
        if (pageType == typeof(SettingsPage))
        {
            var page = new SettingsPage();
            page.DataContext = App.SettingsViewModel;
            return page;
        }

        if (pageType == typeof(CharactersPage))
        {
            var page = new CharactersPage();
            page.DataContext = App.CharactersViewModel;
            return page;
        }

        if (pageType == typeof(UserPersonasPage))
        {
            var page = new UserPersonasPage();
            page.DataContext = App.UserPersonasViewModel;
            return page;
        }

        return Activator.CreateInstance(pageType) as FrameworkElement;
    }
}
