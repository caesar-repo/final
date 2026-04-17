using final.Data;
using final.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace final
{
    public static class MauiProgram
    {
        
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddHttpClient<IClothingService,apiService>();
            builder.Services.AddHttpClient<IOrderService, OrderService>();
            builder.Services.AddSingleton<ICartService,CartService>();
            builder.Services.AddSingleton<StoreContext>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<CartPage>();
            builder.Services.AddSingleton<ViewModels.StoreViewModel>();
            builder.Services.AddSingleton<ViewModels.CartViewModel>();
            builder.Services.AddDbContext<StoreContext>(options => options.UseSqlite("Data Source = store.db"), ServiceLifetime.Singleton);

            return builder.Build();
        }
    }
}
