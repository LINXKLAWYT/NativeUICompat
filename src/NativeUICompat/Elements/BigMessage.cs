using System;
using GTA;
using NativeUI.Internal;

namespace NativeUI
{
    /// <summary>The large messages in the middle of the screen, such as "Mission passed".</summary>
    public class BigMessageHandler
    {
        private Movie _movie;
        private int _start, _duration;
        private bool _showing, _leaving;

        public void Load()
        {
            if (_movie != null)
                return;
            _movie = new Movie("MP_BIG_MESSAGE_FREEMODE");
            int limit = unchecked(Environment.TickCount + 1000);
            while (!_movie.Loaded && unchecked(Environment.TickCount - limit) < 0)
                Script.Yield();
        }

        public void Dispose()
        {
            _movie?.Dispose();
            _movie = null;
            _showing = _leaving = false;
        }

        private void Show(int time, string method, params object[] arguments)
        {
            // Start clean: a message that was leaving would take the new one with it.
            Dispose();
            Load();
            _movie.Call(method, arguments);
            _start = Environment.TickCount;
            _duration = time;
            _showing = true;
        }

        public void ShowMissionPassedMessage(string msg, int time = 5000) => Show(time, "SHOW_MISSION_PASSED_MESSAGE", msg, "", 100, true, 0, true);
        public void ShowColoredShard(string msg, string desc, HudColor textColor, HudColor bgColor, int time = 5000) =>
            Show(time, "SHOW_SHARD_CENTERED_MP_MESSAGE", msg, desc, (int)textColor, (int)bgColor);
        public void ShowOldMessage(string msg, int time = 5000) => Show(time, "SHOW_MISSION_PASSED_MESSAGE", msg);
        public void ShowSimpleShard(string title, string subtitle, int time = 5000) => Show(time, "SHOW_SHARD_CREW_RANKUP_MP_MESSAGE", title, subtitle);
        public void ShowRankupMessage(string msg, string subtitle, int rank, int time = 5000) => Show(time, "SHOW_BIG_MP_MESSAGE", msg, subtitle, rank, "", "");
        public void ShowWeaponPurchasedMessage(string bigMessage, string weaponName, WeaponHash weapon, int time = 5000) =>
            Show(time, "SHOW_WEAPON_PURCHASED", bigMessage, weaponName, unchecked((int)weapon), "", 100);
        public void ShowMpMessageLarge(string msg, int time = 5000)
        {
            Show(time, "SHOW_CENTERED_MP_MESSAGE_LARGE", msg, "", 100, true, 100);
            _movie.Call("TRANSITION_IN");
        }
        public void ShowCustomShard(string funcName, params object[] paremeters) => Show(5000, funcName, paremeters);

        /// <summary>Draws the message. Call it every frame if you create your own handler.</summary>
        public void Update()
        {
            if (!_showing || _movie == null)
                return;
            _movie.Draw();
            int elapsed = unchecked(Environment.TickCount - _start);
            if (!_leaving && elapsed > _duration)
            {
                _movie.Call("TRANSITION_OUT");
                _leaving = true;
            }
            else if (_leaving && elapsed > _duration + 1000)
                Dispose();
        }
    }

    /// <summary>Handler ready to use from any script: BigMessageThread.MessageInstance.ShowSimpleShard(...)</summary>
    public class BigMessageThread : Script
    {
        public static BigMessageHandler MessageInstance { get; } = new BigMessageHandler();

        public BigMessageThread()
        {
            Tick += (sender, e) => MessageInstance.Update();
            Aborted += (sender, e) => MessageInstance.Dispose();
        }
    }
}
