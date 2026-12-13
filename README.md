# Just a Normal Baby ｜ 星光冒險

![Blender 角色與場景模型合照](Assets/JANBComplete/Resources/Toybox/Storybook.png)

## 開啟專案

在 Unity Hub 使用 **6000.6.2f1** 開啟專案根目錄，等套件和資產匯入後，開啟 `Assets/JANBComplete/Scenes/JANB_Level1.unity`，按 Play。Build Settings 已將四關依序啟用。舊版 SampleScene 仍保留。

場景檔保留定位物件和碰撞體。進入 Play Mode 時，`ToyStage` 依定位物件載入 FBX 模型、配置材質和燈光，`ToyHUD` 建立繁中 Canvas。編輯模式看到的方塊是定位用的。舊版選單中的 Create ALL 會重建原始場景，遊玩不需要執行。

## 操作

| 動作 | 鍵盤與滑鼠 | 手把 |
| --- | --- | --- |
| 開始、互動 | E | A |
| 移動、轉向 | WASD、滑鼠 | 左、右搖桿 |
| 發射 | 滑鼠左鍵 | RT |
| 力量、專注 | 1、2 | LB、RB |
| 下一關 | N 或 E | Start 或 A |
| 重試 | R | Y |

Esc 解除游標鎖定，按滑鼠左鍵恢復。靠近物件，將準星對準它才會顯示互動選項。

## 四關驗收

1. 在左前方拿奶瓶，回嬰兒床餵奶。從左側拿尿布，再回嬰兒床換尿布。與粉紅愛心互動，觀看寶寶走路。
2. 拿起金色彈弓，依序命中五個不同的標靶。
3. 收集兩邊的奶瓶和奶嘴，分別啟用並擊敗三隻機器人。增益結束後可以重新使用。
4. 泰迪國王有 100 點生命。拿起彈弓後，留意光圈警告並移動躲避。勝利後可回第一關，生命歸零時按 A 或 E 重試。

## 美術與維護

- 模型、動畫控制器、字型與封面位於 `Assets/JANBComplete/Resources/Toybox`。封面用 Blender 渲染，並非 Unity 截圖。
- 在專案根目錄執行 `blender -b -t 4 -P Tools/Toybox.py` 會重新產生 21 個 FBX 並覆寫同名檔案。修改模型時保留 FaceDirection 定位點與 Toy 加六位色碼的材質名稱。
- Story.ttf 是 Noto Sans CJK TC Bold 的繁中子集。授權見 `Tools/Story-OFL.txt`。新增文字時也要確認字型有對應的字形。
