> 最新四關教學、操作對照、測試限制及第三關新路線請見 [FieldGuide](Documentation~/FieldGuide/README.md)。下方保留先前版本的整合紀錄。

# Walnut Gallery 雙層住宅

第一關使用 `Assets/JANBAdvanced/Scenes/JANB_Adv_Level1_VisualEdit.unity`。Assets 根目錄的同名副本同步，Build 只載入前者。上一版可從 Git 提交 `2fc8e73` 取回。以下舊紀錄的住宅位置與路線已更新。

- [一樓剖視](Documentation~/House/First.png) · [二樓剖視](Documentation~/House/Upper.png) · [正面](Documentation~/House/Front.png)
- [客廳](Documentation~/House/Salon.png) · [廚房](Documentation~/House/Kitchen.png) · [樓梯](Documentation~/House/Stairs.png) · [二樓走廊](Documentation~/House/Hall.png) · [臥室](Documentation~/House/Bedroom.png) · [嬰兒房](Documentation~/House/Nursery.png)
- [Play Mode 測試紀錄](Documentation~/House/PlayMode.txt)

房間使用 HOUSE 下三個 GLB 和一個 FBX。門洞裁切、座標及材質整理後的靜態網格位於 Walnut，依房間和材質分組，並非每件裝飾都可獨立拖動。原始模型與 Prefab 保留。原始檔案更新不會自動重做裁切。樓梯沿用 Walnut 原模型並配有連續斜面碰撞。廚房餐桌上可按 E 取得奶瓶，沿原路返回客餐廳，走樓梯上樓，進入 Crimson Studio 後對準寶寶按 E。首次載入舊版第一關存檔會保留任務旗標並重設位置。

圖片為 Unity 相機在場景內渲染的靜態畫面。俯視利用相機近裁切面剖開屋頂。移動測試使用 CharacterController.Move 連續走訪各點，程式控制視角瞄準，透過正式 Interact 方法確認射線命中、任務與換關。其餘關卡使用下述自動化抽測，未進行獨立 Build 或完整人工遊玩。

# 第一關連通住宅

主選單與 Build Settings 第一關使用 `Assets/JANBAdvanced/Scenes/JANB_Adv_Level1_VisualEdit.unity`。Assets 根目錄原有的同名副本也同步，但不加入 Build。舊 JANB_Adv_Level1.unity 保留。以下舊版本紀錄中涉及第一關傳送的說明已不適用。

住宅使用現有 LowPolyHouseInterior。停用 Warm Home 的房間組、舊地基及房間傳送點，保留素材與引用。客廳向內走，經轉角樓梯旁的門到廚房流理台取奶瓶。從原門轉回樓梯，經平台上樓，進臥室找寶寶。只需對奶瓶和寶寶按 E。舊版第一關存檔首次載入時回到客廳，保留任務旗標。

[Unity Play Mode 紀錄](Documentation~/HouseWalk.txt)

第一關測試由出生點連續呼叫 CharacterController.Move，經廚房、轉角平台、二樓、下樓、再次上樓及嬰兒房。測試自動轉動相機瞄準兩個物件，呼叫正式互動方法，確認餵奶及切換第二關。其餘關卡以自動化流程抽測，含定位及直接觸發命中。未人工逐角落遊玩或製作獨立執行檔。

# 工廠街道及城堡防墜更新

第三關新開局由工業街北端向南，沿黃色箭頭走到路口，再沿斑馬線進入工廠。原有存檔保留位置。街市遮棚改成薄荷綠，貨梯旁踏階改為深灰。

第四關外庭、密室新增連續基座，外圍、塔樓及高架平台增加護欄。右側傳送門移到走道旁。空橋兩側平台延長並移除橋面銜接處的凸條。若跌至分區基準面以下 0.75 公尺，角色回到該區安全點。從樓梯或高台落到有地板的下層仍可正常行走。

[Unity 批次測試摘要](Documentation~/CastleWalk.txt)

- 第三關分段使用 CharacterController.Move 測試街道 26 公尺、走廊 55 公尺和貨運樓梯。第四關測試空橋左右平台間 16 公尺。
- 地面以 1 公尺間距向下檢查碰撞。外庭 1599 點、地下密室 1247 點、觀景橋 217 點、主城 6241 點、空橋 45 點。初測空橋兩側各有一點缺口，已延伸平台並重測。
- 測試範圍限上述路線及取樣格點，未逐一人工檢查所有跳躍路徑、畫面或獨立 Build。任務測試沿用下述自動化方式。

# 繁中顯示及第三關動線修正

本節取代下方舊版第三關的地圖、畫面及傳送說明。舊圖留作比較。

- 第三關從工業街道沿黃色斑馬線穿過廠門，直接步行進入組裝廠。補上連續地基、入口地坪和邊界護欄。貨運樓梯轉向沿街排列，樓梯下方補碰撞，平台仍可搭乘貨梯。舊第三關街道或地底存檔重設位置，保留任務進度。
- 主選單和遊戲介面使用內建 466 個字元的繁中字圖。[字圖樣本](Documentation~/GlyphProof.png) 直接以字圖輸出，未擷取遊戲視窗。新增文案後可從專案根目錄執行 `python Assets/JANBAdvanced/Documentation~/BakeGlyphs.py`，需安裝 Pillow 和 Noto Sans CJK Bold，亦可用第一個參數指定 TTC 檔案。
- [Unity 批次 Play Mode 紀錄](Documentation~/StreetPlayMode.txt)。角色走廊及樓梯測試由指定位置開始，連續呼叫 CharacterController.Move。任務測試以程式定位、觸發互動及命中，部分計時與 Boss 階段直接設定狀態。未涵蓋手動完整通關、所有角落或獨立執行檔。雲端圖形編輯器停在條款提示，仍需在本機確認實機字距、畫面及音效。

# 多樓層版驗收記錄

[十張 Unity 視角截圖](Documentation~/Verticals.jpg) · [Play Mode 測試摘要](Documentation~/VerticalPlayMode.txt) · [素材](AssetInventory.md)

JANBAdvanced 的四個原場景及 GUID 保持不變。從 Scenes/JANB_MainMenu.unity 開始新遊戲，或直接開啟任一關卡。舊版存檔保留，新版使用 Starlight.Verticals.v3，防止載入舊地圖座標。大區域的切換使用 E 互動傳送及存檔。場景內的建築、家具、平台與碰撞在編輯模式就有實體，分區沒有做無縫串流。

| Scene | 主路線與可探索區 |
| --- | --- |
| JANB_Adv_Level1 | 住宅一樓、二樓臥房奶瓶、隱藏屋頂露台、走廊與嬰兒房。只有取奶及餵奶是必要任務 |
| JANB_Adv_Level2 | 商場中庭、店面、手扶梯、移動障礙、二樓計時區。取鑰匙再搭電梯至地下遊戲區完成射擊 |
| JANB_Adv_Level3 | 工業街道、市集攤位、平台階梯、貨梯。拿取並使用兩種增益，再進工廠處理機器人、水晶及控制台 |
| JANB_Adv_Level4 | 城門觀景橋、城堡外庭、高架橋、吊橋、雙塔鑰匙。進地下密室取封印，返回長廊通往王座。保留 MEGA TOY-X 的 HP、攻擊、階段與結局 |

## 驗證

使用 Unity 6000.6.2f1 URP 隔離測試。比對最終四個場景、C#、TTF 相同。Tools/Starlight/Validate Adventure 驗證通過，四關、主選單及結局無 Missing Script，未出現編譯錯誤。場景物件 ID、Atlas 資源 GUID 和 URP 參照亦已檢查。編輯器相機渲染十個視角，未發現粉紅錯誤材質。相機檢查無 HUD 且會同時看見尚未拾取和已裝備的彈弓。

- 自動路線搜尋從各出生點沿地面採樣，含樓層高差、膠囊空間、視線及傳送落點。測試暫時移除關卡門、敵人及移動障礙，所有檢查的靜態任務點都能從可走位置觸及，落點未檢出阻塞。這項檢查未模擬鎖門順序。
- Play Mode 40 項斷言通過，程序退出碼 0。從主選單載入第一關後由遊戲自行轉場直到 JANB_Ending。測試程式有移動相機、注入互動狀態、設定計時及 Boss 階段血量。第一靶使用實體彈丸，其他戰鬥測試直接呼叫命中方法。不能據此推論所有路線均已人工通關。
- 尚未驗證所有樓梯與手扶梯實際步行、所有商店內部、各難度全程計時、完整鍵鼠或手把操作、音效、讀檔回復和目標機器 FPS。本次未做正式 Player Build。升降梯和換區門是定點轉移，手扶梯未做自動運送。部分建築為街景或遠景。
- 雲端無音訊輸出裝置，FMOD/ALSA 有警告。軟體 OpenGL 不支援部分 GPU Resident Drawer 功能。第三方資源未做全域批次轉換。完整 Shader、效能及平台相容性仍需目標硬體驗收。

## 修改範圍

修改 Scripts 下 Journey、Guide、Landmark、StoryUI、Trials，Editor/AdventureChecks 及 Resources/AdventureTC.ttf。新增 Atlas 的編輯模式模型、分區碰撞及材質。沿用 Portal、Key、Block、Crystal、Tower、Chest、Fountain、Sofa、Table、Toybox 等 Prefab，無新增或改寫 .prefab 資產。原始版本與設定保留，可從 eeaaf8d 取得修改前 JANBAdvanced。工作區另存 UnityTools/before-height-5e13d89.tar。

---

以下保留先前版本的紀錄，舊測試和建置結果僅適用於先前版本。

# Just a Normal Baby! 四關整合

以 562e86c 為基準，在獨立工作副本使用 Unity 6000.6.2f1 編輯。沿用六個 Build Settings 場景及 GUID，從 JANB_MainMenu 啟動。關卡在 Assets/JANBAdvanced/Scenes 下。原本的 JANBComplete、下載包、Prefab 資產、Graphics 與 Quality 設定均保持原狀。PC 品質與 Graphics 共用 PC_RPAsset，Mobile 保留原配置。

## 場景

- JANB_Adv_Level1 的 Warm Home 採用 Demo_FlatFamily 的 FlatFamily。從走廊前往餐桌，再到兒童房餵奶。只保留兩個啟用的互動點。補齊門檻與房間外殼碰撞，停用逐片地板碰撞及部分擋路家具。
- JANB_Adv_Level2 的 Neon Arcade 整合 Demo_Scene 的 Level_Base、Bedroom、Living_Room、Disco_Room 和 Headphone。略過角色、示範攝影機和粒子展示。補地板、模組牆及家具碰撞。四組靶依序啟用，依原難度設定合計 5、10、15 靶。第三組進東側計時區才開始。全部命中後停電。
- JANB_Adv_Level3 的 Factory production 從工業展示場景重新配置貨架、輸送帶、儲槽及高架管線。在原本工廠路網的隱藏區整合 Demo_cellcorridor。控制室需要三顆水晶及兩種增益的使用紀錄。使用 1 和 2 啟用增益，沿用檢查點。
- JANB_Adv_Level4 的 Candy court 取自 Slavica Free 2022 Version 的 Buildings 組合建築，保留原吊橋、雙塔機關與戰場。皇家通道採用 Demo_cellcorridor 和錯開的石牆。打倒 MEGA TOY-X 後接勝利轉場。
- 前兩關將舊環境停用，原有物件仍在場景。後兩關沿用原本建築骨架，工業展示列與整村地形均未直接覆蓋遊戲場景。未另建 Prefab。改用獨立的 Starlight.Demo.v2 存檔，避免從舊地圖座標讀檔。

## 材質與效能

保留 URP 材質，另在 StageArt 建立工業材質的 URP Lit 版本，沿用原貼圖。停用展示燈與相機，靜態模型設置批次與遮蔽標記，保留村莊原 LOD。未烘焙遮蔽資料，未測量 GPU 或 FPS。採單場景切換。

## 四關驗證

[四關相機畫面](Documentation~/Scenes.jpg) · [測試摘要](Documentation~/PlayMode.txt)

Unity 6000.6.2f1 Play Mode 測試從主選單載入第一關，接著由遊戲的轉場程式載入後續場景，最終到達 JANB_Ending。共 27 項自動檢查通過，程序退出碼 0。場景檔與測試副本逐一比對相同。相機截圖取自 Editor，沒有 HUD，拾取物與手持物可能同時顯示。

| 場景 | 自動檢查 | 開門後可達取樣點 |
| --- | --- | ---: |
| JANB_Adv_Level1 | 移動、快跑、起跳與落地、空中重按、奶瓶、餵奶及轉場 | 797 |
| JANB_Adv_Level2 | 取彈弓、方向、第一靶實體彈丸碰撞、避免重複計分、四區完成及轉場 | 5795 |
| JANB_Adv_Level3 | 敵人數量、重擊、兩種增益、減傷、三顆水晶、控制室、修復、傳送門 | 20446 |
| JANB_Adv_Level4 | 彈弓、雙鑰匙、皇家門、Boss 二三階段、震波、解除護盾、歸零及結局 | 20075 |

可達性測試使用 0.35 公尺網格、半徑 0.32 公尺膠囊，暫時停用門和敵人，檢查地板及從可走區域對互動點的視線。遊戲控制器半徑 0.33 公尺。自動測試定位鏡頭、傳入互動按下狀態並呼叫遊戲方法。第一靶用實體彈丸，其餘透過命中函式測試。測試曾設定計時值、戰鬥狀態與 Boss 階段血量。未手動走完所有路線，未逐一測實體鍵盤、手把、完整限時挑戰、全程實彈 Boss 戰、各難度、重新讀檔、失敗重試、音訊及 Windows Build。未量測掉幀或驗證每一個鏡頭。

## 建置與診斷

- 原設定 Linux x86_64 建置在編譯 URP Lit 期間超過 650 秒，未完成。最終版在隔離副本以每個 Shader pass 每平台最多兩個變體執行測試建置，Unity 回報 Succeeded、0 errors、3 warnings。此建置只驗證打包流程，不可作正式發行或用來判斷材質。未把變體限制、測試腳本或執行檔寫入專案。
- 建置記錄包含 Hidden/Core/DebugOccluder 與 DebugOcclusionTest 因管線標籤移除，以及無 GPU 環境不支援 Hidden/ChartRasterizerHardware。另有 OpenGL 不支援 GPUResidentDrawer、早期渲染時透明材質佇列自動重設。最後一輪 OpenGL 取樣九張，靶面朝向及天花板已確認，未看到粉紅缺材質。未能排除其餘視角仍有穿插。
- Slavic 原包的 AssetPreview、Slavica Free 2022 Version、Slavica Free 分別檢出 11、8、4 個缺失腳本。未改動來源或刪除不明元件，僅選用通過檢查的建築群。六個遊戲場景及彈丸經 AdventureChecks 檢查，未發現缺失腳本、空 Mesh 或錯誤 Shader。未重現 fidA != fidB。
- 素材包 LPI_Setup.cs 第 166、167 行出現 CS0618 過時 API。雲端另有權杖更新失敗但授權可用、ALSA／FMOD 無輸出裝置、GTK／GLib 關閉警告、SDL 結束時兩筆配置未釋放、ILPP 重複參考路徑與套件 Deprecated.cs 提示。未修改第三方套件。
- 早期測試遇到門檻斷點、徽章位置、第一靶碰撞、輸入模擬及轉場逾時。已調整地板、擺設與測試方式，以上表最後一次結果為準。首次渲染退出時收到 SIGSEGV，最終重跑正常退出。隔離建置輔助腳本初次缺少 UnityEditor.Build 命名空間，修正後測試建置完成。
