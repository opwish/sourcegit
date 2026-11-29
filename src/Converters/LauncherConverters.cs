using System;
using System.Collections.Generic;
using System.Globalization;

using Avalonia.Data.Converters;

namespace SourceGit.Converters
{
    public static class LauncherConverters
    {
        public class PageMatchesSearchConverter : IMultiValueConverter
        {
            public object Convert(IList<object> values, Type targetType, object parameter, CultureInfo culture)
            {
                if (values.Count < 2 || values[0] is not ViewModels.LauncherPage page)
                    return false;

                if (values[1] is not string filter || string.IsNullOrWhiteSpace(filter))
                    return true;

                filter = filter.Trim();

                if (!page.Node.IsRepository)
                    return App.Text("PageTabBar.Welcome.Title").Contains(filter, StringComparison.OrdinalIgnoreCase);

                return page.Node.Name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                    page.Node.Id.Contains(filter, StringComparison.OrdinalIgnoreCase);
            }

            public object ConvertBack(IList<object> values, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotSupportedException();
            }
        }

        public static readonly PageMatchesSearchConverter PageMatchesSearch = new PageMatchesSearchConverter();
    }
}
