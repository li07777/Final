# 四關整合驗證

Unity 6000.6.2f1，Linux 雲端，batchmode、nographics，最終程序退出碼 0。以下節錄最終執行結果。原始紀錄含本機環境資訊，未納入版本控制。

## 測試範圍

- 編輯器開啟六個場景，檢查腳本、貼圖、模型外框、材質、三種難度、玩家、彈丸與任務物件。可用 Tools → Starlight → Validate Adventure 重跑。
- Play Mode 以測試程式直接載入各場景。第一關設定餵奶旗標檢查門鎖。第二關將鏡頭對準固定靶，呼叫遊戲射擊函式，等待實際物理碰撞，再模擬重複命中。第三關檢查敵人數量、重型機器人傷害與奶嘴減傷。第四關設定國王血量來驗證階段及地面預警圈。臨時測試腳本已移出 Assets。
- 第一次驗證遇到寶箱的骨架網格外框問題，已修正。曾看到 UnityEditor.Search.SearchDatabase 的索引例外，最終測試未重現。未見 fidA != fidB。
- 未模擬完整鍵鼠流程、全程通關或所有難度的實戰。無畫面測試無法判定視覺效果，雲端無音訊輸出裝置，未建立 Windows 執行檔。

## Unity 輸出

```text
Starlight JANB_MainMenu checked 65 transforms, 0 landmarks
Starlight JANB_Adv_Level1 checked 57 environment models
Starlight JANB_Adv_Level1 checked 796 transforms, 14 landmarks
Starlight JANB_Adv_Level2 checked 96 environment models
Starlight JANB_Adv_Level2 checked 936 transforms, 25 landmarks
Starlight JANB_Adv_Level3 checked 139 environment models
Starlight JANB_Adv_Level3 checked 1342 transforms, 35 landmarks
Starlight JANB_Adv_Level4 checked 217 environment models
Starlight JANB_Adv_Level4 checked 1336 transforms, 18 landmarks
Starlight JANB_Ending checked 65 transforms, 0 landmarks
Starlight: scene validation passed
ATLAS Scene JANB_MainMenu
ATLAS PASS live models 1 57
ATLAS PASS URP 1
ATLAS PASS box locked
ATLAS PASS feeding unlock
ATLAS Scene JANB_Adv_Level1
ATLAS PASS live models 2 96
ATLAS PASS URP 2
ATLAS PASS launch
ATLAS PASS physical collision before repeated hit
ATLAS PASS one target credit
ATLAS Scene JANB_Adv_Level2
ATLAS PASS live models 3 139
ATLAS PASS URP 3
ATLAS PASS robot count
ATLAS PASS heavy hit
ATLAS PASS pacifier
ATLAS Scene JANB_Adv_Level3
ATLAS PASS live models 4 217
ATLAS PASS URP 4
ATLAS PASS boss phase 2
ATLAS PASS boss phase 3 and ring
ATLAS Scene JANB_Adv_Level4
ATLAS Scene JANB_Ending
```

## 靜態檢查

在專案根目錄執行 `python Tools/CheckAdventure.py`。平面路徑採 0.5 公尺網格，代表靜態可接近性，不涵蓋敵人移動。

```text
Prefab instance ID expansion passed
JANB_Adv_Level1 1375 records
  57 linked environment models
  14 reachable anchors 4572 grid points
JANB_Adv_Level2 1481 records
  96 linked environment models
  25 reachable anchors 7439 grid points
JANB_Adv_Level3 2289 records
  139 linked environment models
  35 reachable anchors 11346 grid points
JANB_Adv_Level4 2545 records
  217 linked environment models
  18 reachable anchors 8223 grid points
JANB_Ending 51 records
JANB_MainMenu 51 records
PASS

```

## 第二關破圖與移動更新

Unity 6000.6.2f1 在 Linux 軟體 OpenGL 下以同一台相機渲染。圖中是編輯器視角，沒有遊戲 HUD。原先風扇的外框寬度約 252 公尺，誤把骨架空間的外框當成一般模型的局部外框。改為由世界外框反推軸心後，寬度約 2.52 公尺。第二關 8 個風扇和 4 個寶箱、第三關 3 個風扇和 2 個寶箱已更新。

| 修正前 | 修正後 |
|---|---|
| ![原本穿過走廊的風扇](ArcadeBefore.png) | ![修正後的天花板風扇](ArcadeAfter.png) |

六個場景和 22 項 Play Mode 檢查通過。新增測試呼叫控制器移動方法比較走速與跑速，測得跳躍峰值約 1.12 公尺，空中再次要求跳躍沒有二段跳，最終正常落地。測試替換元件時確認原地板隱藏、嬰兒仍可見，停用替換根物件後地板恢復。未使用實體鍵盤、完整替換用地圖或 Windows 顯示卡驗證。
