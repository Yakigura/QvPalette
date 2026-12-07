using VRC.SDKBase;

namespace Yakigura.QvPalette
{
    /// <summary>
    /// ワールドの中に出る文字（日本語・英語・韓国語）。
    /// 言語は、設定が「自動」なら、見ている人の VRChat の言語に合わせる（設定で、固定もできる）。
    /// Udon では静的な配列が使えないので、文字は switch で返す。
    /// </summary>
    public static class QppText
    {
        public const int LANG_AUTO = 0;
        public const int LANG_JA = 1;
        public const int LANG_EN = 2;
        public const int LANG_KO = 3;

        /// <summary>設定（0 = 自動、1 = 日本語、2 = English、3 = 한국어）から、実際に使う言語（1〜3）を決める。</summary>
        public static int Resolve(int setting)
        {
            if (setting >= LANG_JA && setting <= LANG_KO) return setting;
            return FromCode(CurrentLanguageCode());
        }

        /// <summary>見ている人の VRChat の言語コード（ja、en、ko、zh-CN など）。取れないときは空。</summary>
        public static string CurrentLanguageCode()
        {
            // ワールドの外（エディターのテストなど）では、VRChat の言語は取れない。
            if (!Utilities.IsValid(Networking.LocalPlayer)) return "";
            string code = VRCPlayerApi.GetCurrentLanguage();
            return code == null ? "" : code;
        }

        /// <summary>言語コードから言語を決める。日本語と韓国語以外は、English。</summary>
        public static int FromCode(string code)
        {
            if (string.IsNullOrEmpty(code)) return LANG_EN;
            if (code.StartsWith("ja")) return LANG_JA;
            if (code.StartsWith("ko")) return LANG_KO;
            return LANG_EN;
        }

        public static string FavoritesTitle(int lang)
        {
            switch (lang)
            {
                case LANG_JA: return "お気に入り（長押しで登録）";
                case LANG_KO: return "즐겨찾기 (길게 눌러 저장)";
                default: return "Favorites (hold to save)";
            }
        }

        public static string TagTitle(int lang)
        {
            switch (lang)
            {
                case LANG_JA: return "タグで絞り込み";
                case LANG_KO: return "태그로 필터";
                default: return "Filter by tag";
            }
        }

        public static string TagAll(int lang)
        {
            switch (lang)
            {
                case LANG_JA: return "すべて";
                case LANG_KO: return "전체";
                default: return "All";
            }
        }

        public static string TagPage(int lang, int page, int pages)
        {
            string numbers = page + "/" + pages + " →";
            switch (lang)
            {
                case LANG_JA: return "タグ " + numbers;
                case LANG_KO: return "태그 " + numbers;
                default: return "Tags " + numbers;
            }
        }

        public static string PenLabel(int lang)
        {
            switch (lang)
            {
                case LANG_JA: return "ペン";
                case LANG_KO: return "펜";
                default: return "Pen";
            }
        }

        /// <summary>言語ボタンに出す、いまの設定の名前（0 = 自動、1 = 日本語、2 = English、3 = 한국어）。</summary>
        public static string LanguageName(int setting, int lang)
        {
            switch (setting)
            {
                case LANG_JA: return "日本語";
                case LANG_EN: return "English";
                case LANG_KO: return "한국어";
                default:
                    switch (lang)
                    {
                        case LANG_JA: return "自動";
                        case LANG_KO: return "자동";
                        default: return "Auto";
                    }
            }
        }

        /// <summary>登録されていないお気に入りの枠。</summary>
        public static string EmptySlot(int lang)
        {
            switch (lang)
            {
                case LANG_JA: return "空";
                case LANG_KO: return "빔";
                default: return "Empty";
            }
        }

        /// <summary>太さの表示の頭。</summary>
        public static string WidthLabel(int lang)
        {
            switch (lang)
            {
                case LANG_JA: return "太さ";
                case LANG_KO: return "두께";
                default: return "Width";
            }
        }

        /// <summary>同期中の表示。</summary>
        public static string Syncing(int lang)
        {
            switch (lang)
            {
                case LANG_JA: return "同期中...";
                case LANG_KO: return "동기화 중...";
                default: return "SYNC...";
            }
        }

        /// <summary>ほかの人が持っているペンの表示。</summary>
        public static string InUse(int lang)
        {
            switch (lang)
            {
                case LANG_JA: return "使用中";
                case LANG_KO: return "사용 중";
                default: return "IN USE";
            }
        }

        /// <summary>切り替えの上限の表示。</summary>
        public static string Full(int lang)
        {
            switch (lang)
            {
                case LANG_JA: return "満杯 - これ以上切り替えられません";
                case LANG_KO: return "가득 참 - 더 이상 전환할 수 없습니다";
                default: return "FULL - no more style changes";
            }
        }

        /// <summary>ツールにカーソルを合わせたときの文字。</summary>
        public static string ToolGrab(int lang, bool isVR)
        {
            switch (lang)
            {
                case LANG_JA:
                    return isVR
                        ? "QvPalette：掴んでトリガーを引くと開くよ"
                        : "QvPalette：クリックすると開くよ";
                case LANG_KO:
                    return isVR
                        ? "QvPalette: 잡고 트리거를 당기면 열려요"
                        : "QvPalette: 클릭하면 열려요";
                default:
                    return isVR
                        ? "QvPalette: Grab and pull the trigger to open"
                        : "QvPalette: Click to open";
            }
        }

        /// <summary>ツールの上に出す札の 2 行目（1 行目は固定の "QvPalette"）。</summary>
        public static string ToolLabelSub(int lang)
        {
            switch (lang)
            {
                case LANG_JA: return "ペンの色を変えられるよ";
                case LANG_KO: return "펜 색을 바꿀 수 있어요";
                default: return "Change your pen's color";
            }
        }

        /// <summary>ツールを持っているときに出る、開閉の操作の説明。</summary>
        public static string ToolToggle(int lang)
        {
            switch (lang)
            {
                case LANG_JA: return "トリガー（VR）/ P（Desktop）：開閉";
                case LANG_KO: return "트리거(VR) / P(Desktop): 열기·닫기";
                default: return "Trigger (VR) / P (Desktop): Toggle";
            }
        }

        public static string StandInteraction(int lang)
        {
            switch (lang)
            {
                case LANG_JA: return "長押しでツールを戻す";
                case LANG_KO: return "길게 눌러 도구를 되돌리기";
                default: return "Hold to return the tool";
            }
        }

        /// <summary>初めてペンを持ったときに出す、パレットの案内（3 行・各行 30 文字以内）。</summary>
        public static string HintMessage(int lang, bool isVR)
        {
            switch (lang)
            {
                case LANG_JA:
                    return isVR
                        ? "このペンは、色を変えられるよ！\nQvPalette を掴んで\nトリガーを引くと開くよ"
                        : "このペンは、色を変えられるよ！\nQvPalette を クリックすると\n開くよ";
                case LANG_KO:
                    return isVR
                        ? "이 펜은 색을 바꿀 수 있어요!\nQvPalette를 잡고\n트리거를 당기면 열려요"
                        : "이 펜은 색을 바꿀 수 있어요!\nQvPalette를 클릭하면\n열려요";
                default:
                    return isVR
                        ? "This pen can change colors!\nGrab QvPalette and\npull the trigger to open"
                        : "This pen can change colors!\nClick QvPalette\nto open it";
            }
        }

        public const int HELP_TAB_COUNT = 6;

        /// <summary>使い方カードのタブの名前（0 基本、1 色、2 太さ、3 ペンの大きさ、4 お気に入り、5 タグ）。</summary>
        public static string HelpTabLabel(int lang, int tab)
        {
            switch (lang)
            {
                case LANG_JA:
                    switch (tab)
                    {
                        case 0: return "基本";
                        case 1: return "色";
                        case 2: return "太さ";
                        case 3: return "大きさ";
                        case 4: return "お気に入り";
                        default: return "タグ";
                    }
                case LANG_KO:
                    switch (tab)
                    {
                        case 0: return "기본";
                        case 1: return "색";
                        case 2: return "굵기";
                        case 3: return "크기";
                        case 4: return "즐겨찾기";
                        default: return "태그";
                    }
                default:
                    switch (tab)
                    {
                        case 0: return "Basics";
                        case 1: return "Color";
                        case 2: return "Width";
                        case 3: return "Size";
                        case 4: return "Favorites";
                        default: return "Tags";
                    }
            }
        }

        /// <summary>使い方カードのタブごとの説明。VR とデスクトップで、操作のことばを変える。</summary>
        public static string HelpTabBody(int lang, int tab, bool isVR)
        {
            switch (lang)
            {
                case LANG_JA:
                {
                    string touch = isVR ? "触れる" : "クリックする";
                    string drag = isVR ? "つまんで" : "ドラッグして";
                    switch (tab)
                    {
                        case 0:
                            return isVR
                                ? "【基本】\nQvPalette を掴んで、トリガーを引くと、このパネルが開きます。\nペン先か指先をボタンに近づけて、少し止めると押せます。\nペンを持って、色と太さを選んでから描きます。\n右上の × で、パネルを閉じます。"
                                : "【基本】\nQvPalette をクリックすると、このパネルが開きます。\nボタンや色は、クリックして選びます。\nペンを持って、色と太さを選んでから描きます。\n右上の × で、パネルを閉じます。";
                        case 1:
                            return "【色を選ぶ】\n色の一覧から、使いたい色に" + touch + "と、持っているペンの色が変わります。\n選んだ色は、黄色い枠で囲まれます。\n◀ ▶ でページを切り替えて、ほかの色を探せます（1 ページに 16 色）。";
                        case 2:
                            return "【線の太さ】\nスライダーを" + drag + "左右に動かして、太さを決めます（今の太さは mm で出ます）。\n3 / 5 / 10 / 30 mm のボタンで、決まった太さにすぐ切り替えられます。\n「1/2」を押すと、50 / 80 / 100 / 150 mm のページに変わります。";
                        case 3:
                            return "【ペンの大きさ】\nパネルの左上の「ペンの大きさ」のスライダーで、ペン本体のモデルの大きさを、0.5 倍〜2 倍に変えられます。\nアバターの大きさに合わせたいときに使います。\n線の太さは、「太さ」のタブで変えます。";
                        case 4:
                            return isVR
                                ? "【お気に入り】\n登録：好きな色と太さを選んでから、お気に入りの空の枠に、触れ続けます（約 2 秒。枠の縁が満ちていきます）。\n呼び出し：登録した枠に、軽く触れます。色と太さが戻ります。\nお気に入りは自分だけに見えて、このワールドでだけ使えます。"
                                : "【お気に入り】\n登録：好きな色と太さを選んでから、お気に入りの空の枠を、クリックし続けます（約 2 秒。枠の縁が満ちていきます）。\n呼び出し：登録した枠を、クリックします。色と太さが戻ります。\nお気に入りは自分だけに見えて、このワールドでだけ使えます。";
                        default:
                            return "【タグ】\nタグに" + touch + "と、そのタグのインクだけが並びます。\nもう一度同じタグを押すか、「すべて」を押すと、元に戻ります。\nタグが 10 個以上あるときは、「タグ 1/3 →」を押すと、次の 9 個に切り替わります。";
                    }
                }
                case LANG_KO:
                {
                    string touch = isVR ? "터치하면" : "클릭하면";
                    string drag = isVR ? "잡고" : "드래그하여";
                    switch (tab)
                    {
                        case 0:
                            return isVR
                                ? "【기본】\nQvPalette를 잡고 트리거를 당기면 이 패널이 열려요.\n펜 끝이나 손가락을 버튼에 가까이 대고 잠깐 멈추면 눌려요.\n펜을 잡고 색과 굵기를 고른 뒤 그려요.\n오른쪽 위의 ×로 패널을 닫아요."
                                : "【기본】\nQvPalette를 클릭하면 이 패널이 열려요.\n버튼과 색은 클릭해서 골라요.\n펜을 잡고 색과 굵기를 고른 뒤 그려요.\n오른쪽 위의 ×로 패널을 닫아요.";
                        case 1:
                            return "【색 고르기】\n색 목록에서 쓰고 싶은 색을 " + touch + " 들고 있는 펜의 색이 바뀌어요.\n고른 색은 노란 테두리로 표시돼요.\n◀ ▶로 페이지를 넘겨 다른 색을 찾을 수 있어요(한 페이지에 16색).";
                        case 2:
                            return "【선 굵기】\n슬라이더를 " + drag + " 좌우로 움직여 굵기를 정해요(현재 굵기는 mm로 표시돼요).\n3 / 5 / 10 / 30 mm 버튼으로 정해진 굵기로 바로 바꿀 수 있어요.\n「1/2」를 누르면 50 / 80 / 100 / 150 mm 페이지로 바뀌어요.";
                        case 3:
                            return "【펜 크기】\n패널 왼쪽 위의 「펜 크기」 슬라이더로 펜 모델의 크기를 0.5배~2배로 바꿀 수 있어요.\n아바타 크기에 맞추고 싶을 때 써요.\n선 굵기는 「굵기」 탭에서 바꿔요.";
                        case 4:
                            return isVR
                                ? "【즐겨찾기】\n등록: 원하는 색과 굵기를 고른 뒤 빈 즐겨찾기 칸을 계속 터치해요(약 2초, 칸 테두리가 차올라요).\n불러오기: 등록한 칸을 가볍게 터치하면 색과 굵기가 돌아와요.\n즐겨찾기는 나에게만 보이고, 이 월드에서만 쓸 수 있어요."
                                : "【즐겨찾기】\n등록: 원하는 색과 굵기를 고른 뒤 빈 즐겨찾기 칸을 계속 클릭해요(약 2초, 칸 테두리가 차올라요).\n불러오기: 등록한 칸을 클릭하면 색과 굵기가 돌아와요.\n즐겨찾기는 나에게만 보이고, 이 월드에서만 쓸 수 있어요.";
                        default:
                            return "【태그】\n태그를 " + touch + " 그 태그의 잉크만 나열돼요.\n같은 태그를 다시 누르거나 「전체」를 누르면 원래대로 돌아와요.\n태그가 10개 이상이면 「태그 1/3 →」를 눌러 다음 9개로 넘겨요.";
                    }
                }
                default:
                {
                    string touch = isVR ? "touch" : "click";
                    string drag = isVR ? "Pinch and slide" : "Drag";
                    switch (tab)
                    {
                        case 0:
                            return isVR
                                ? "[Basics]\nGrab QvPalette and pull the trigger to open this panel.\nHold your pen tip or fingertip near a button for a moment to press it.\nHold a pen, pick a color and a width, then draw.\nUse the × at the top right to close the panel."
                                : "[Basics]\nClick QvPalette to open this panel.\nClick buttons and colors to choose them.\nHold a pen, pick a color and a width, then draw.\nUse the × at the top right to close the panel.";
                        case 1:
                            return "[Pick a color]\nWhen you " + touch + " a color in the list, your pen changes to that color.\nThe chosen color gets a yellow frame.\nUse ◀ ▶ to turn pages and find more colors (16 per page).";
                        case 2:
                            return "[Line width]\n" + drag + " the slider left and right to set the width (the current width is shown in mm).\nThe 3 / 5 / 10 / 30 mm buttons switch to a fixed width at once.\nPress \"1/2\" to go to the 50 / 80 / 100 / 150 mm page.";
                        case 3:
                            return "[Pen size]\nThe \"Pen size\" slider at the top left of the panel scales the pen model from 0.5x to 2x.\nUse it to match your avatar's size.\nChange the line width in the \"Width\" tab.";
                        case 4:
                            return isVR
                                ? "[Favorites]\nSave: pick a color and a width, then keep touching an empty favorite slot (about 2 seconds, the frame fills up).\nRecall: lightly touch a saved slot to bring back its color and width.\nFavorites are visible only to you and work only in this world."
                                : "[Favorites]\nSave: pick a color and a width, then keep clicking an empty favorite slot (about 2 seconds, the frame fills up).\nRecall: click a saved slot to bring back its color and width.\nFavorites are visible only to you and work only in this world.";
                        default:
                            return "[Tags]\nWhen you " + touch + " a tag, only the inks with that tag are listed.\nPress the same tag again, or \"All\", to go back.\nWith 10 or more tags, press \"Tags 1/3 >\" to switch to the next 9.";
                    }
                }
            }
        }
    }
}
