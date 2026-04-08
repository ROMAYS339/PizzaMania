using System;
using System.Collections.Generic;
using System.Windows.Media.Imaging;
using System.Diagnostics;

namespace PizzaMania.Helpers
{
    public static class ImageHelper
    {
        private static readonly Dictionary<string, BitmapImage?> _imageCache = new Dictionary<string, BitmapImage?>();

        public static BitmapImage? LoadImage(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                Debug.WriteLine($"[ImageHelper] Путь пустой");
                return GetPlaceholderImage();
            }

            if (_imageCache.ContainsKey(relativePath))
            {
                Debug.WriteLine($"[ImageHelper] Из кэша: {relativePath}");
                return _imageCache[relativePath];
            }

            Debug.WriteLine($"[ImageHelper] Загружаем: {relativePath}");

            // Пробуем разные варианты путей
            string[] possiblePaths = {
                relativePath,
                $"/{relativePath}",
                $"pack://application:,,,/{relativePath}",
                $"/Resources/Images/{System.IO.Path.GetFileName(relativePath)}",
                $"Resources/Images/{System.IO.Path.GetFileName(relativePath)}"
            };

            foreach (var path in possiblePaths)
            {
                try
                {
                    Debug.WriteLine($"[ImageHelper] Пробуем путь: {path}");
                    var uri = new Uri(path, UriKind.RelativeOrAbsolute);
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = uri;
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                    bitmap.EndInit();
                    bitmap.Freeze();

                    Debug.WriteLine($"[ImageHelper] Успех: {path}");
                    _imageCache[relativePath] = bitmap;
                    return bitmap;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[ImageHelper] Ошибка: {path} - {ex.Message}");
                }
            }

            Debug.WriteLine($"[ImageHelper] Все пути не удались, возвращаем заглушку");
            var placeholder = GetPlaceholderImage();
            _imageCache[relativePath] = placeholder;
            return placeholder;
        }

        private static BitmapImage? GetPlaceholderImage()
        {
            if (_imageCache.ContainsKey("__placeholder__"))
                return _imageCache["__placeholder__"];

            // Создаем программную заглушку (серый квадрат с текстом)
            try
            {
                // Пробуем загрузить placeholder.png
                string[] placeholderPaths = {
                    "/Resources/Images/placeholder.png",
                    "pack://application:,,,/Resources/Images/placeholder.png",
                    "Resources/Images/placeholder.png"
                };

                foreach (var path in placeholderPaths)
                {
                    try
                    {
                        var uri = new Uri(path, UriKind.RelativeOrAbsolute);
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = uri;
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        bitmap.Freeze();
                        _imageCache["__placeholder__"] = bitmap;
                        return bitmap;
                    }
                    catch { }
                }

                // Если нет placeholder.png, создаем пустую заглушку
                var emptyBitmap = new BitmapImage();
                emptyBitmap.BeginInit();
                emptyBitmap.UriSource = new Uri("pack://application:,,,/", UriKind.RelativeOrAbsolute);
                emptyBitmap.EndInit();
                _imageCache["__placeholder__"] = emptyBitmap;
                return emptyBitmap;
            }
            catch
            {
                return null;
            }
        }

        public static string GetPizzaImagePath(string? pizzaName)
        {
            if (string.IsNullOrWhiteSpace(pizzaName))
                return "Resources/Images/placeholder.png";

            string fileName = pizzaName.ToLower() switch
            {
                "маргарита" => "margherita.jpg",
                "пепперони" => "pepperoni.jpg",
                "гавайская" => "hawaiian.jpg",
                "четыре сыра" => "four_cheese1.jpg",
                "мясная" => "meat1.jpg",
                "кола 0.5л" => "cola.jpg",
                "картофель фри" => "fries1.jpg",
                "чесночные палочки" => "garlic_bread.jpg",
                "сырный соус" => "cheese_sauce.jpg",
                _ => "placeholder.png"
            };

            string result = $"Resources/Images/{fileName}"; // без ведущего слеша
            Debug.WriteLine($"[ImageHelper] GetPizzaImagePath: {pizzaName} -> {result}");
            return result;
        }
        public static void ClearCache()
        {
            _imageCache.Clear();
        }
    }
}