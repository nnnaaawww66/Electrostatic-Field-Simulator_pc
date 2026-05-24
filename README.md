# 妯℃嫙闈欑數鍦烘帶鍒剁郴缁?(Electrostatic Field Simulation Control System)

## 馃搵 椤圭洰姒傝堪

杩欐槸涓€涓熀浜?**C# WinForms** 寮€鍙戠殑 **GRBL 鎺у埗杞欢**锛岀敤浜庢帶鍒跺拰绠＄悊 CNC 鏈哄簥杩涜闈欑數鍦烘ā鎷熷疄楠屻€傝椤圭洰鏄湴鐞冪墿鐞嗗疄楠屽钩鍙扮殑鏍稿績杞欢缁勪欢锛岃兘澶熼€氳繃涓插彛涓?GRBL 纭欢鎺у埗鍣ㄩ€氫俊锛屽疄鐜扮簿纭殑杩愬姩鎺у埗鍜屾暟鎹噰闆嗐€?

**椤圭洰鍚嶇О**锛氬湴澶у疄楠屾ā鎷熼潤鐢靛満  
**鐗堟湰**锛?.2  
**鐩爣妗嗘灦**锛?NET Framework 4.8  
**寮€鍙戣瑷€**锛欳#

---

## 馃梻锔?鏂囦欢澶圭粨鏋勮瑙?

```
妯℃嫙闈欑數鍦?.2/
鈹溾攢鈹€ grbloxy_1.2/              # 涓婚」鐩枃浠跺す
鈹?  鈹溾攢鈹€ 婧愪唬鐮佹枃浠?
鈹?  鈹溾攢鈹€ 閰嶇疆鏂囦欢
鈹?  鈹溾攢鈹€ 缂栬瘧杈撳嚭
鈹?  鈹斺攢鈹€ 渚濊禆鍖?
```

---

## 馃搧 鏍稿績鏂囦欢璇存槑

### 馃敡 **绋嬪簭鍏ュ彛涓庝富鐣岄潰**

| 鏂囦欢 | 绫诲瀷 | 鍔熻兘鎻忚堪 |
|------|------|--------|
| **Program.cs** | C# | 搴旂敤绋嬪簭鍏ュ彛鐐广€傚垵濮嬪寲 Windows Forms 搴旂敤鍚姩 |
| **Form1.cs** | C# | 涓荤獥浣撱€傚寘鍚玌I鎺у埗銆佷簨浠跺鐞嗐€佷覆鍙ｉ€氫俊閫昏緫 |
| **Form1.Designer.cs** | C# | Windows Forms 璁捐鍣ㄧ敓鎴愭枃浠讹紝瀹氫箟UI甯冨眬鍜屾帶浠?|
| **Form1.resx** | XML | 绐椾綋璧勬簮鏂囦欢锛屽瓨鍌ㄥ浘鐗囥€佸瓧绗︿覆銆佸叾浠栬祫婧?|

### 馃攲 **涓插彛閫氫俊妯″潡**

| 鏂囦欢 | 绫诲瀷 | 鍔熻兘鎻忚堪 |
|------|------|--------|
| **Serial_Commands.cs** | C# | 涓插彛鍛戒护澶勭悊鍣ㄣ€傝礋璐ｅ彂閫佸拰鎺ユ敹涓插彛鎸囦护锛屾暟鎹紪鐮佽浆鎹?|
| **receive_controller.cs** | C# | 涓插彛鏁版嵁鎺ユ敹鎺у埗鍣ㄣ€傚鐞哷SerialDataHandler`绫伙紝瀹炵幇鏁版嵁鐩戝惉鍜岀紦鍐茬鐞?|
| **control.cs** | C# | 鎺у埗鍣ㄦ牳蹇冩ā鍧椼€傚寘鍚玚Port_DataReceived`浜嬩欢澶勭悊锛屾暟鎹В鏋愬拰澶勭悊閫昏緫 |

**鍏抽敭鍔熻兘**锛?
- 鉁?鏀寔澶氱鏁版嵁缂栫爜鏍煎紡锛圓SCII銆乁TF-8銆丟B2312銆丟BK锛?
- 鉁?鏀寔澶氱鏄剧ず妯″紡锛堟枃鏈€佸崄鍏繘鍒躲€佷簩杩涘埗锛?
- 鉁?绾跨▼瀹夊叏鐨勬暟鎹紦鍐?
- 鉁?鑷姩鏁版嵁琛屽垎鍓插拰瑙ｆ瀽

### 馃幃 **GRBL 鎺у埗妯″潡**

| 鏂囦欢 | 绫诲瀷 | 鍔熻兘鎻忚堪 |
|------|------|--------|
| **GrblCommands.cs** | C# | GRBL 鍛戒护鐢熸垚鍣ㄣ€傜洰鍓嶄负绌哄３绫伙紝棰勭敤浜庣敓鎴愬拰楠岃瘉 GRBL 鎸囦护 |
| **grbl.cs** | C# | GRBL 閫氫俊鍗忚澶勭悊銆傜洰鍓嶄负绌猴紝棰勭敤浜?GRBL 鐗瑰畾鍗忚瀹炵幇 |

### 鈿欙笍 **閰嶇疆涓庡睘鎬ф枃浠?*

| 鏂囦欢 | 绫诲瀷 | 鍔熻兘鎻忚堪 |
|------|------|--------|
| **App.config** | XML | 搴旂敤閰嶇疆鏂囦欢銆傚畾涔?.NET Framework 鐗堟湰瑕佹眰 (v4.8) |
| **packages.config** | XML | NuGet 鍖呯鐞嗛厤缃€傚垪鍑烘墍鏈夐」鐩緷璧栫殑绗笁鏂瑰簱 |
| **grbloxy.csproj** | XML | Visual Studio 椤圭洰鏂囦欢銆傚畾涔夌紪璇戦厤缃€佹枃浠跺紩鐢ㄣ€佹瀯寤洪€夐」 |
| **grbloxy.csproj.user** | XML | 鐢ㄦ埛鐩稿叧鐨勯」鐩厤缃紙鏈湴璋冭瘯璁剧疆绛夛級 |

### 馃摝 **椤圭洰鏂囦欢**

| 鏂囦欢 | 绫诲瀷 | 鍔熻兘鎻忚堪 |
|------|------|--------|
| **grbloxy.slnx** | XML | Visual Studio 杞婚噺绾цВ鍐虫柟妗堟枃浠?|
| **grbloxy_TemporaryKey.pfx** | 璇佷功 | 涓存椂鏁板瓧绛惧悕璇佷功锛堢敤浜庡簲鐢ㄩ儴缃诧級 |
| **鍦板ぇ.ico** | 鍥炬爣 | 搴旂敤绋嬪簭鍥炬爣鏂囦欢 |

### 馃帹 **UI 璧勬簮鏂囦欢**

| 鏂囦欢 | 绫诲瀷 | 鍔熻兘鎻忚堪 |
|------|------|--------|
| **control.resx** | XML | control 鎺т欢璧勬簮鏂囦欢 |
| **Form1.Designer.cs** | C# | 鑷姩鐢熸垚鐨刄I璁捐浠ｇ爜 |
| **Form1.resx** | XML | Form1绐椾綋璧勬簮 |

### 馃搨 **鍏朵粬閲嶈鏂囦欢澶?*

| 鏂囦欢澶?| 鍔熻兘鎻忚堪 |
|--------|--------|
| **bin/** | 缂栬瘧杈撳嚭鐩綍 |
| **bin/Debug/** | Debug 璋冭瘯鐗堟湰杈撳嚭 |
| **bin/Release/** | Release 鍙戣鐗堟湰杈撳嚭 |
| **bin/Debug/ScanData/** | 鎵弿鏁版嵁瀛樺偍鐩綍 |
| **obj/** | 缂栬瘧涓棿鏂囦欢鐩綍 |
| **obj/Debug/TempPE/** | 涓存椂鐢熸垚鏂囦欢 |
| **packages/** | NuGet 绗笁鏂瑰簱鐩綍 |
| **Properties/** | 椤圭洰灞炴€ф枃浠跺す |
| **.vs/** | Visual Studio 缂撳瓨鏂囦欢澶?|

### 馃摎 **椤圭洰灞炴€ф枃浠?*

| 鏂囦欢 | 鎻忚堪 |
|------|------|
| **AssemblyInfo.cs** | 绋嬪簭闆嗕俊鎭紙鐗堟湰銆佸叕鍙稿悕绛夛級 |
| **Resources.Designer.cs** | 璧勬簮璁捐鍣紙鑷姩鐢熸垚锛?|
| **Resources.resx** | 椤圭洰鍏ㄥ眬璧勬簮鏂囦欢 |
| **Settings.Designer.cs** | 搴旂敤璁剧疆璁捐鍣?|
| **Settings.settings** | 搴旂敤璁剧疆閰嶇疆 |
| **Class_Save.cs** | 鏁版嵁淇濆瓨/搴忓垪鍖栫浉鍏崇被 |

---

## 馃摝 **涓昏渚濊禆搴?* (NuGet Packages)

```
鈿?鏍稿績搴?
鈹溾攢鈹€ SerialPortStream (v2.1.2)      # 楂樻€ц兘涓插彛閫氫俊
鈹溾攢鈹€ Microsoft.Win32.Registry (v4.3.0)

馃敡 GRBL 鐩稿叧
鈹溾攢鈹€ ArduinoUploader (v3.2.0)        # Arduino 绋嬪簭涓婁紶宸ュ叿
鈹溾攢鈹€ IntelHexFormatReader (v2.2.1)   # Intel HEX 鏍煎紡璇诲彇

馃幃 UI 鎺т欢
鈹溾攢鈹€ ZenCNC.STEAM (v0.1.7)           # CNC 鍥惧舰鐣岄潰缁勪欢
鈹溾攢鈹€ ZenCNC.STEAM.WinForm.Control    # Windows Forms 鎺т欢搴?

馃洜锔?绯荤粺搴?
鈹溾攢鈹€ System.IO (v4.3.0)
鈹溾攢鈹€ System.Threading (v4.3.0)
鈹溾攢鈹€ System.Runtime (v4.3.0)
鈹斺攢鈹€ ... (鍏朵粬 System.* 搴撶敤浜庤法骞冲彴鍏煎)
```

---

## 馃彈锔?**椤圭洰鏋舵瀯**

### **鏋舵瀯璁捐**

```
鈹屸攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹?
鈹?     Windows Forms UI (Form1)            鈹?
鈹? 鈹溾攢 涓荤獥浣?                             鈹?
鈹? 鈹溾攢 缂栫爜/鏄剧ず妯″紡閫夋嫨                   鈹?
鈹? 鈹斺攢 鏁版嵁鎺ユ敹/鎺ユ敹鏄剧ず                   鈹?
鈹斺攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹?
             鈹?
鈹屸攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈻尖攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹?
鈹?   涓插彛閫氫俊灞?(Serial Port Layer)      鈹?
鈹? 鈹溾攢 Serial_Commands.cs (鍛戒护鍙戦€?     鈹?
鈹? 鈹溾攢 receive_controller.cs (鎺ユ敹鎺у埗)  鈹?
鈹? 鈹斺攢 control.cs (鏁版嵁澶勭悊)              鈹?
鈹斺攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹?
             鈹?
鈹屸攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈻尖攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹?
鈹?    GRBL 鎺у埗灞?(GRBL Control)         鈹?
鈹? 鈹溾攢 GrblCommands.cs (鍛戒护鐢熸垚)        鈹?
鈹? 鈹斺攢 grbl.cs (鍗忚澶勭悊)                鈹?
鈹斺攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹?
             鈹?
             鈻?
    鈹屸攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹?
    鈹?GRBL 纭欢鎺у埗鍣?鈹?(閫氳繃涓插彛閫氫俊)
    鈹斺攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹?
             鈹?
             鈻?
     鈹屸攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹?
     鈹?CNC 杩愬姩鎺у埗绯荤粺   鈹?
     鈹?(鐢ㄤ簬闈欑數鍦烘ā鎷?  鈹?
     鈹斺攢鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹€鈹?
```

---

## 鈿欙笍 **鏍稿績鍔熻兘妯″潡璇存槑**

### 1锔忊儯 **Form1 - 涓荤敤鎴风晫闈?*
- **涓変釜涓嬫媺妗?*锛?
  - ComboBox4锛氭暟鎹紪鐮佹牸寮忛€夋嫨锛圓SCII銆乁TF-8銆丟B2312銆丟BK锛?
  - ComboBox5锛氭暟鎹樉绀烘ā寮忥紙鏂囨湰銆佸崄鍏繘鍒躲€佷簩杩涘埗锛?
  - 宸ヤ綔妯″紡閫夋嫨绛?

### 2锔忊儯 **涓插彛鏁版嵁鎺ユ敹澶勭悊 (control.cs)**
```csharp
Port_DataReceived() 浜嬩欢澶勭悊娴佺▼锛?
1. 楠岃瘉涓插彛鐘舵€佸拰鍙鏁版嵁
2. 璇诲彇鍘熷瀛楄妭鏁版嵁
3. 鎸夐€夊畾缂栫爜鏍煎紡杞崲涓哄瓧绗︿覆
4. 灏嗘暟鎹拷鍔犲埌缂撳啿鍖?
5. 鎸?\r\n 鎴?\n 鍒嗗壊琛屾暟鎹?
6. 瑙﹀彂鏄剧ず鏇存柊
```

### 3锔忊儯 **鏁版嵁澶勭悊妯″潡 (receive_controller.cs)**
- `SerialDataHandler` 绫绘彁渚涳細
  - 鉁?鍙岀閬撴暟鎹瓨鍌紙鍘熷瀛楄妭 + 鏂囨湰锛?
  - 鉁?鏁版嵁鍖呴槦鍒楃鐞?
  - 鉁?鍙厤缃殑缂撳啿澶у皬闄愬埗
  - 鉁?浜嬩欢椹卞姩妯″瀷
  - 鉁?绾跨▼瀹夊叏鎿嶄綔

### 4锔忊儯 **GRBL 鍛戒护妯″潡锛堥鐣欐墿灞曪級**
- `GrblCommands.cs` 鍜?`grbl.cs` 鐩墠涓虹┖澹?
- **棰勬湡鍔熻兘**锛?
  - 鐢熸垚 GRBL 鏍囧噯鎸囦护锛?0 鍙傛暟鏌ヨ銆丟-code 鍙戦€佺瓑锛?
  - GRBL 鍗忚瑙ｆ瀽
  - 鍗＄洏鏁版嵁澶勭悊

---

## 馃彈锔?**浠庨浂鎼缓鏁欑▼**

### **闃舵1锛氱幆澧冨噯澶?*
```bash
# 瀹夎 Visual Studio 2019+ (鍖呭惈 .NET Framework 4.8)
# 鍒涘缓 Windows Forms 椤圭洰
# 椤圭洰鍚嶇О锛歡rbloxy
```

### **闃舵2锛氶」鐩粨鏋?*
```
grbloxy/
鈹溾攢鈹€ Program.cs          # 搴旂敤鍏ュ彛
鈹溾攢鈹€ MainForm.cs         # 涓荤晫闈?
鈹溾攢鈹€ SerialPortService.cs # 涓插彛鏈嶅姟
鈹溾攢鈹€ DataProcessor.cs    # 鏁版嵁澶勭悊
鈹溾攢鈹€ GrblService.cs      # GRBL 鎺у埗
鈹斺攢鈹€ Models/             # 鏁版嵁妯″瀷
```

### **闃舵3锛氭牳蹇冧唬鐮?*

#### **Program.cs**
```csharp
using System.Windows.Forms;
namespace grbloxy {
    static class Program {
        [STAThread]
        static void Main() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
```

#### **MainForm.cs**
```csharp
using System;
using System.IO.Ports;
using System.Windows.Forms;

namespace grbloxy {
    public partial class MainForm : Form {
        private SerialPort _serialPort;
        
        public MainForm() {
            InitializeComponent();
            InitializeUI();
        }
        
        private void InitializeUI() {
            // 涓插彛鍒楄〃
            cmbComPort.Items.AddRange(SerialPort.GetPortNames());
            // 娉㈢壒鐜?
            cmbBaudRate.Items.AddRange(new object[] {9600,19200,38400,57600,115200});
            // 缂栫爜鏍煎紡
            cmbEncoding.Items.AddRange(new object[] {"ASCII","UTF-8","GB2312","GBK"});
            // 鏄剧ず妯″紡
            cmbDisplayMode.Items.AddRange(new object[] {"鏂囨湰","鍗佸叚杩涘埗","浜岃繘鍒?});
        }
        
        private void btnConnect_Click(object sender, EventArgs e) {
            if (_serialPort?.IsOpen ?? false) {
                CloseSerialPort();
            } else {
                OpenSerialPort();
            }
        }
        
        private void OpenSerialPort() {
            try {
                _serialPort = new SerialPort {
                    PortName = cmbComPort.Text,
                    BaudRate = (int)cmbBaudRate.SelectedItem,
                    DataReceived += SerialPort_DataReceived
                };
                _serialPort.Open();
                btnConnect.Text = "鏂紑";
            } catch (Exception ex) {
                MessageBox.Show($"杩炴帴澶辫触锛歿ex.Message}");
            }
        }
        
        private void CloseSerialPort() {
            _serialPort?.Close();
            btnConnect.Text = "杩炴帴";
        }
        
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e) {
            this.Invoke(new Action(() => {
                int bytes = _serialPort.BytesToRead;
                byte[] buffer = new byte[bytes];
                _serialPort.Read(buffer, 0, bytes);
                
                string displayMode = cmbDisplayMode.Text;
                string data = FormatData(buffer, displayMode);
                rtbReceiveData.AppendText(data + Environment.NewLine);
            }));
        }
        
        private string FormatData(byte[] buffer, string mode) {
            return mode switch {
                "鍗佸叚杩涘埗" => BitConverter.ToString(buffer).Replace("-", " "),
                "浜岃繘鍒? => string.Join(" ", buffer.Select(b => Convert.ToString(b, 2).PadLeft(8, '0'))),
                _ => Encoding.GetEncoding("GB2312").GetString(buffer)
            };
        }
        
        private void btnSend_Click(object sender, EventArgs e) {
            if (_serialPort?.IsOpen ?? false) {
                _serialPort.WriteLine(txtCommand.Text);
                txtCommand.Clear();
            }
        }
    }
}
```

#### **SerialPortService.cs**
```csharp
using System;
using System.IO.Ports;

namespace grbloxy.Services {
    public class SerialPortService : IDisposable {
        private SerialPort _port;
        
        public event EventHandler<DataReceivedEventArgs> DataReceived;
        public event EventHandler<ErrorEventArgs> ErrorOccurred;
        
        public bool IsOpen => _port?.IsOpen ?? false;
        
        public bool Open(string portName, int baudRate) {
            try {
                _port = new SerialPort(portName, baudRate);
                _port.DataReceived += Port_DataReceived;
                _port.ErrorReceived += Port_ErrorReceived;
                _port.Open();
                return true;
            } catch {
                return false;
            }
        }
        
        public void Close() {
            _port?.Close();
        }
        
        public void Send(string data) {
            _port?.WriteLine(data);
        }
        
        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e) {
            try {
                int bytes = _port.BytesToRead;
                byte[] buffer = new byte[bytes];
                _port.Read(buffer, 0, bytes);
                DataReceived?.Invoke(this, new DataReceivedEventArgs { Data = buffer });
            } catch (Exception ex) {
                ErrorOccurred?.Invoke(this, new ErrorEventArgs(ex));
            }
        }
        
        private void Port_ErrorReceived(object sender, SerialErrorReceivedEventArgs e) {
            ErrorOccurred?.Invoke(this, new ErrorEventArgs(new Exception($"涓插彛閿欒: {e.EventType}")));
        }
        
        public void Dispose() {
            Close();
            _port?.Dispose();
        }
    }
    
    public class DataReceivedEventArgs : EventArgs {
        public byte[] Data { get; set; }
    }
    
    public class ErrorEventArgs : EventArgs {
        public Exception Error { get; set; }
        public ErrorEventArgs(Exception ex) => Error = ex;
    }
}
```

#### **DataProcessor.cs**
```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace grbloxy.Services {
    public class DataProcessor {
        private StringBuilder _buffer = new StringBuilder();
        public List<string> Lines { get; } = new List<string>();
        
        public void AddRawData(byte[] data) {
            string text = Encoding.GetEncoding("GB2312").GetString(data);
            _buffer.Append(text);
            
            string[] parts = _buffer.ToString().Split(new[] {"\r\n", "\n"}, StringSplitOptions.None);
            if (parts.Length > 1) {
                Lines.Clear();
                for (int i = 0; i < parts.Length - 1; i++) {
                    Lines.Add(parts[i]);
                }
                _buffer.Clear();
                _buffer.Append(parts[parts.Length - 1]);
            }
        }
        
        public void Clear() {
            _buffer.Clear();
            Lines.Clear();
        }
    }
}
```

#### **GrblService.cs**
```csharp
using System;

namespace grbloxy.Services {
    public class GrblService {
        private SerialPortService _serial;
        
        public GrblService(SerialPortService serial) {
            _serial = serial;
        }
        
        // 鏌ヨ鍙傛暟
        public void QueryParameters() => _serial.Send("$$");
        
        // 璁剧疆鍙傛暟
        public void SetParameter(int param, double value) => _serial.Send($"${param}={value}");
        
        // 鏌ヨ浣嶇疆
        public void QueryPosition() => _serial.Send("?");
        
        // 鍙戦€?G-code
        public void SendGCode(string gcode) => _serial.Send(gcode);
        
        // 鎺у埗鍛戒护
        public void FeedHold() => _serial.Send("!");      // 鏆傚仠
        public void CycleResume() => _serial.Send("~");   // 鎭㈠
        public void SoftReset() => _serial.Send("\x18");  // 閲嶇疆
    }
}
```

### **闃舵4锛氫緷璧栧寘**
```xml
<!-- packages.config -->
<packages>
  <package id="SerialPortStream" version="2.1.2" />
  <package id="ZenCNC.STEAM" version="0.1.7" />
  <package id="ZenCNC.STEAM.WinForm.Control" version="0.1.7" />
</packages>
```

### **闃舵5锛氶厤缃枃浠?*
```xml
<!-- App.config -->
<configuration>
    <startup>
        <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.8" />
    </startup>
    <appSettings>
        <add key="DefaultBaudRate" value="115200"/>
        <add key="DefaultEncoding" value="GB2312"/>
    </appSettings>
</configuration>
```

### **闃舵6锛歎I 璁捐**
```
涓荤獥浣撴帶浠讹細
鈹溾攢鈹€ ComboBox: cmbComPort     # 涓插彛閫夋嫨
鈹溾攢鈹€ ComboBox: cmbBaudRate    # 娉㈢壒鐜?
鈹溾攢鈹€ ComboBox: cmbEncoding    # 缂栫爜鏍煎紡
鈹溾攢鈹€ ComboBox: cmbDisplayMode # 鏄剧ず妯″紡
鈹溾攢鈹€ Button: btnConnect       # 杩炴帴/鏂紑
鈹溾攢鈹€ RichTextBox: rtbReceiveData # 鏁版嵁鏄剧ず
鈹溾攢鈹€ TextBox: txtCommand      # 鍛戒护杈撳叆
鈹溾攢鈹€ Button: btnSend          # 鍙戦€佹寜閽?
鈹斺攢鈹€ StatusStrip              # 鐘舵€佹爮
```

### **闃舵7锛氱紪璇戣繍琛?*
```bash
# 1. 杩樺師 NuGet 鍖?
Tools 鈫?NuGet Package Manager 鈫?Restore NuGet Packages

# 2. 缂栬瘧
Build 鈫?Build Solution

# 3. 杩愯
F5 鎴?Ctrl+F5
```

### **闃舵8锛氭祴璇曢獙璇?*
```csharp
// 杩炴帴涓插彛鍚庢祴璇?
// 1. 鍙戦€?"$$" 鏌ョ湅 GRBL 鍙傛暟
// 2. 鍙戦€?"?" 鏌ョ湅褰撳墠浣嶇疆
// 3. 鍙戦€?"G01 X10 Y10" 娴嬭瘯杩愬姩
// 4. 瑙傚療鏁版嵁鏄剧ず鏄惁姝ｅ父
```

---

## 馃搵 **蹇€熷弬鑰?*

| 姝ラ | 鍋氫粈涔?| 鍏抽敭鏂囦欢 |
|------|--------|----------|
| 1 | 鍒涘缓椤圭洰 | Program.cs, MainForm.cs |
| 2 | 涓插彛閫氫俊 | SerialPortService.cs |
| 3 | 鏁版嵁澶勭悊 | DataProcessor.cs |
| 4 | GRBL 鎺у埗 | GrblService.cs |
| 5 | UI 鐣岄潰 | MainForm.Designer.cs |
| 6 | 閰嶇疆 | App.config, packages.config |

---

## 鈿狅笍 **甯歌闂**

| 闂 | 瑙ｅ喅 |
|------|------|
| 涓插彛杩炴帴澶辫触 | 妫€鏌ョ鍙ｅ悕锛岀‘璁よ澶囪繛鎺?|
| 鏁版嵁涔辩爜 | 璋冩暣缂栫爜鏍煎紡 (GB2312/UTF-8) |
| UI 鍗￠】 | 浣跨敤 Invoke 杩涜绾跨▼鍚屾 |
| GRBL 鏃犲搷搴?| 妫€鏌ユ尝鐗圭巼 (閫氬父 115200) |

---

## 馃摎 **鏍稿績鐭ヨ瘑鐐?*

- 鉁?**Windows Forms**: UI 妗嗘灦锛屼簨浠堕┍鍔?
- 鉁?**SerialPort**: 涓插彛閫氫俊 API
- 鉁?**Threading**: Invoke 璺ㄧ嚎绋嬫洿鏂?UI
- 鉁?**Encoding**: 鏁版嵁缂栫爜杞崲
- 鉁?**GRBL**: CNC 鎺у埗鍗忚
- 鉁?**NuGet**: 鍖呯鐞
## 馃搫 **璁稿彲璇?*

[寰呯‘瀹歖

---

**鏈€鍚庢洿鏂?*锛?026骞?鏈?5鏃? 
**鏂囨。鐗堟湰**锛?.0
