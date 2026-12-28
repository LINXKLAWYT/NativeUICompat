using Badge = NativeUI.UIMenuItem.BadgeStyle;

namespace NativeUI.Internal
{
    internal static class Badges
    {
        public static string Dictionary(Badge badge)
        {
            switch (badge)
            {
                case Badge.Sale: return "mpshopsale";
                case Badge.Audio1:
                case Badge.Audio2:
                case Badge.Audio3:
                case Badge.AudioInactive:
                case Badge.AudioMute: return "mpleaderboard";
                default: return "commonmenu";
            }
        }

        /// <summary>Plain white icons, which have to turn black over the highlighted row.</summary>
        public static bool IsWhite(Badge badge) =>
            badge == Badge.Lock || badge == Badge.Tick || badge == Badge.Crown || badge == Badge.Alert || badge >= Badge.ArrowLeft;

        public static string Texture(Badge badge, bool selected)
        {
            string s = selected ? "_b" : "_a";
            switch (badge)
            {
                case Badge.BronzeMedal: return "mp_medal_bronze";
                case Badge.GoldMedal: return "mp_medal_gold";
                case Badge.SilverMedal: return "medal_silver";
                case Badge.Alert: return "mp_alerttriangle";
                case Badge.Crown: return "mp_hostcrown";
                case Badge.Ammo: return "shop_ammo_icon" + s;
                case Badge.Armour: return "shop_armour_icon" + s;
                case Badge.Barber: return "shop_barber_icon" + s;
                case Badge.Clothes: return "shop_clothing_icon" + s;
                case Badge.Franklin: return "shop_franklin_icon" + s;
                case Badge.Bike: return "shop_garage_bike_icon" + s;
                case Badge.Car: return "shop_garage_icon" + s;
                case Badge.Gun: return "shop_gunclub_icon" + s;
                case Badge.Heart: return "shop_health_icon" + s;
                case Badge.Makeup: return "shop_makeup_icon" + s;
                case Badge.Mask: return "shop_mask_icon" + s;
                case Badge.Michael: return "shop_michael_icon" + s;
                case Badge.Tatoo: return "shop_tattoos_icon" + s;
                case Badge.Trevor: return "shop_trevor_icon" + s;
                case Badge.Lock: return "shop_lock";
                case Badge.Star: return "shop_new_star";
                case Badge.Tick: return "shop_tick_icon";
                case Badge.Sale: return "saleicon";
                case Badge.ArrowLeft: return "arrowleft";
                case Badge.ArrowRight: return "arrowright";
                case Badge.Audio1: return "leaderboard_audio_1";
                case Badge.Audio2: return "leaderboard_audio_2";
                case Badge.Audio3: return "leaderboard_audio_3";
                case Badge.AudioInactive: return "leaderboard_audio_inactive";
                case Badge.AudioMute: return "leaderboard_audio_mute";
                default: return "";
            }
        }
    }
}
