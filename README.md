# Just a Normal Baby! ｜ 星光冒險・進階版

在 Unity Hub 用 **Unity 6000.6.2f1** 開啟含有 Assets、Packages、ProjectSettings 的專案資料夾。等資產匯入後，選 **Tools → Starlight → Open Main Menu**，按 **Play**。也可以直接雙擊 [JANB_MainMenu.unity](Assets/JANBAdvanced/Scenes/JANB_MainMenu.unity)。

要在 Scene 視窗編輯住宅，請開啟 [JANB_Adv_Level1.unity](Assets/JANBAdvanced/Scenes/JANB_Adv_Level1.unity)。選取 Hierarchy 的 Environment 後按 F 可看全景。室內關卡可以暫時用 Hierarchy 的眼睛圖示隱藏 Ceiling。四關都能直接 Play，完整進度請從主選單開始。

> 原型 JANB_Level1 至 JANB_Level4 保留在 JANBComplete。舊的 Create ALL 4 Scenes 選單只適用原型，會重建原型場景。

![依場景座標繪製的四關配置與機關](Docs/Map.svg)

## 新地圖

[四關位置清單](Docs/Placements.csv) 記錄各模型底部中心、朝向、目標外框和碰撞設定。平面圖中的半透明圖形表示新增的實體障礙物。每關選取 Environment → Districts，可依房間展開物件。

| 場景 | 地圖範圍 | 新增實例 | 主要配置 |
|---|---|---:|---|
| JANB_Adv_Level1 | 40 × 40 | 57 | 上下舖、窗框、爐具、衛浴與玩具室 |
| JANB_Adv_Level2 | 50 × 45 | 96 | 訓練機台、發光燈條、分區門框與考核室 |
| JANB_Adv_Level3 | 60 × 60 | 139 | 雙向運貨線、機械手臂、倉庫、能源室和控制台 |
| JANB_Adv_Level4 | 80 × 80 | 217 | 城牆、旗幟、方塔與六角塔、樹木、皇家長廊 |

移動佈景請選模型位置的父層，保留底下的 Model pivot。物件尺寸以公尺為單位。Play 時會從匯入的網格外框校正軸心和縮放。若要把校正結果套到編輯中的進階場景，可執行 Tools → Starlight → Align District Models，支援 Undo。此功能不會重建場景。

## 更換整張地圖外觀

1. 先備份進階關卡或用 Save As 存一份測試場景。將整張地圖 FBX 或 Prefab 放在 Hierarchy 最外層，與 Environment 同級，保持啟用。可用空物件包住多個模型。
2. 依原地圖比對地板高度、牆面、門洞、玩家出生點和任務位置。新根物件只放美術模型，不要附碰撞器、燈、相機或遊戲腳本。
3. 選取新根物件，執行 **Tools → Starlight → Use Selected Map Visuals**。工具會在根物件加上 Map Visual Override，隱藏原本的靜態模型，保留原有碰撞、任務、門、射擊目標、玩家及敵人。確認後儲存場景。
4. 在 Hierarchy 停用新根物件可還原原地圖。要換另一個模型，先移除舊根物件的 Map Visual Override 元件，並停用舊根物件。

這是外觀切換功能。若新房間與現有布局不同，還需重新配置 Collider、任務座標及腳本內的區域判斷，以免角色撞到隱形牆。新模型不會自動生成功能元件。

## 移動手感

選取 Adventure 的 Journey 元件，在 Movement 內設定 Walk Speed、Sprint Speed 和 Jump Height。預設走速 5、跑速 8 公尺／秒，跳高 1.15 公尺。按住左右 Shift 任一鍵並移動即可跑步。跳躍不允許空中連跳，落地前 0.1 秒的按鍵可保留到落地。

## 操作

| 功能 | 鍵盤滑鼠 | 手把 |
| --- | --- | --- |
| 選單移動、調整難度與音量 | 上下、左右或滑鼠點選 | 方向鍵 |
| 確認、略過開場、準星互動 | Enter（選單）或 E | A |
| 移動、轉向 | WASD、滑鼠 | 左、右搖桿 |
| 快跑 | 按住左或右 Shift | 按住左搖桿鍵 |
| 跳躍 | 空白鍵 | X（Xbox）／方形（PS） |
| 發射 | 滑鼠左鍵 | RT |
| 力量、專注 | 1、2 | LB、RB |
| 暫停、繼續 | Esc | Menu |
| 失敗重試 | R 或 E | Y 或 A |

操作提示出現在底部。失焦後點一下 Game 視窗可恢復游標鎖定。小地圖朝北，青色圓點顯示自己，旁邊的小點表示面向。金色點是目標，普通模式只在 24 公尺內顯示，困難模式隱藏。難度與音量可點擊循環切換。

## 流程與測試

1. **溫馨的家**　面向嬰兒房門按 E。西北方廚房先開櫃再拿奶瓶，回嬰兒床餵奶。餵奶後可直接到東南玩具室開箱。若想陪寶寶學步，先去東北浴室取尿布，回去換好，再到客廳移開積木，與愛心互動。餐廳紙條、證件和搖鈴是支線。飽足或心情歸零只會提示照顧。
2. **霓虹遊戲中心**　領彈弓，依序打完南側固定靶、西側移動靶。擊中走廊北牆的圓形開關，往東進入限時區。超時只重設該區。完成北側綜合試煉後靠近星星領證，停電轉場。走廊另有燈光秀按鈕。
3. **失控玩具工廠**　沿用彈弓，拿取至少一種補給。東北組裝室清場拿 A，南側能源室清場並擊中兩個開關拿 B，西北倉庫擊中兩個開關拿 C。順序自由。護盾機器人可繞到側面或使用力量。西南暗門由附近走廊的隱藏開關解鎖。到東南控制台安裝水晶，再使用傳送門。
4. **夢幻玩具城堡**　吊橋取回彈弓，庭院補給，兩座塔任選順序，擊中高處機關後拾取鑰匙。沿皇家長廊北上，進入王座大廳。國王剩餘生命 70% 時召喚兩隻機器人，30% 啟動護盾，擊中左右能源裝置後繼續攻擊。勝利後到王座後方啟動恢復裝置。
5. 每關有兩枚徽章。通關得一星，剩餘生命至少一半、兩枚徽章全收集各再得一星。結局顯示總星數及收藏比例。新冒險會取代本機單一存檔。繼續進度讀取最近檢查點，重試回滿生命與照顧值，Boss 戰重開，限時區重新計時。

| 難度 | HP | 固定／移動／限時／綜合 | 計時 | 工廠敵人 | 國王 HP | 增益 | 一般事件存檔間隔 |
| --- | ---: | --- | --- | ---: | ---: | ---: | ---: |
| 簡單 | 150 | 2／1／1／1 | 無 | 6 | 100 | 30 秒 | 1 |
| 普通 | 100 | 2／3／3／2 | 40 秒 | 12 | 200 | 18 秒 | 2 |
| 困難 | 75 | 3／4／4／4 | 22 秒 | 18 | 350 | 10 秒 | 3 |

## 編輯與接線

進階場景與腳本位於 `Assets/JANBAdvanced`，環境 FBX 與貼圖沿用 `Assets/EnvironmentAssets`。主選單與 HUD 在執行時繪製。場景中已放置牆、家具、角色及不同難度的全部機關，Play 時依難度和進度調整啟用狀態。

```text
Adventure                         Journey
Babysitter 或 Baby                CharacterController
  Avatar / Visual                 開場第三人稱角色
  Main Camera                     MainCamera、AudioListener
    Equipped / Visual             第二關起的手持道具
Environment
  Districts                       DistrictLayout
    房間／模型位置／Model pivot    連結原始 FBX
  區域名稱
    互動根物件                    Landmark、BoxCollider
      Visual
        模型 Prefab
```

- 換模型時保留功能根物件，只替換 Visual 內的模型，調整 Visual 的本地位置、旋轉、比例，校對根物件 Collider。自行匯入的角色可保留自己的 Animator。若要全場共用，在 Prefabs 編輯對應 Prefab。模型材質採用 URP。進階場景仍共用原型的輸入工具、封面、粒子模型及動畫控制器。
- **Journey.cs** 負責切換、任務與存檔。每場限一個 Adventure，Level 依序 0 至 5，Projectile 指向 Comet.prefab，Star Material、Heart Material 指向進階材質。**Trials.cs、Guide.cs、StoryUI.cs** 是同一個 Journey 的部分類別，不需分別掛載。
- **DifficultyConfig.cs** 的 Resources/Mode0 至 Mode2 可調整難度。Target Counts 的 XYZW 為四區靶數，上限 3、4、4、4，請使用正整數。Robots 使用不超過 18 的正偶數。Checkpoint Stride 至少 1。區域完成、水晶、鑰匙等重要事件另行存檔。
- **Landmark.cs** 的 Key 是同場唯一 ID。保留已有 ID 和 Kind，Requires 對應任務旗標，Zone、Slot 從 0 起算，Travel 控制左右移動幅度。**Comet.cs** 掛在彈丸 Prefab，需 Rigidbody 與 SphereCollider。
- 字型 AdventureTC.ttf 由 Noto Sans CJK TC Bold 轉換並取子集。授權見 [Story-OFL.txt](Tools/Story-OFL.txt)。加入新文字時需補齊字形。

## 驗收與打包

1. 原型仍可從 JANBComplete/Scenes 直接檢查第二、四關的彈弓領取和物理碰撞。原型檔案與 Git 版本 ba1e66b 一致。
2. 用 **Tools → Starlight → Validate Adventure** 檢查六個場景、腳本、模型、設定及彈丸引用。若報錯，先在 Console 查看第一個例外。缺材質請確認 URP 與 Models 的 .meta 齊全。若無法切關，確認 Build Profiles 使用專案場景清單。
3. 依上方流程檢查三個難度。另試只拿一把鑰匙、限時超時、死亡、暫停、關閉重開、通關後繼續。每關檢查一次搖桿和鍵盤。記錄實際時間與效能。
4. Unity Hub 安裝 Windows Build Support，選 **Tools → Starlight → Build Windows x64**，指定空資料夾。此工具先驗收，再只建置六個進階場景。執行後須保留 exe 同層資料夾與 DLL。錄影可依序示範選難度、開櫃、移動靶、插入水晶、破盾和結局。
5. 獨立靜態檢查可在專案根目錄執行 `python Tools/CheckAdventure.py`，需要 PyYAML、fontTools。它核對檔案引用、字形、難度、牆壁與門鎖的平面通路，不取代 Unity 的物理、Play Mode 或 Windows 測試。

## 素材盤點與戰鬥驗收

[素材表](Docs/AssetAudit.csv) 以 372de94 的素材和本次整合為基準，列出 3,249 個檔案，包含同一模型的不同格式。關卡欄沿場景 GUID 遞迴追蹤，包含間接依賴，不含程式動態載入。尺寸以 Blender 4.3 讀取來源包圍盒，Z 軸向上，實際大小仍受 Unity 匯入設定和場景縮放影響。Shader 欄限獨立材質。詳見 [授權狀態](ASSET_LICENSES.md) 及 [測試紀錄](CHANGELOG.md)。

1. 用 Unity 6000.6.2f1 開啟 Final，執行 Tools → Starlight → Validate Adventure。Console 應出現六個場景的檢查結果及 scene validation passed。
2. 從主選單依序選擇三種難度，確認初始 HP 為 150、100、75。第二關拿到彈弓後，左鍵對準靜止與移動標靶射擊，每靶只計一次，總數應為 5、10、15。
3. 第三關觀察輪式機器人是否隔牆停火。正常命中扣 8 HP，奶嘴啟用時扣 4 HP。重型機器人正面擋普通彈，側面四發或奶瓶強化兩發可擊倒。
4. 第四關把國王 HP 降到 70% 和 30%，確認三發星彈分開飛行，地面預警圈出現時在 1.65 秒內離開，左右機關仍可解除護盾，勝利後可進入結局。切換場景留意 Console 的 Assertion 與 Missing Script。
