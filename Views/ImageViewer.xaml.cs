using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Media.Animation;

namespace PizzaMania.Views
{
    public partial class ImageViewer : Window
    {
        private Storyboard? _fadeOutStoryboard;

        public ImageViewer()
        {
            InitializeComponent();

            // Запускаем анимацию появления
            var fadeIn = Resources["FadeInStoryboard"] as Storyboard;
            if (fadeIn != null)
            {
                BeginStoryboard(fadeIn);
            }

            _fadeOutStoryboard = Resources["FadeOutStoryboard"] as Storyboard;
        }

        public void SetImage(string imagePath, string title)
        {
            TitleText.Text = title;

            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath, UriKind.RelativeOrAbsolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                bitmap.EndInit();
                bitmap.Freeze();

                ImageViewerImage.Source = bitmap;
            }
            catch
            {
                // Если картинка не загрузилась, показываем заглушку
                ImageViewerImage.Source = null;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            CloseWithAnimation();
        }

        private void Background_Click(object sender, RoutedEventArgs e)
        {
            CloseWithAnimation();
        }

        private void CloseWithAnimation()
        {
            if (_fadeOutStoryboard != null)
            {
                BeginStoryboard(_fadeOutStoryboard);
            }
            else
            {
                DialogResult = false;
                Close();
            }
        }

        private void FadeOutCompleted(object sender, System.EventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // Закрытие по Escape
        protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                CloseWithAnimation();
            }
            base.OnKeyDown(e);
        }
    }
}