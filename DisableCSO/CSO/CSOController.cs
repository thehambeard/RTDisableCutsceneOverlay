using DisableCSO.Utility;
using Kingmaker.PubSubSystem.Core;
using Kingmaker;
using Kingmaker.Code.UI.MVVM.View.Common.PC;
using Kingmaker.Code.UI.MVVM.View.Common.Console;
using UnityEngine;

namespace DisableCSO.CSO
{
    internal class CSOController : IModEventHandler, IAreaLoadingStagesHandler
    {
        public int Priority => 100;

        public void HandleModDisable()
        {
            EventBus.Unsubscribe(this);
            SetCSO();
        }

        public void HandleModEnable()
        {
            EventBus.Subscribe(this);
            SetCSO();
        }

        public void OnAreaLoadingComplete() => SetCSO();

        public void OnAreaScenesLoaded() { }

        public static void SetCSO()
        {
            var contmode = Game.Instance.m_ControllerMode;
            Main.Logger.Log($"Controller mode = {contmode}");
            //var common = (CommonPCView) Game.Instance.RootUiContext.m_CommonView;
            //var console = (CommonConsoleView) Game.Instance.RootUiContext.m_CommonView;

            if (contmode == Game.ControllerModeType.Mouse)
            {
                var common = (CommonPCView)Game.Instance.RootUiContext.m_CommonView;

                if (common == null)
                    return;

                var overlay = common.transform.Find("FadeCanvas/FadeScreenView/CutscenesOverlay");

                if (overlay == null)
                    return;

                foreach (Transform transform in overlay.transform)
                    transform.gameObject.SetActive(!Main.ModEntry.Enabled || Main.Settings.LetterBox && (transform.name == "TopLBX" || transform.name == "BotLBX"));
            }
            else if (contmode == Game.ControllerModeType.Gamepad)
            {
                var common = (CommonConsoleView)Game.Instance.RootUiContext.m_CommonView;

                if (common == null)
                    return;

                var overlay = common.transform.Find("FadeCanvas/FadeScreenView/CutscenesOverlay");

                if (overlay == null)
                    return;

                foreach (Transform transform in overlay.transform)
                    transform.gameObject.SetActive(!Main.ModEntry.Enabled || Main.Settings.LetterBox && (transform.name == "TopLBX" || transform.name == "BotLBX"));
            }
            else 
            {
                return;
            }
        }
    }
}
