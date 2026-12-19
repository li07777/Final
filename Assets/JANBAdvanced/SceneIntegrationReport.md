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
