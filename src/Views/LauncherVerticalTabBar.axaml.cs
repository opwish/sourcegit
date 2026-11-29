using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace SourceGit.Views
{
    public partial class LauncherVerticalTabBar : LauncherTabBarBase
    {
        protected override string CloseFollowingTabsTextKey => "PageTabBar.Tab.CloseBelow";

        public LauncherVerticalTabBar()
        {
            InitializeComponent();
        }

        private void OnTabsSelectionChanged(object sender, SelectionChangedEventArgs _)
        {
            if (sender is ListBox { SelectedItem: { } selected } list)
                list.ScrollIntoView(selected);
        }

        private void OnClearSearch(object _, RoutedEventArgs e)
        {
            SearchTextBox.Text = string.Empty;
            SearchTextBox.Focus();
            e.Handled = true;
        }

        private void OnSearchBoxKeyDown(object _, KeyEventArgs e)
        {
            if (e.Key != Key.Escape || string.IsNullOrEmpty(SearchTextBox.Text))
                return;

            SearchTextBox.Text = string.Empty;
            e.Handled = true;
        }
    }
}
