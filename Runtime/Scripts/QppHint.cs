using TMPro;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Yakigura.QvPalette
{
    /// <summary>
    /// 初めてペンを持ったときに 1 回だけ出る案内バブル（ローカル専用・非同期）。
    /// デスクトップは頭基準の視界の上寄り中央に追従し、VR は表示した瞬間の頭前方に固定配置する。
    /// </summary>
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class QppHint : UdonSharpBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private QppPaletteTool[] paletteTools;
        [SerializeField] private QppPenBinding[] bindings;
        [SerializeField] private QppPaletteUI ui;
        [SerializeField] private QppFavorites favorites;

        [Header("Bubble UI")]
        [SerializeField] private Transform bubbleRoot;
        [SerializeField] private Renderer bubbleBackgroundRenderer;
        [SerializeField] private Renderer bubbleIconRenderer;
        [SerializeField] private TextMeshPro bubbleText;

        [Header("Behavior")]
        [SerializeField] private float displayDurationSeconds = QppHintLogic.DEFAULT_DISPLAY_SECONDS;
        [SerializeField] private float fadeInSeconds = QppHintLogic.DEFAULT_FADE_IN_SECONDS;
        [SerializeField] private float fadeOutSeconds = QppHintLogic.DEFAULT_FADE_OUT_SECONDS;
        [SerializeField] private float checkIntervalSeconds = 0.2f;

        [Header("Bubble Appearance")]
        [SerializeField] private Color backgroundColor = new Color(0.10f, 0.11f, 0.14f, 0.80f);
        [SerializeField] private Color textColor = new Color(0.95f, 0.96f, 1.0f, 1.0f);
        [SerializeField] private Color iconColor = Color.white;
        [SerializeField] private Vector3 desktopViewOffsetV3 = new Vector3(0f, 0.14f, 0.70f);
        [SerializeField] private float vrFrontDistance = 1.2f;
        [SerializeField] private float vrVerticalOffset = 0.10f;
        [SerializeField] private float desktopBubbleScale = 4.5f;
        [SerializeField] private float vrBubbleScale = 6.0f;

        // 壁・建物として扱うレイヤー（Default=0, Environment=11）。持っているペン（Pickup）などは含めない。
        private const int VR_OBSTACLE_MASK = (1 << 0) | (1 << 11);
        private const float VR_MIN_FRONT_DISTANCE = 0.35f;

        private const int STATE_IDLE = 0;
        private const int STATE_SHOWING = 1;
        private const int STATE_FADING_OUT = 2;

        private int state = STATE_IDLE;
        private bool hasSeenHint;
        private int activePenSlot = -1;
        private float shownAt = -1f;
        private float fadeAlpha;
        private bool checkLoopScheduled;
        private bool vrPoseLocked;

        private MaterialPropertyBlock bubbleBlock;

        public bool IsShowing => state == STATE_SHOWING;
        public bool HasSeenHint => hasSeenHint;

        private void Start()
        {
            bubbleBlock = new MaterialPropertyBlock();
            if (Utilities.IsValid(bubbleRoot))
            {
                bubbleRoot.gameObject.SetActive(false);
            }
        }

        private void OnDisable()
        {
            if (Utilities.IsValid(bubbleRoot))
            {
                bubbleRoot.gameObject.SetActive(false);
            }
            state = STATE_IDLE;
            activePenSlot = -1;
            fadeAlpha = 0f;
            vrPoseLocked = false;
        }

        /// <summary>自分がペンを持った瞬間に QppPenPickupListener から呼ばれる。</summary>
        public void _OnPenPickup(int penSlot)
        {
            if (hasSeenHint || state != STATE_IDLE) return;

            TryShowHint(penSlot);
        }

        /// <summary>ペンを置いたときに QppPenPickupListener から呼ばれる。</summary>
        public void _OnPenDrop(int penSlot)
        {
            if (state == STATE_SHOWING && penSlot == activePenSlot)
            {
                DismissHint();
            }
        }

        /// <summary>パレットツールを持ったときに QppPaletteTool から呼ばれる。</summary>
        public void _OnToolPickup()
        {
            if (state == STATE_SHOWING)
            {
                DismissHint();
            }
        }

        /// <summary>パレットが開かれたときに QppPaletteUI から呼ばれる。</summary>
        public void _OnPaletteOpened()
        {
            if (state == STATE_SHOWING)
            {
                DismissHint();
            }
        }

        /// <summary>自分が描き始めたときに QppInkObserver 経由で呼ばれる。</summary>
        public void _OnLocalPlayerDrawing()
        {
            if (state == STATE_SHOWING)
            {
                DismissHint();
            }
        }

        /// <summary>表示言語が変わったときに文言を書き直す。</summary>
        public void _RefreshLanguage()
        {
            UpdateBubbleText();
        }

        public void _OnHintTimeout()
        {
            if (state != STATE_SHOWING) return;
            int reason = QppHintLogic.EvaluateDismissReason(
                true, false, false, false,
                Time.time - shownAt, displayDurationSeconds, false);
            if (reason != QppHintLogic.DISMISS_NONE)
            {
                DismissHint();
            }
        }

        /// <summary>表示中の補助チェック（毎フレームではなく SendCustomEventDelayedSeconds で間引く）。</summary>
        public void _CheckHintState()
        {
            checkLoopScheduled = false;
            if (state != STATE_SHOWING) return;

            bool toolHeld = IsAnyToolHeld();
            bool localDrawing = IsLocalActivePenDrawing();
            bool paletteOpen = IsAnyPaletteOpen();
            bool penDropped = !IsBindingHeldByLocal(activePenSlot);
            float elapsed = Time.time - shownAt;

            int reason = QppHintLogic.EvaluateDismissReason(
                true, toolHeld, localDrawing, paletteOpen,
                elapsed, displayDurationSeconds, penDropped);
            if (reason != QppHintLogic.DISMISS_NONE)
            {
                DismissHint();
                return;
            }

            ScheduleCheckLoop();
        }

        public override void PostLateUpdate()
        {
            if (state == STATE_IDLE) return;

            UpdateBubblePose();

            bool fadingIn = state == STATE_SHOWING;
            fadeAlpha = QppHintLogic.StepFadeAlpha(
                fadeAlpha, fadingIn, Time.deltaTime, fadeInSeconds, fadeOutSeconds);
            ApplyVisuals(fadeAlpha);

            if (state == STATE_FADING_OUT && fadeAlpha <= 0.001f)
            {
                FinishHide();
            }
        }

        private void TryShowHint(int penSlot)
        {
            bool paletteOpen = IsAnyPaletteOpen();
            bool anyHeld = IsAnyToolHeld();

            if (!QppHintLogic.CanShowHint(
                hasSeenHint,
                state != STATE_IDLE, anyHeld, paletteOpen))
            {
                return;
            }

            activePenSlot = penSlot;
            state = STATE_SHOWING;
            shownAt = Time.time;
            fadeAlpha = 0f;
            vrPoseLocked = false;

            _RefreshLanguage();
            UpdateBubblePose();
            ApplyVisuals(0f);
            if (Utilities.IsValid(bubbleRoot))
            {
                bubbleRoot.gameObject.SetActive(true);
            }

            SendCustomEventDelayedSeconds(nameof(_OnHintTimeout), Mathf.Max(0.1f, displayDurationSeconds));
            ScheduleCheckLoop();
        }

        private void DismissHint()
        {
            if (state != STATE_SHOWING) return;
            state = STATE_FADING_OUT;
            MarkHintSeen();
        }

        private void FinishHide()
        {
            if (Utilities.IsValid(bubbleRoot))
            {
                bubbleRoot.gameObject.SetActive(false);
            }
            state = STATE_IDLE;
            activePenSlot = -1;
            fadeAlpha = 0f;
            vrPoseLocked = false;
        }

        private void MarkHintSeen()
        {
            hasSeenHint = true;
        }

        private void ScheduleCheckLoop()
        {
            if (checkLoopScheduled) return;
            checkLoopScheduled = true;
            float interval = checkIntervalSeconds > 0.05f ? checkIntervalSeconds : 0.2f;
            SendCustomEventDelayedSeconds(nameof(_CheckHintState), interval);
        }

        private int ResolveLanguage()
        {
            if (Utilities.IsValid(ui)) return ui.CurrentLanguage();
            if (Utilities.IsValid(favorites) && favorites.LanguageChoice >= 0)
            {
                return QppText.Resolve(favorites.LanguageChoice);
            }
            return QppText.Resolve(QppText.LANG_AUTO);
        }

        private void UpdateBubbleText()
        {
            if (!Utilities.IsValid(bubbleText)) return;
            var localPlayer = Networking.LocalPlayer;
            bool isVR = Utilities.IsValid(localPlayer) && localPlayer.IsUserInVR();
            int lang = ResolveLanguage();
            bubbleText.text = QppText.HintMessage(lang, isVR);
        }

        private void UpdateBubblePose()
        {
            if (!Utilities.IsValid(bubbleRoot)) return;
            var localPlayer = Networking.LocalPlayer;
            if (!Utilities.IsValid(localPlayer)) return;

            bool isVR = localPlayer.IsUserInVR();
            if (isVR && vrPoseLocked) return;

            var head = localPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head);

            Vector3 anchorPos;
            Vector3 upAxis;
            if (isVR)
            {
                // VR は表示した瞬間の頭の前方（水平）に置き、その後は追従しない（頭固定だと酔いやすいため）。
                Vector3 flatForward = head.rotation * Vector3.forward;
                flatForward.y = 0f;
                if (flatForward.sqrMagnitude < 1e-4f)
                {
                    Vector3 flatRight = head.rotation * Vector3.right;
                    flatRight.y = 0f;
                    if (flatRight.sqrMagnitude > 1e-4f)
                    {
                        flatRight = flatRight.normalized;
                        flatForward = new Vector3(-flatRight.z, 0f, flatRight.x);
                    }
                    else
                    {
                        flatForward = Vector3.forward;
                    }
                }
                else
                {
                    flatForward = flatForward.normalized;
                }

                // 前方に壁や建物があるときは、その手前に寄せて、同じ見かけの大きさになるよう縮める
                // （寄せないと、壁の向こう側に出て見えない）。
                float frontDistance = vrFrontDistance;
                RaycastHit hit;
                if (vrFrontDistance > 0.01f
                    && Physics.Raycast(head.position, flatForward, out hit, vrFrontDistance + 0.2f, VR_OBSTACLE_MASK, QueryTriggerInteraction.Ignore))
                {
                    frontDistance = Mathf.Clamp(hit.distance - 0.15f, VR_MIN_FRONT_DISTANCE, vrFrontDistance);
                }

                anchorPos = head.position + flatForward * frontDistance + Vector3.up * vrVerticalOffset;
                upAxis = Vector3.up;
                float scaleRatio = vrFrontDistance > 0.01f ? frontDistance / vrFrontDistance : 1f;
                bubbleRoot.localScale = Vector3.one * (vrBubbleScale * scaleRatio);
                vrPoseLocked = true;
            }
            else
            {
                // デスクトップは頭基準で視界の上寄り中央に追従させる。
                anchorPos = head.position + head.rotation * desktopViewOffsetV3;
                upAxis = head.rotation * Vector3.up;
                bubbleRoot.localScale = Vector3.one * desktopBubbleScale;
            }

            bubbleRoot.position = anchorPos;
            Vector3 awayFromHead = anchorPos - head.position;
            if (awayFromHead.sqrMagnitude > 1e-4f)
            {
                Vector3 lookDir = awayFromHead.normalized;
                if (Mathf.Abs(Vector3.Dot(lookDir, upAxis)) > 0.99f)
                {
                    upAxis = head.rotation * Vector3.up;
                }
                bubbleRoot.rotation = Quaternion.LookRotation(lookDir, upAxis);
            }
        }

        private void ApplyVisuals(float alpha)
        {
            if (Utilities.IsValid(bubbleBackgroundRenderer))
            {
                if (bubbleBlock == null) bubbleBlock = new MaterialPropertyBlock();
                Color bg = backgroundColor;
                bg.a = backgroundColor.a * alpha;
                bubbleBlock.Clear();
                bubbleBackgroundRenderer.GetPropertyBlock(bubbleBlock);
                bubbleBlock.SetColor("_Color", bg);
                bubbleBackgroundRenderer.SetPropertyBlock(bubbleBlock);
            }

            if (Utilities.IsValid(bubbleIconRenderer))
            {
                if (bubbleBlock == null) bubbleBlock = new MaterialPropertyBlock();
                Color ic = iconColor;
                ic.a = iconColor.a * alpha;
                bubbleBlock.Clear();
                bubbleIconRenderer.GetPropertyBlock(bubbleBlock);
                bubbleBlock.SetColor("_Color", ic);
                bubbleIconRenderer.SetPropertyBlock(bubbleBlock);
            }

            if (Utilities.IsValid(bubbleText))
            {
                Color tc = textColor;
                tc.a = textColor.a * alpha;
                bubbleText.color = tc;
            }
        }

        private bool IsBindingHeldByLocal(int slot)
        {
            if (bindings == null || slot < 0 || slot >= bindings.Length) return false;
            QppPenBinding b = bindings[slot];
            return Utilities.IsValid(b) && b.IsHeldByLocalPlayer;
        }

        private bool IsLocalActivePenDrawing()
        {
            if (bindings == null || activePenSlot < 0 || activePenSlot >= bindings.Length) return false;
            QppPenBinding b = bindings[activePenSlot];
            if (!Utilities.IsValid(b)) return false;
            return QppHintLogic.IsLocalDrawingDismissal(state == STATE_SHOWING, b.IsHeldByLocalPlayer, b.IsDrawing);
        }

        private bool IsAnyToolHeld()
        {
            if (paletteTools == null) return false;
            for (int i = 0; i < paletteTools.Length; i++)
            {
                if (Utilities.IsValid(paletteTools[i]) && paletteTools[i].IsHeld) return true;
            }
            return false;
        }

        private bool IsAnyPaletteOpen()
        {
            if (Utilities.IsValid(ui) && Utilities.IsValid(ui.PanelRoot) && ui.PanelRoot.gameObject.activeSelf)
            {
                return true;
            }
            if (paletteTools != null)
            {
                for (int i = 0; i < paletteTools.Length; i++)
                {
                    if (Utilities.IsValid(paletteTools[i]) && paletteTools[i].IsPanelOpen) return true;
                }
            }
            return false;
        }

#if !COMPILER_UDONSHARP && UNITY_EDITOR
        public void EditorSetReferences(
            QppPaletteTool[] tools,
            QppPenBinding[] penBindings,
            QppPaletteUI paletteUi,
            QppFavorites favs,
            Transform bubble,
            Renderer bgRenderer,
            Renderer iconRenderer,
            TextMeshPro label)
        {
            paletteTools = tools;
            bindings = penBindings;
            ui = paletteUi;
            favorites = favs;
            bubbleRoot = bubble;
            bubbleBackgroundRenderer = bgRenderer;
            bubbleIconRenderer = iconRenderer;
            bubbleText = label;
        }

        public void EditorSetBackgroundColor(Color color)
        {
            backgroundColor = color;
        }

        public void EditorSetAppearance(
            float durationSeconds,
            Vector3 desktopOffset,
            float vrDistance,
            float vrHeightOffset,
            float desktopScale,
            float vrScale)
        {
            displayDurationSeconds = durationSeconds;
            desktopViewOffsetV3 = desktopOffset;
            vrFrontDistance = vrDistance;
            vrVerticalOffset = vrHeightOffset;
            desktopBubbleScale = desktopScale;
            vrBubbleScale = vrScale;
        }
#endif
    }
}
