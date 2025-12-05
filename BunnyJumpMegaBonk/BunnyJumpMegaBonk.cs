using HarmonyLib;
using MelonLoader;
using UnityEngine;
using LuwashaUtilities;

namespace BunnyJumpMegaBonk
{
    public class BunnyJump : MelonMod
    {
        private Fade FadeContext = new Fade();
        private Text TextContext = new Text();
        private bool ShowGUI = false;
        public static bool Enabled = true;
        public static bool HoldJump = false;

        public BunnyJump() { Text.Font = "alagard"; }

        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("Bunny Jump loaded !");
            MelonEvents.OnGUI.Subscribe(BunnyText, 100);

            TextContext.LoadFont();
        }

        public override void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.F5))
            {
                Enabled = !Enabled;
                FadeContext.FadeTimer = 0f;
                FadeContext.FadeAlpha = 1f;

                if (!ShowGUI){
                    ShowGUI = true;
                    FadeContext.IsFading = true;
                }
            }

            ShowGUI = FadeContext.Launch(ShowGUI);

            HoldJump = Enabled && Input.GetKey(KeyCode.Space);
        }

        private void BunnyText()
        {
            if (!ShowGUI)
                return;

            if (TextContext.TextFont == null)
                TextContext.LoadFont();

            var labelStyle = LuwashaUtilities.GUI.GetStyle("Label")
                .WithAlignment(TextAnchor.UpperCenter)
                .WithFontSize(50)
                .WithFont(TextContext.TextFont)
                .WithTextAlpha(FadeContext.FadeAlpha);

            LuwashaUtilities.GUI.Label(175, 500, 350, 200, $"BunnyJump {(Enabled ? "enabled" : "disabled")}", labelStyle);
        }

        [HarmonyPatch]
        private static class StartGroundedPatch
        {
            [HarmonyPatch(typeof(Il2Cpp.PlayerMovement), "StartGrounded")]
            private static void Postfix(Il2Cpp.PlayerMovement __instance)
            {
                if (!Enabled || !HoldJump || __instance.cancellingGrounded)
                    return;

                __instance.Jump();
            }
        }
    }
}
