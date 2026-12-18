# JANBAdvanced 變更紀錄

## 地圖替換與移動

- 第二、三關改用骨架模型的世界外框校正風扇和寶箱，修正放大穿牆。附[同視角比較](Docs/Verification.md#第二關破圖與移動更新)。
- 四關新增 Shift 快跑、空白鍵跳躍及對應手把控制，補齊提示字型。
- 新增 Tools → Starlight → Use Selected Map Visuals，可替換整體場景外觀並保留原本的遊戲碰撞和任務。使用方式見 README。

## 四關環境整合（以 372de94 上傳的資產為基礎）

- 四個 JANB_Adv_Level 場景直接連結 63 種 FBX，依房間整理 509 個實例。保留原場景的遊戲區域大小、任務、玩家、攝影機、UI、敵人及原型場景。沒有建立新 Prefab 或複製 FBX。
- 38 個共用 URP/Lit 材質，調整使用中的 FBX 材質對應和兩張 Kenney 色盤的取樣設定。從 Unity 實際讀取 MeshRenderer、SkinnedMeshRenderer 的外框，校正模型軸心與縮放。
- 第一關餵奶即可開啟玩具室，換尿布與學步改為支線。工廠輸送線反向運貨，第四關國王會移動，後兩階段加入預警圈與範圍傷害。
- 更新地圖、素材與配置清單、授權說明、靜態檢查及 Unity 的 Validate Adventure 和 Align District Models 工具。
- Unity 6000.6.2f1 無畫面批次驗證通過，詳見 [測試摘要](Docs/Verification.md)。仍需在目標電腦確認畫面、音效、完整通關和 Windows 建置。

## 以 2631e05 為基準的戰鬥與素材檢查

- PC_RPAsset 作為 Graphics 預設管線，保留 PC、Mobile 各自設定。原始設定可從 2631e05 的 ProjectSettings/GraphicsSettings.asset 取回。
- 彈丸改沿準心發射。同陣營彈丸忽略彼此碰撞。工廠輪式機器人在有視線時發射星彈，重型機器人有四點生命。奶嘴保留縮小準心並新增減傷。MEGA TOY-X 第二、三階段改用不同夾角的三連彈。
- AdventureChecks 加入難度數值與彈丸物理、缺失腳本檢查。
- 獨立 Roslyn 編譯與 Tools/CheckAdventure.py 通過。雲端重啟後 Unity 回報 LICENSE_NOT_ACTIVE，這版尚未驗證 Play Mode、渲染、實際命中、平衡或 Windows 建置。
- 六套地圖素材待同步。未改場景佈局、任務流程或 Prefab，尚未完成大型地圖與完整劇情、美術、介面及 Boss 地面機關升級。
