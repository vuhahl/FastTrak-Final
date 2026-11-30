using Android.App;
using Android.Runtime;

namespace FastTrak
{
#if DEBUG
    [Application(NetworkSecurityConfig = "@xml/catalog_debug_network")]
#else
    [Application]
#endif
    public class MainApplication : MauiApplication
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
