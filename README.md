# GetMX

GetMX 是一個使用 C# WinForms 開發的輕量級系統匣工具，用於即時顯示小型台指期(MTX)資訊。定期從網站擷取最新報價，並將價格、漲跌點數及漲跌幅直接顯示於 Windows 系統匣圖示提示文字中，方便使用者隨時查看市場動態。

## 功能特色

* 常駐於 Windows 系統匣
* 每分鐘自動更新一次資料
* 顯示：

  * 最新成交價
  * 漲跌點數
  * 漲跌百分比
* 啟動後自動隱藏主視窗

## 資料來源

資料來源：

https://histock.tw/index-tw/FIMTX

程式透過 HTTP 請求取得網頁內容後，利用 Regular Expression 解析以下欄位：

| 欄位   | HTML ID           |
| ---- | ----------------- |
| 最新價  | Price1_lbTPrice   |
| 漲跌點數 | Price1_lbTChange  |
| 漲跌幅  | Price1_lbTPercent |

## 執行方式

### 環境需求

* Windows 10 / Windows 11
* .NET Framework 4.7.2 以上（或相容版本）
* 編譯指令csc.exe /target:winexe /r:System.Net.Http.dll GetMX.cs

## 技術說明

### HTTP 抓取

使用 `HttpClient` 下載目標頁面：

```csharp
byte[] responseBytes = await httpClient.GetByteArrayAsync(Url);
string html = Encoding.UTF8.GetString(responseBytes);
```

### HTML 解析

利用 Regex 根據指定 ID 擷取內容：

```csharp
string pattern =
    "<span[^>]*id=[\"']" + id + "[\"'][^>]*>([\\s\\S]*?)<\\/span>";
```

### 系統匣顯示

顯示格式：

```text
23145 | +35 | +0.15%
```
![執行畫面](demo.png)

## License

MIT License