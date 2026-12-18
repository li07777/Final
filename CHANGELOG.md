# JANBAdvanced 變更紀錄

## 以 2631e05 為基準的戰鬥與素材檢查

- PC_RPAsset 作為 Graphics 預設管線，保留 PC、Mobile 各自設定。原始設定可從 2631e05 的 ProjectSettings/GraphicsSettings.asset 取回。
- 彈丸改沿準心發射。同陣營彈丸忽略彼此碰撞。工廠輪式機器人在有視線時發射星彈，重型機器人有四點生命。奶嘴保留縮小準心並新增減傷。MEGA TOY-X 第二、三階段改用不同夾角的三連彈。
- AdventureChecks 加入難度數值與彈丸物理、缺失腳本檢查。
- 獨立 Roslyn 編譯與 Tools/CheckAdventure.py 通過。雲端重啟後 Unity 回報 LICENSE_NOT_ACTIVE，這版尚未驗證 Play Mode、渲染、實際命中、平衡或 Windows 建置。
- 六套地圖素材待同步。未改場景佈局、任務流程或 Prefab，尚未完成大型地圖與完整劇情、美術、介面及 Boss 地面機關升級。
