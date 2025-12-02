using HarmonyLib;
using MelonLoader;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace BunnyJumpMegaBonk
{
    public static class BunnyState
    {
        public static bool Enabled = true;
        public static bool HoldJump = false;
        public static bool ShowGUI = false;
        public static bool isFading = false;
    }

    public class BunnyJump : MelonMod
    {
        private Font alagardFont = null;
        private float fadeAlpha = 0f;
        private float fadeDuration = 2f;
        private float fadeTimer = 0f;

        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("Bunny Jump loaded !");
            MelonEvents.OnGUI.Subscribe(BunnyText, 100);
            LoadFont();
        }

        public override void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.F5))
            {
                BunnyState.Enabled = !BunnyState.Enabled;
                fadeTimer = 0f;
                fadeAlpha = 1f;

                if (!BunnyState.ShowGUI){
                    BunnyState.ShowGUI = true;
                    BunnyState.isFading = true;
                }
            }

            if (BunnyState.isFading)
            {
                fadeTimer += Time.deltaTime;

                if (fadeTimer < fadeDuration * 0.7f)
                {
                    fadeAlpha = 1f;
                }
                else
                {
                    float fadeOutProgress = (fadeTimer - fadeDuration * 0.7f) / (fadeDuration * 0.3f);
                    fadeAlpha = Mathf.Lerp(1f, 0f, fadeOutProgress);
                }

                if (fadeTimer >= fadeDuration)
                {
                    BunnyState.ShowGUI = false;
                    BunnyState.isFading = false;
                    fadeAlpha = 0f;
                }
            }

            BunnyState.HoldJump = BunnyState.Enabled && Input.GetKey(KeyCode.Space);
        }

        private void BunnyText()
        {
            if (!BunnyState.ShowGUI)
                return;

            var labelStyle = GUI.skin.GetStyle("Label");
            labelStyle.alignment = TextAnchor.UpperCenter;
            labelStyle.fontSize = 50;

            if (alagardFont != null)
                labelStyle.font = alagardFont;
            else
                LoadFont();

            Color color = labelStyle.normal.textColor;
            color.a = fadeAlpha;
            labelStyle.normal.textColor = color;

            GUI.Label(new Rect(Screen.width / 2 - 175, Screen.height / 2 - 500, 350, 200), $"BunnyJump {(BunnyState.Enabled ? "enabled" : "disabled")}", labelStyle);
        }

        private void LoadFont()
        {
            alagardFont = Resources
                    .FindObjectsOfTypeAll<Font>()
                    .FirstOrDefault(f => f.name == "alagard");
        }

        [HarmonyPatch]
        private static class StartGroundedPatch
        {
            [HarmonyPatch(typeof(Il2Cpp.PlayerMovement), "StartGrounded")]
            private static void Postfix(Il2Cpp.PlayerMovement __instance)
            {
                if (!BunnyState.Enabled || !BunnyState.HoldJump || __instance.cancellingGrounded)
                    return;

                __instance.Jump();
            }
        }
    }
}
