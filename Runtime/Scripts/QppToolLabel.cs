using TMPro;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace Yakigura.QvPalette
{
    /// <summary>
    /// パレットツールの上に常時表示する名前の札（ローカル専用・非同期）。
    /// ツールを手に持っている間・パレットが開いている間や、見る人から遠い間は隠して視界と負荷を抑える。
    /// </summary>
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class QppToolLabel : UdonSharpBehaviour
    {
        [Header("References")]
        [SerializeField] private QppPaletteTool tool;
        [SerializeField] private QppPaletteUI ui;
        [SerializeField] private Transform contentRoot;
        [SerializeField] private TextMeshPro titleText;
        [SerializeField] private TextMeshPro subtitleText;

        [Header("Layout")]
        [Tooltip("ツール中心からワールド上方向へ持ち上げる高さ（メートル）。")]
        [SerializeField] private float worldHeightOffset = 0.12f;
        [Tooltip("この距離（メートル）を超えると札を隠し、向き合わせも止める。")]
        [SerializeField] private float maxVisibleDistance = 15f;
        [Tooltip("1 行目（QvPalette）のワールド上の文字の高さ（メートル）。")]
        [SerializeField] private float titleWorldHeight = 0.07f;
        [Tooltip("2 行目（説明文）のワールド上の文字の高さ（メートル）。")]
        [SerializeField] private float subtitleWorldHeight = 0.03f;

        private bool contentVisible = true;

        private void Start()
        {
            if (Utilities.IsValid(contentRoot))
            {
                contentVisible = contentRoot.gameObject.activeSelf;
            }
            int lang = Utilities.IsValid(ui) ? ui.CurrentLanguage() : QppText.Resolve(QppText.LANG_AUTO);
            _RefreshLanguage(lang);
        }

        /// <summary>1 行目は固定の "QvPalette"、2 行目を指定の言語で書き直す。</summary>
        public void _RefreshLanguage(int lang)
        {
            if (Utilities.IsValid(titleText)) titleText.text = "QvPalette";
            if (Utilities.IsValid(subtitleText)) subtitleText.text = QppText.ToolLabelSub(lang);
        }

        private void Update()
        {
            if (!Utilities.IsValid(contentRoot)) return;

            if ((Utilities.IsValid(tool) && tool.IsHeld)
                || (Utilities.IsValid(ui) && Utilities.IsValid(ui.PanelRoot) && ui.PanelRoot.gameObject.activeInHierarchy))
            {
                SetContentVisible(false);
                return;
            }

            var localPlayer = Networking.LocalPlayer;
            if (!Utilities.IsValid(localPlayer)) return;

            Vector3 anchorPos = Utilities.IsValid(tool)
                ? tool.transform.position + Vector3.up * worldHeightOffset
                : transform.position;

            Vector3 headPos = localPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head).position;
            Vector3 awayFromHead = anchorPos - headPos;
            float maxDist = maxVisibleDistance > 0f ? maxVisibleDistance : 15f;
            if (awayFromHead.sqrMagnitude > maxDist * maxDist)
            {
                SetContentVisible(false);
                return;
            }

            SetContentVisible(true);
            transform.position = anchorPos;

            if (awayFromHead.sqrMagnitude > 1e-4f)
            {
                Vector3 lookDir = awayFromHead.normalized;
                if (Mathf.Abs(Vector3.Dot(lookDir, Vector3.up)) < 0.99f)
                {
                    transform.rotation = Quaternion.LookRotation(lookDir, Vector3.up);
                }
            }
        }

        private void SetContentVisible(bool visible)
        {
            if (contentVisible == visible) return;
            contentVisible = visible;
            if (Utilities.IsValid(contentRoot))
            {
                contentRoot.gameObject.SetActive(visible);
            }
        }

#if !COMPILER_UDONSHARP && UNITY_EDITOR
        public void EditorSetReferences(
            QppPaletteTool paletteTool,
            QppPaletteUI paletteUi,
            Transform content,
            TextMeshPro title,
            TextMeshPro subtitle)
        {
            tool = paletteTool;
            ui = paletteUi;
            contentRoot = content;
            titleText = title;
            subtitleText = subtitle;
        }

        public void EditorSetLayout(float heightOffset, float maxDist, float titleHeight, float subHeight)
        {
            worldHeightOffset = heightOffset;
            maxVisibleDistance = maxDist;
            titleWorldHeight = titleHeight;
            subtitleWorldHeight = subHeight;
        }
#endif
    }
}
