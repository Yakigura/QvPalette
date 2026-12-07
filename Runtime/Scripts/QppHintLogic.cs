using UnityEngine;

namespace Yakigura.QvPalette
{
    /// <summary>
    /// 初回ガイド（QppHint）の純ロジック。
    /// Udon ランタイムからそのまま呼べる静的関数だけで構成し、EditMode テストからも検証できる。
    /// </summary>
    public static class QppHintLogic
    {
        public const float DEFAULT_DISPLAY_SECONDS = 6f;
        public const float DEFAULT_FADE_IN_SECONDS = 0.35f;
        public const float DEFAULT_FADE_OUT_SECONDS = 0.5f;

        public const int DISMISS_NONE = 0;
        public const int DISMISS_TOOL_PICKUP = 1;
        public const int DISMISS_LOCAL_DRAWING = 2;
        public const int DISMISS_PALETTE_OPENED = 3;
        public const int DISMISS_TIMEOUT = 4;
        public const int DISMISS_PEN_DROPPED = 5;

        /// <summary>
        /// ヒントを出してよいか。
        /// すでに見た・表示中・ツール保持中・パレット表示中も出さない。
        /// </summary>
        public static bool CanShowHint(
            bool hasSeen,
            bool isCurrentlyShowing,
            bool isHoldingAnyTool,
            bool isPaletteOpen)
        {
            if (hasSeen) return false;
            if (isCurrentlyShowing) return false;
            if (isHoldingAnyTool) return false;
            if (isPaletteOpen) return false;
            return true;
        }

        /// <summary>
        /// 消える条件のいずれかを満たしたか判定し、該当する理由コード（DISMISS_*）を返す。
        /// いずれも満たさなければ DISMISS_NONE。
        /// </summary>
        public static int EvaluateDismissReason(
            bool isShowing,
            bool toolPickedUp,
            bool localPlayerStartedDrawing,
            bool paletteOpened,
            float elapsedSeconds,
            float displayDurationSeconds,
            bool penDropped)
        {
            if (!isShowing) return DISMISS_NONE;
            if (toolPickedUp) return DISMISS_TOOL_PICKUP;
            if (localPlayerStartedDrawing) return DISMISS_LOCAL_DRAWING;
            if (paletteOpened) return DISMISS_PALETTE_OPENED;
            if (penDropped) return DISMISS_PEN_DROPPED;
            if (displayDurationSeconds >= 0f && elapsedSeconds >= displayDurationSeconds) return DISMISS_TIMEOUT;
            return DISMISS_NONE;
        }

        /// <summary>描画による消去は、ヒント表示中かつ自分が持っているペンの描画だけに絞る。</summary>
        public static bool IsLocalDrawingDismissal(bool isShowing, bool isHeldByLocalPlayer, bool isDrawing)
        {
            return isShowing && isHeldByLocalPlayer && isDrawing;
        }

        /// <summary>フェードイン／フェードアウトの不透明度（0〜1）を 1 ステップ進める。</summary>
        public static float StepFadeAlpha(
            float currentAlpha,
            bool fadingIn,
            float deltaTime,
            float fadeInSeconds,
            float fadeOutSeconds)
        {
            float target = fadingIn ? 1f : 0f;
            float duration = fadingIn ? fadeInSeconds : fadeOutSeconds;
            if (duration <= 0.001f) return target;
            float step = (deltaTime > 0f ? deltaTime : 0f) / duration;
            return Mathf.MoveTowards(currentAlpha, target, step);
        }
    }
}
