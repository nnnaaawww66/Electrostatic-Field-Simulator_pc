## 🏗️ **从零搭建教程**

### **阶段1：环境准备**
```bash
# 安装 Visual Studio 2019+ (包含 .NET Framework 4.8)
# 创建 Windows Forms 项目
# 项目名称：grbloxy
```

### **阶段2：项目结构**
```
grbloxy/
├── Program.cs          # 应用入口
├── MainForm.cs         # 主界面
├── SerialPortService.cs # 串口服务
├── DataProcessor.cs    # 数据处理
├── GrblService.cs      # GRBL 控制
└── Models/             # 数据模型
```

### **阶段3：核心代码**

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
            // 串口列表
            cmbComPort.Items.AddRange(SerialPort.GetPortNames());
            // 波特率
            cmbBaudRate.Items.AddRange(new object[] {9600,19200,38400,57600,115200});
            // 编码格式
            cmbEncoding.Items.AddRange(new object[] {"ASCII","UTF-8","GB2312","GBK"});
            // 显示模式
            cmbDisplayMode.Items.AddRange(new object[] {"文本","十六进制","二进制"});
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
                btnConnect.Text = "断开";
            } catch (Exception ex) {
                MessageBox.Show($"连接失败：{ex.Message}");
            }
        }
        
        private void CloseSerialPort() {
            _serialPort?.Close();
            btnConnect.Text = "连接";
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
                "十六进制" => BitConverter.ToString(buffer).Replace("-", " "),
                "二进制" => string.Join(" ", buffer.Select(b => Convert.ToString(b, 2).PadLeft(8, '0'))),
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
            ErrorOccurred?.Invoke(this, new ErrorEventArgs(new Exception($"串口错误: {e.EventType}")));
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
        
        // 查询参数
        public void QueryParameters() => _serial.Send("$$");
        
        // 设置参数
        public void SetParameter(int param, double value) => _serial.Send($"${param}={value}");
        
        // 查询位置
        public void QueryPosition() => _serial.Send("?");
        
        // 发送 G-code
        public void SendGCode(string gcode) => _serial.Send(gcode);
        
        // 控制命令
        public void FeedHold() => _serial.Send("!");      // 暂停
        public void CycleResume() => _serial.Send("~");   // 恢复
        public void SoftReset() => _serial.Send("\x18");  // 重置
    }
}
```

### **阶段4：依赖包**
```xml
<!-- packages.config -->
<packages>
  <package id="SerialPortStream" version="2.1.2" />
  <package id="ZenCNC.STEAM" version="0.1.7" />
  <package id="ZenCNC.STEAM.WinForm.Control" version="0.1.7" />
</packages>
```

### **阶段5：配置文件**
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

### **阶段6：UI 设计**
```
主窗体控件：
├── ComboBox: cmbComPort     # 串口选择
├── ComboBox: cmbBaudRate    # 波特率
├── ComboBox: cmbEncoding    # 编码格式
├── ComboBox: cmbDisplayMode # 显示模式
├── Button: btnConnect       # 连接/断开
├── RichTextBox: rtbReceiveData # 数据显示
├── TextBox: txtCommand      # 命令输入
├── Button: btnSend          # 发送按钮
└── StatusStrip              # 状态栏
```

### **阶段7：编译运行**
```bash
# 1. 还原 NuGet 包
Tools → NuGet Package Manager → Restore NuGet Packages

# 2. 编译
Build → Build Solution

# 3. 运行
F5 或 Ctrl+F5
```

### **阶段8：测试验证**
```csharp
// 连接串口后测试
// 1. 发送 "$$" 查看 GRBL 参数
// 2. 发送 "?" 查看当前位置
// 3. 发送 "G01 X10 Y10" 测试运动
// 4. 观察数据显示是否正常
```

---

## 📋 **快速参考**

| 步骤 | 做什么 | 关键文件 |
|------|--------|----------|
| 1 | 创建项目 | Program.cs, MainForm.cs |
| 2 | 串口通信 | SerialPortService.cs |
| 3 | 数据处理 | DataProcessor.cs |
| 4 | GRBL 控制 | GrblService.cs |
| 5 | UI 界面 | MainForm.Designer.cs |
| 6 | 配置 | App.config, packages.config |

---

## ⚠️ **常见问题**

| 问题 | 解决 |
|------|------|
| 串口连接失败 | 检查端口名，确认设备连接 |
| 数据乱码 | 调整编码格式 (GB2312/UTF-8) |
| UI 卡顿 | 使用 Invoke 进行线程同步 |
| GRBL 无响应 | 检查波特率 (通常 115200) |

---

## 📚 **核心知识点**

- ✅ **Windows Forms**: UI 框架，事件驱动
- ✅ **SerialPort**: 串口通信 API
- ✅ **Threading**: Invoke 跨线程更新 UI
- ✅ **Encoding**: 数据编码转换
- ✅ **GRBL**: CNC 控制协议
- ✅ **NuGet**: 包管理