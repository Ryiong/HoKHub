using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace HoKHub.Theme
{
    public static class TextBoxHelper
    {
        public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.RegisterAttached(
            "Placeholder",
            typeof(string),
            typeof(TextBoxHelper),
            new PropertyMetadata(string.Empty)
        );

        public static string GetPlaceholder(DependencyObject obj) => 
            (string)obj.GetValue(PlaceholderProperty);

        public static void SetPlaceholder(DependencyObject obj, string value) =>
            obj.SetValue(PlaceholderProperty, value);
    }
}
