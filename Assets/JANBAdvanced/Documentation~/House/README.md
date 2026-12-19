# Walnut Gallery 雙層住宅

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
