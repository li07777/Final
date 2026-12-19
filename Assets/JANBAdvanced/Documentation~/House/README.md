# Walnut Gallery 雙層住宅

## 限時餵奶與角色更新

請開啟 `Assets/JANBAdvanced/Scenes/JANB_Adv_Level1_VisualEdit.unity`。在 Adventure 的 Journey 元件調整 **Challenge Seconds**，新挑戰預設 60 秒。開始教學後按 START、Enter 或 E 即可遊玩。讀取已有的奶瓶檢查點時會沿用存下的剩餘時間。按 Esc 暫停，選重新挑戰第一關會清空本關進度。時間到時也可按 R 重試或 Esc 回主選單。

| 操作教學 | 最後 15 秒 |
| --- | --- |
| ![教學](Start60.png) | ![倒數](Clock60.png) |
| 時間到 | 主選單角色 |
| ![超時](End60.png) | ![角色](Cast60.png) |

圖片由測試副本的 Unity Play Mode 相機渲染。擷取 UI 時暫時改用相機 Canvas，未包含原有的 IMGUI 介面。正式場景使用 Overlay Canvas。

第一關使用原本床上的 `Models/kotarou-gakuen-babysitters/source/kotarou4.fbx`。其餘關卡、主選單與結局共用更新過的 `Prefabs/Baby.prefab`，保留原本 GUID、第一人稱相機與武器掛點。舊造型已停用。保母仍為 girl。

[自動測試紀錄](Challenge.txt) · 測試以模擬時間差檢查倒數，以控制器移動、模擬輸入和直接觸發命中檢查關卡流程。沒有測試 Windows 執行檔或人工試聽音效。

## 住宅與互動紀錄

在 JANBAdvanced/Scenes 開啟 JANB_Adv_Level1_VisualEdit。開場保母使用 girl，嬰兒床中的寶寶使用 kotarou4。保留移動後的床位，原角色停用。girl 的手臂姿勢使用 GirlRelaxed 網格，原始 FBX 保持不變。

從一樓廚房餐桌按 E 取得奶瓶，沿樓梯上二樓，往左側粉色房間走。靠近床邊看向寶寶按 E。床欄不會阻擋餵奶，隔牆或空手時無法完成任務。

[Unity Play Mode 測試紀錄](Feeding.txt)

以下為自動測試在 Play Mode 控制相機和動作時間點的渲染截圖，不含 HUD。

| 開場 | 空手 |
| --- | --- |
| ![保母](Nanny.png) | ![空手](Empty.png) |
| 伸手拿取 | 拿著奶瓶 |
| ![拿取](Reach.png) | ![持有](Carry.png) |
| 二樓新床位 | 餵奶 |
| ![寶寶](BabyRoom.png) | ![餵奶](Feed.png) |

## 先前版本的住宅紀錄

下方圖片拍攝於移動嬰兒床與替換角色前。

[Unity Play Mode 測試紀錄](PlayMode.txt) · [場景整合說明](../../SceneIntegrationReport.md)

### 住宅正面

![正面](Front.png)

### 一樓與二樓俯視

![一樓](First.png)
![二樓](Upper.png)

### 第一人稱相機視角

Unity 場景相機渲染，未疊加 HUD。客廳前往廚房，拿起奶瓶後返回客餐廳，走上樓梯，經過臥室和嬰兒房。

![客廳](Salon.png)
![廚房](Kitchen.png)
![樓梯](Stairs.png)
![走廊](Hall.png)
![臥室](Bedroom.png)
![嬰兒房](Nursery.png)
