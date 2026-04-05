using System;
using System.Windows;

namespace XLRaterUI.Utilities
{
    /// <summary>
    /// Utility class for loading WPF resources in Excel add-in context
    /// where Application.Current may be null or resources not properly initialized
    /// </summary>
    public static class ResourceLoader
    {
        /// <summary>
        /// Loads color resources with fallback mechanism for Excel add-in environments
        /// </summary>
        /// <param name="window">The WPF window to load resources into</param>
        /// <param name="relativePath">Relative path to resource dictionary (e.g., "Resources/Colors.xaml")</param>
        /// <param name="packUri">Pack URI for resource (e.g., "pack://application:,,,/XLRaterUI;component/Resources/Colors.xaml")</param>
        public static void LoadColorResources(Window window, string relativePath, string packUri)
        {
            if (window == null)
                return;

            try
            {
                // Primary: Try to merge Application resources (works if Application.Current is initialized)
                if (Application.Current != null && Application.Current.Resources != null)
                {
                    if (window.Resources.Count == 0)
                    {
                        window.Resources.MergedDictionaries.Add(Application.Current.Resources);
                    }
                }
                else
                {
                    // Fallback 1: Load resource dictionary from relative path
                    LoadResourceFromPath(window, relativePath);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ResourceLoader: Primary method failed - {ex.Message}");

                // Fallback 2: Try pack URI (guaranteed in compiled assembly)
                try
                {
                    LoadResourceFromUri(window, packUri);
                }
                catch (Exception packEx)
                {
                    System.Diagnostics.Debug.WriteLine($"ResourceLoader: Pack URI method failed - {packEx.Message}");
                    // Suppress error - window will use default styling
                }
            }
        }

        /// <summary>
        /// Loads resource dictionary from relative file path
        /// </summary>
        private static void LoadResourceFromPath(Window window, string relativePath)
        {
            var colorDict = new ResourceDictionary();
            colorDict.Source = new Uri(relativePath, UriKind.RelativeOrAbsolute);
            window.Resources.MergedDictionaries.Add(colorDict);
            System.Diagnostics.Debug.WriteLine($"ResourceLoader: Successfully loaded resources from {relativePath}");
        }

        /// <summary>
        /// Loads resource dictionary from pack URI
        /// </summary>
        private static void LoadResourceFromUri(Window window, string packUri)
        {
            var colorDict = new ResourceDictionary();
            colorDict.Source = new Uri(packUri);
            window.Resources.MergedDictionaries.Add(colorDict);
            System.Diagnostics.Debug.WriteLine($"ResourceLoader: Successfully loaded resources from pack URI");
        }

        /// <summary>
        /// Convenience method for loading Colors.xaml with default paths
        /// </summary>
        /// <param name="window">The WPF window to load resources into</param>
        public static void LoadColorsDictionary(Window window)
        {
            LoadColorResources(
                window,
                "Resources/Colors.xaml",
                "pack://application:,,,/XLRaterUI;component/Resources/Colors.xaml"
            );
        }
    }
}
