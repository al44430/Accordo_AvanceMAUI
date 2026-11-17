using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;

namespace Accordo_AvanceMAUI
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
              ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
                                     ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Habilita dibujo de borde a borde (Edge-to-Edge) detrás de barras del sistema
            if (Window != null)
            {
                WindowCompat.SetDecorFitsSystemWindows(Window, false);
            }
        }
    }
}