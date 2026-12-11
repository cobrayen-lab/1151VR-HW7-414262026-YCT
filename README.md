### GitHub 連結: https://github.com/cobrayen-lab/1151VR-HW7-414262026-YCT
### YouTube 連結: https://youtu.be/aoP9hQ_K3HI
### 製作流程 :

1. **建立 3D 場景**
   - 建立 Unity 3D 專案。
   - 建立 `MiniGame` 遊戲場景。
   - 設定 Main Camera 的 Projection 為 Orthographic。
   - 將攝影機位置設定為 (0, 0, -10)，Orthographic Size 設為 5。

2. **建立 3D 角色**
   - 使用 Capsule 建立玩家角色，並命名為 `Player`。<img width="29" height="50" alt="螢幕擷取畫面 2026-12-11 170854" src="https://github.com/user-attachments/assets/0237ce5b-8c00-402a-ad70-7c2290de5a15" />

   - 將角色位置設定為 (0, -3.5, 0)。
   - 加入 Rigidbody 與 Capsule Collider。
   - 取消勾選 Use Gravity，並勾選 Is Kinematic，避免角色受到重力影響。
   - 建立 `PlayerController.cs`，控制角色左右移動。
   - 使用 `Input.GetKey()` 偵測 A、D 鍵與左右方向鍵。
   - 使用 `Mathf.Clamp()` 限制角色的移動範圍，避免角色超出遊戲畫面。
   - 將角色移動速度 Move Speed 設為 8。

3. **建立掉落物（金幣、銀幣與銅幣）**
   - 使用 Cylinder 建立硬幣模型。
   - 調整硬幣的 Rotation 與 Scale，使硬幣正面朝向攝影機。
   - 建立金色、銀色與銅色的 Material，區分三種不同價值的硬幣。
   - 建立 `Golden`、`Silver` 與 `Copper` 三種硬幣物件。<img width="74" height="41" alt="螢幕擷取畫面 2026-12-11 171049" src="https://github.com/user-attachments/assets/2c294773-1747-4c5b-afb1-9392b3069214" /><img width="74" height="44" alt="螢幕擷取畫面 2026-12-11 171101" src="https://github.com/user-attachments/assets/3e267dee-b116-49bf-af68-3824634dca4b" /><img width="68" height="43" alt="螢幕擷取畫面 2026-12-11 171110" src="https://github.com/user-attachments/assets/4b063444-4e62-4e74-99b6-8f54bd911cb1" />

   - 設定金幣價值為 1000 元、銀幣價值為 100 元、銅幣價值為 10 元。
   - 為硬幣加入 Rigidbody 與 Sphere Collider。
   - 勾選 Sphere Collider 的 Is Trigger，用來偵測角色是否接住硬幣。
   - 取消勾選 Use Gravity，並勾選 Is Kinematic，透過腳本控制硬幣掉落。

4. **編寫物品掉落腳本**
   - 建立 `Coin.cs`，負責控制硬幣的掉落與金額設定。
   - 新增 Money 與 Speed 變數，用來設定硬幣價值與掉落速度。
   - 使用 `Vector3.down` 設定硬幣的掉落方向。
   - 在 `FixedUpdate()` 中使用 `Rigidbody.MovePosition()` 控制硬幣持續往下移動。
   - 使用 `Time.fixedDeltaTime` 計算每次移動的距離。
   - 當硬幣的 Y 軸座標小於 -6 時，呼叫 `Destroy()` 自動刪除硬幣，避免場景中累積過多物件。

5. **建立硬幣 Prefab**
   - 將 `Coin.cs` 掛載至三種硬幣物件。
   - 在 Inspector 中分別設定三種硬幣的 Money 數值。
   - 將金幣、銀幣與銅幣拖曳至 Prefabs 資料夾。
   - 移除場景中原先建立的硬幣，改由 Factory 自動產生。

6. **建立物品產生器（Factory）**
   - 建立空物件 `CoinFactory`。
   - 建立 `CoinFactory.cs`，負責定時產生不同種類的硬幣。
   - 使用 `Time.deltaTime` 累計時間，當時間達到設定的 Interval 時，呼叫 `SpawnCoin()`。
   - 使用 `Random.Range()` 隨機決定硬幣的 X 軸生成位置，範圍為 -8 至 8。
   - 將硬幣的生成高度設定為 Y 軸 5.5，使硬幣從畫面上方往下掉落。
   - 使用 `Instantiate()` 生成對應的硬幣 Prefab。
   - 新增 Interval、Speed 與 Rate 參數，方便在 Inspector 中調整遊戲難度。
   - 將三種硬幣 Prefab 指定至 CoinFactory 對應的欄位。
   - 使用隨機權重決定金幣、銀幣與銅幣的生成機率。

     | **參數** | **設定值** | **功能** |
     | ------ | ------ | ------ |
     | Interval | 0.8 | 每隔 0.8 秒產生一枚硬幣 |
     | Speed | 4 | 控制硬幣掉落速度 |
     | Gold Rate | 10 | 金幣生成機率 10% |
     | Silver Rate | 30 | 銀幣生成機率 30% |
     | Copper Rate | 60 | 銅幣生成機率 60% |

7. **建立角色接取硬幣事件**
   - 在 `PlayerController.cs` 中加入 `OnTriggerEnter()`。
   - 當角色碰到硬幣時，使用 `GetComponent<Coin>()` 取得硬幣的資料。
   - 判斷碰撞物件是否具有 Coin 腳本。
   - 取得該硬幣的 Money 數值。
   - 呼叫 GameDirector 的 `AddMoney()`，通知導演增加對應的金額。
   - 接住硬幣後使用 `Destroy()` 刪除該硬幣。

     | **硬幣種類** | **物件名稱** | **獲得金額** |
     | -------- | -------- | -------- |
     | 金幣 | Golden | 1000 元 |
     | 銀幣 | Silver | 100 元 |
     | 銅幣 | Copper | 10 元 |

8. **建立遊戲 UI**
   - 建立 Canvas 作為遊戲介面。
   - 使用 TextMeshPro 建立文字物件。
   - 建立 `MoneyText`，顯示玩家目前累積的金錢。
   - 建立 `TimerText`，顯示遊戲剩餘時間。
   - 建立 `GameOverText`，顯示遊戲結束訊息與最終金額。
   - 調整文字的位置、大小與排列方式。
   - 遊戲開始時隱藏 GameOverText，時間結束後再顯示。

9. **建立遊戲導演（Director）**
   - 建立空物件 `GameDirector`。
   - 建立 `GameDirector.cs`，負責管理遊戲時間、金錢與 UI 更新。
   - 設定初始金錢為 0 元，倒數時間為 60 秒。
   - 使用 `Time.deltaTime` 實作倒數計時功能。
   - 使用 `Mathf.CeilToInt()` 將剩餘時間轉換為整數顯示。
   - 建立 `AddMoney()`，接收角色接住硬幣後傳送的金額。
   - 建立 `UpdateUI()`，即時更新 MoneyText 與 TimerText。
   - 在 Inspector 中將三個 UI 文字物件指定至對應欄位。
   - 將 GameDirector 指定至 PlayerController 與 CoinFactory 的 Director 欄位，讓各腳本能夠互相傳遞資訊。

10. **設定遊戲結束機制**
    - 當倒數時間小於或等於 0 秒時，呼叫 `GameOver()`。
    - 將 `isGameOver` 設為 true，停止角色移動、硬幣生成與金錢累加。
    - 顯示 GameOverText，呈現 GAME OVER 與玩家最終獲得的金額。
    - 使用 `Time.timeScale = 0f` 暫停遊戲，停止硬幣掉落。
    - 在遊戲開始時將 `Time.timeScale` 恢復為 1，讓遊戲正常執行。

### 相關操作 :

| **按鍵** | **功能** |
| ------ | ------ |
| A | 控制角色向左移動 |
| D | 控制角色向右移動 |
| ← | 控制角色向左移動 |
| → | 控制角色向右移動 |

##### 遊戲操作流程：

1. 開啟 `MiniGame` 場景並執行 Unity 遊戲。
2. 遊戲開始時，玩家持有金錢為 0 元，並開始倒數 60 秒。
3. CoinFactory 每隔 0.8 秒從畫面上方的隨機位置產生硬幣。
4. 玩家使用 `A`、`D` 或左右方向鍵控制角色移動。
5. 控制角色接住從上方掉落的金幣、銀幣與銅幣。
6. 接住金幣增加 1000 元、銀幣增加 100 元、銅幣增加 10 元。
7. 成功接住硬幣後，硬幣消失並即時更新 Money UI。
8. 未接住的硬幣掉出畫面後會自動刪除。
9. 玩家需在限定時間內盡可能收集更多金錢。
10. 當倒數時間歸零時，遊戲停止並顯示 GAME OVER 與最終金額。
