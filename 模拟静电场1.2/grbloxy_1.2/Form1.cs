using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows.Forms;



namespace grbloxy
{
    public partial class Form1 : Form
    {
        // 添加实时绘图控制变量
        private bool enableRealTimeDrawing = true; // 默认启用实时绘图
        // 添加一个事件，当新数据接收时触发
        public event EventHandler<DataReceivedEventArgs> DataReceived;

        // 自定义事件参数类
        public class DataReceivedEventArgs : EventArgs
        {
            public byte[] Data { get; set; }
            public string DisplayText { get; set; }
            public DateTime ReceiveTime { get; set; }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            groupBox9.Enabled = false;
            groupBox10.Enabled = false;
            groupBox4.Enabled = false;
            groupBox5.Enabled = false;
            groupBox6.Enabled = false;
            groupBox8.Enabled = false;
            groupBox2.Enabled = false;
            button2.Enabled = false;
            // 初始化编码下拉框选项
            comboBox4.Items.Add("ASCII");
            comboBox4.Items.Add("UTF-8");
            comboBox4.Items.Add("GB2312");
            comboBox4.Items.Add("GBK");
            comboBox4.Items.Add("Default");
            comboBox4.SelectedIndex = 0; // 设置默认选项

            // 显示模式选择（新增）
            comboBox5.Items.Add("文本显示");
            comboBox5.Items.Add("十六进制显示");
            comboBox5.Items.Add("二进制显示");
            comboBox5.SelectedIndex = 0;

            // 默认波特率：串口1（控制）115200，串口2（采集/电压）9600
            try
            {
                if (comboBox2.Items.Count > 4) comboBox2.SelectedIndex = 4; else comboBox2.Text = "115200";
                if (comboBox8.Items.Count > 0) comboBox8.SelectedIndex = 0; else comboBox8.Text = "9600";

                // 给串口控件设置相同的默认值，打开前用户仍可更改
                serialPort1.BaudRate = 115200;
                serialPort2.BaudRate = 9600;
            }
            catch { }

            comboBox4.Enabled = false;
            comboBox5.Enabled = false;
        }
        private void InitialSerialPorts(System.IO.Ports.SerialPort port1, System.IO.Ports.SerialPort port2)
        {
            // 为两个串口分别绑定不同的事件处理方法
            port1.DataReceived += Port_DataReceived;
            port2.DataReceived += Port_DataReceived;
        }

        public Control ctrl;
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            CheckForIllegalCrossThreadCalls = false;
            //串口初始化,绑定串口数据接收事件
            InitialSerialPorts(serialPort1, serialPort2);
            //串口1配置（根据你的实际串口号/波特率修改）
            ctrl = new Control(); // 或 new Control()，根据你的构造函数

            // 订阅实时绘图事件 - 按行更新：每扫完一行更新一次
            ctrl.PointScanned += (currentPoints) =>
            {
                if (!enableRealTimeDrawing) return; // 如果禁用实时绘图，直接返回

                // 计算每行有多少个点：X_points + 1
                int pointsPerRow = ctrl.GetPointsPerRow();
                if (pointsPerRow <= 0) return; // 未初始化扫描设置时不触发绘图，避免除零和索引错误

                // 每扫完一行就更新绘图（currentPoints是已扫描点数，从1开始）
                // 保持原有行为：第一排每个点都更新，其它行在整行完成时更新。
                // 修改：移除对最后一排每点更新的触发，最后一排将像中间行一样在整排完成后再更新。
                bool shouldDraw = (currentPoints % pointsPerRow == 0) ||
                                 (currentPoints <= pointsPerRow);

                if (shouldDraw)
                {
                    if (this.InvokeRequired)
                    {
                        this.Invoke(new Action(() =>
                            DrawScanData(panel1, ctrl.DataArray, currentPoints, true)));
                    }
                    else
                    {
                        DrawScanData(panel1, ctrl.DataArray, currentPoints, true);
                    }
                }
            };

            this.panel1.Resize += panel1_Resize;
        }


        //扫描串口按钮，按下进行扫描获取端口数据
        private void button1_Click(object sender, EventArgs e)
        {
            groupBox4.Enabled = true;
            groupBox5.Enabled = true;
            button2.Enabled = true;
            SearchAnAddSerialToComboBox(serialPort1, comboBox1);
            SearchAnAddSerialToComboBox(serialPort2, comboBox6);

        }

        private void SearchAnAddSerialToComboBox(SerialPort MyPort, ComboBox MyBox)
        {
            // 更快且不会阻塞UI的枚举串口方式：使用 SerialPort.GetPortNames()
            // 这个实现不会尝试打开每个端口，从而避免长时间阻塞或引发异常开销
            MyBox.Items.Clear();
            try
            {
                // 获取可用串口并按名称排序
                string[] ports = SerialPort.GetPortNames();
                Array.Sort(ports, StringComparer.OrdinalIgnoreCase);

                // 使用主线程更新UI
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() =>
                    {
                        MyBox.Items.AddRange(ports);
                        if (ports.Length > 0) MyBox.Text = ports[0];
                    }));
                }
                else
                {
                    MyBox.Items.AddRange(ports);
                    if (ports.Length > 0) MyBox.Text = ports[0];
                }
            }
            catch (Exception ex)
            {
                // 遇到异常时不抛出，记录到日志框（如果有）并提示短时失败
                System.Diagnostics.Debug.WriteLine("枚举串口失败：" + ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {
            // 打开串口逻辑
            if (button2.Text == "打开串口")
            {
                try
                {
                    // 先检查两个串口是否都处于关闭状态，避免重复打开
                    if (serialPort1.IsOpen || serialPort2.IsOpen)
                    {
                        MessageBox.Show("已有串口处于打开状态，请先关闭");
                        return;
                    }

                    // 配置并打开串口1
                    serialPort1.PortName = comboBox1.Text;
                    serialPort1.BaudRate = Convert.ToInt32(comboBox2.Text);
                    serialPort1.Open();

                    // 配置并打开串口2
                    serialPort2.PortName = comboBox6.Text;
                    serialPort2.BaudRate = Convert.ToInt32(comboBox8.Text);
                    serialPort2.Open();

                    // 修正：正确显示两个串口信息，避免覆盖
                    comboBox9.Items.Clear(); // 清空原有项，防止重复添加
                    comboBox9.Items.Add(serialPort1.PortName);
                    comboBox9.Items.Add(serialPort2.PortName);
                    comboBox9.Text = $"串口1：{serialPort1.PortName} | 串口2：{serialPort2.PortName}";

                    // 更新按钮状态和控件权限
                    button2.Text = "关闭串口";
                    comboBox1.Enabled = false;  // 打开后禁用串口配置
                    comboBox2.Enabled = false;
                    comboBox6.Enabled = false;  // 补充：串口2的配置也需要禁用
                    comboBox8.Enabled = false;
                    comboBox3.Enabled = true;
                    comboBox4.Enabled = true;
                    comboBox5.Enabled = true;
                    button4.Enabled = true;
                    button1.Enabled = false;
                    button6.Enabled = false;
                    button7.Enabled = false;
                    button8.Enabled = false;

                    groupBox2.Enabled = true;
                    groupBox6.Enabled = true;
                    groupBox8.Enabled = true;



                }
                catch (Exception ex)
                {
                    // 关键修复：如果打开失败，立即关闭已打开的串口（防止部分打开）
                    if (serialPort1.IsOpen) serialPort1.Close();
                    if (serialPort2.IsOpen) serialPort2.Close();
                    MessageBox.Show($"串口打开失败：{ex.Message}"); // 显示具体错误，便于排查
                }
            }
            // 关闭串口逻辑
            else if (button2.Text == "关闭串口")
            {
                try
                {
                    // 关键修复：同时关闭两个串口，避免serialPort2残留打开状态
                    if (serialPort1.IsOpen) serialPort1.Close();
                    if (serialPort2.IsOpen) serialPort2.Close();

                    // 更新按钮和控件状态
                    button2.Text = "打开串口";
                    comboBox1.Enabled = true;
                    comboBox2.Enabled = true;
                    comboBox6.Enabled = true;  // 补充：恢复串口2配置权限
                    comboBox8.Enabled = true;
                    comboBox3.Enabled = true;
                    comboBox4.Enabled = false;
                    comboBox5.Enabled = false;
                    button4.Enabled = false;
                    button1.Enabled = true;

                    // 清空串口显示框
                    comboBox9.Items.Clear();
                    comboBox9.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"串口关闭失败：{ex.Message}");
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox4.Text)
            {
                case "ASCII":
                    serialPort1.Encoding = Encoding.ASCII;
                    break;
                case "UTF-8":
                    serialPort1.Encoding = Encoding.UTF8;
                    break;
                case "GB2312":
                    serialPort1.Encoding = Encoding.GetEncoding("GB2312");
                    break;
                case "GBK":
                    serialPort1.Encoding = Encoding.GetEncoding("GBK");
                    break;
                case "Default":
                    serialPort1.Encoding = Encoding.Default;
                    break;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox9.Text == serialPort1.PortName)
            {
                choseTosendText(serialPort1, textBox2.Text);
            }
            else if (comboBox9.Text == serialPort2.PortName)
            {
                choseTosendText(serialPort2, textBox2.Text);
            }
            else
            {
                MessageBox.Show("请选择要发送的串口");
                return;
            }
        }
        private void choseTosendText(SerialPort resCOM, string str)
        {
            if (!resCOM.IsOpen)
            {
                MessageBox.Show("请先打开串口");
                return;
            }
            if (string.IsNullOrEmpty(str))
            {

                MessageBox.Show("发送内容不能为空");
                return;
            }
            try
            {
                byte[] data = resCOM.Encoding.GetBytes(str + "\r\n");
                resCOM.Write(data, 0, data.Length);
                textBox1.AppendText("<-" + str + "\r\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show("发送失败: " + ex.Message);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (!serialPort1.IsOpen)
            {
                MessageBox.Show("请先通过串口连接设备"); return;
            }
            else if (serialPort1.IsOpen)
            {
                // 解析文本框参数（带异常处理）
                if (!double.TryParse(textBox7.Text, out double MaxLimit_X))
                {
                    throw new FormatException("X轴最大限位输入无效，请输入数字！");
                }
                if (!double.TryParse(textBox8.Text, out double MaxLimit_Y))
                {
                    throw new FormatException("Y轴最大限位输入无效，请输入数字！");
                }
                
                int Minstep;
                if (checkBox1.Checked)
                {
                    Minstep = 1;
                }
                else
                {
                    if (!Int32.TryParse(textBox9.Text, out Minstep))
                    {
                        throw new FormatException("最小步长输入无效，请输入数字！");
                    }
                }
                
                if (!double.TryParse(textBox12.Text, out double textBoxSetSpeed))
                {
                    throw new FormatException("速度输入无效，请输入数字！");
                }
                double radius = 0;
                if (comboBox10.Text == "圆形")
                {
                    if (!double.TryParse(textBox3.Text, out radius))
                        throw new FormatException("半径输入无效，请输入数字！");
                }

                // 如果不是圆形，radius 保持为 0
                Control.ScanParameter para = new Control.ScanParameter();
                para.MaxLimitX = MaxLimit_X;
                para.MaxLimitY = MaxLimit_Y;
                para.MinStep = Minstep;
                para.Speed = textBoxSetSpeed;
                para.Shape = comboBox10.Text;
                para.Radius = radius;
                para.PrecisionMode = checkBox1.Checked;
                ctrl.GrblControl(serialPort1, serialPort2, para);

                button9.Enabled = false;
                button6.Enabled = true;
      
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox9.Enabled = false;
                textBox9.Text = "1";
            }
            else
            {
                textBox9.Enabled = true;
            }
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox13_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox12_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox10_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox11_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupBox7_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox9_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox9_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (button2.Text == "打开串口")
            {

                try
                {
                    serialPort2.PortName = comboBox1.Text;
                    serialPort2.BaudRate = Convert.ToInt32(comboBox2.Text);
                    serialPort2.Open();
                    button2.Text = "关闭串口";


                    comboBox1.Enabled = false;
                    comboBox2.Enabled = false;
                    comboBox3.Enabled = false;
                    comboBox4.Enabled = true;
                    comboBox5.Enabled = true;
                    button1.Enabled = false;
                    button4.Enabled = true;

                }
                catch
                {
                    MessageBox.Show("串口打开失败");
                }
            }
            else if (button2.Text == "关闭串口")
            {

                try
                {

                    serialPort2.Close();
                    button2.Text = "打开串口";

                    comboBox1.Enabled = true;
                    comboBox2.Enabled = true;
                    comboBox3.Enabled = true;
                    comboBox4.Enabled = false;
                    comboBox5.Enabled = false;
                    button4.Enabled = false;
                    button1.Enabled = true;
                }
                catch
                {
                    MessageBox.Show("串口无法关闭");
                }
            }
        }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void showTextInTextBox(string displayMode, TextBox mytextbox, string portname, byte[] buffer)
        {
            string content = "";
            switch (displayMode)
            {
                case "文本显示":
                    content = Encoding.ASCII.GetString(buffer); // 或用port.Encoding
                    break;
                case "十六进制显示":
                    content = BitConverter.ToString(buffer).Replace("-", " ");
                    break;
                case "二进制显示":
                    StringBuilder binaryBuilder = new StringBuilder();
                    foreach (byte b in buffer)
                        binaryBuilder.Append(Convert.ToString(b, 2).PadLeft(8, '0') + " ");
                    content = binaryBuilder.ToString().Trim();
                    break;
            }
            string displayText = $"[{portname}]: {content}";
            if (mytextbox.InvokeRequired)
            {
                mytextbox.Invoke(new Action(() => mytextbox.AppendText(displayText + "\n")));
            }
            else
            {
                mytextbox.AppendText(displayText + "\n");
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
        // 在Form1类中添加以下方法
        private void DrawScanData(Panel panel, Control.PointData[] data, int totalPoints, bool drawVoltageColor = true)
        {
            try
            {
                if (data == null || data.Length == 0 || totalPoints <= 0)
                {
                    using (Graphics g = panel.CreateGraphics())
                    {
                        g.Clear(Color.White);
                        using (Font font = new Font("Arial", 12))
                        {
                            g.DrawString("暂无扫描数据", font, Brushes.Gray,
                                panel.Width / 2 - 60, panel.Height / 2 - 10);
                        }
                    }
                    return;
                }

                // 创建Graphics对象
                using (Graphics g = panel.CreateGraphics())
                {
                    g.Clear(Color.White); // 清空panel背景为白色

                    // 设置绘图质量
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                    // 获取Panel的宽度和高度
                    int panelWidth = panel.ClientSize.Width;
                    int panelHeight = panel.ClientSize.Height;

                    // 添加边距
                    int margin = 50;
                    int drawingWidth = panelWidth - 2 * margin;
                    int drawingHeight = panelHeight - 2 * margin;

                    // 限制 totalPoints 在数组范围内，避免越界
                    int useCount = Math.Max(0, Math.Min(totalPoints, data.Length));

                    // 优先使用已设置序号且有电压数据的点，避免使用未初始化的默认点导致范围为0
                    var validData = data.Take(useCount).Where(p => p.Order != -1).ToList();
                    if (validData.Count == 0)
                    {
                        // 没有已初始化的点则认为暂无数据
                        using (Graphics g2 = panel.CreateGraphics())
                        {
                            g2.Clear(Color.White);
                            using (Font font = new Font("Arial", 12))
                            {
                                g2.DrawString("暂无扫描数据", font, Brushes.Gray,
                                    panel.Width / 2 - 60, panel.Height / 2 - 10);
                            }
                        }
                        return;
                    }

                    double minX = validData.Min(p => p.X);
                    double maxX = validData.Max(p => p.X);
                    double minY = validData.Min(p => p.Y);
                    double maxY = validData.Max(p => p.Y);

                    // 防止所有点X或Y相等导致后续除以零（转换为屏幕坐标）
                    if (Math.Abs(maxX - minX) < 1e-6)
                    {
                        maxX = minX + 1.0; // 设置最小范围
                        minX = minX - 1.0;
                    }
                    if (Math.Abs(maxY - minY) < 1e-6)
                    {
                        maxY = minY + 1.0;
                        minY = minY - 1.0;
                    }

                    // 添加一点边距到数据范围
                    double xRange = maxX - minX;
                    double yRange = maxY - minY;
                    minX -= xRange * 0.02;
                    maxX += xRange * 0.02;
                    minY -= yRange * 0.02;
                    maxY += yRange * 0.02;

                    // 找出电压的最大最小值
                    double minVoltage = validData.Min(p => p.Voltage);
                    double maxVoltage = validData.Max(p => p.Voltage);

                    // 如果所有电压值相同，设置一个范围
                    if (Math.Abs(maxVoltage - minVoltage) < 0.001)
                    {
                        minVoltage = minVoltage * 0.9;
                        maxVoltage = maxVoltage * 1.1;
                    }

                    // 绘制背景网格（更密集的网格）
                    using (Pen gridPen = new Pen(Color.FromArgb(220, 220, 220), 1))
                    {
                        gridPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;

                        // 绘制X方向网格线
                        for (int i = 0; i <= 10; i++)
                        {
                            int xPos = margin + (int)(drawingWidth * i / 10.0);
                            g.DrawLine(gridPen, xPos, margin, xPos, panelHeight - margin);
                        }

                        // 绘制Y方向网格线
                        for (int i = 0; i <= 10; i++)
                        {
                            int yPos = margin + (int)(drawingHeight * i / 10.0);
                            g.DrawLine(gridPen, margin, yPos, panelWidth - margin, yPos);
                        }
                    }

                    // 绘制坐标轴（加粗）
                    using (Pen axisPen = new Pen(Color.Black, 2.5f))
                    {
                        // X轴
                        g.DrawLine(axisPen, margin, panelHeight - margin, panelWidth - margin, panelHeight - margin);
                        // Y轴
                        g.DrawLine(axisPen, margin, margin, margin, panelHeight - margin);
                    }

                    // 绘制坐标轴箭头（更大）
                    DrawArrow(g, new Point(panelWidth - margin, panelHeight - margin),
                        new Point(panelWidth - margin + 15, panelHeight - margin - 8), Color.Black, 2.5f);
                    DrawArrow(g, new Point(margin, margin),
                        new Point(margin - 15, margin + 8), Color.Black, 2.5f);

                    // 绘制刻度线和标签（使用更大的字体）
                    using (Font labelFont = new Font("Arial", 9, FontStyle.Regular))
                    using (Font valueFont = new Font("Arial", 8, FontStyle.Regular))
                    using (Brush labelBrush = new SolidBrush(Color.Black))
                    {
                        // X轴刻度
                        for (int i = 0; i <= 8; i++)
                        {
                            double xValue = minX + (maxX - minX) * i / 8;
                            int xPos = margin + (int)(drawingWidth * (xValue - minX) / (maxX - minX));

                            // 绘制刻度线
                            g.DrawLine(Pens.Black, xPos, panelHeight - margin - 5, xPos, panelHeight - margin + 5);

                            // 绘制数值标签
                            string label = xValue.ToString("F2");
                            SizeF labelSize = g.MeasureString(label, valueFont);
                            g.DrawString(label, valueFont, labelBrush,
                                xPos - labelSize.Width / 2, panelHeight - margin + 8);
                        }

                        // Y轴刻度
                        for (int i = 0; i <= 6; i++)
                        {
                            double yValue = minY + (maxY - minY) * i / 6;
                            int yPos = panelHeight - margin - (int)(drawingHeight * (yValue - minY) / (maxY - minY));

                            // 绘制刻度线
                            g.DrawLine(Pens.Black, margin - 5, yPos, margin + 5, yPos);

                            // 绘制数值标签
                            string label = yValue.ToString("F2");
                            SizeF labelSize = g.MeasureString(label, valueFont);
                            g.DrawString(label, valueFont, labelBrush,
                                margin - labelSize.Width - 12, yPos - labelSize.Height / 2);
                        }
                    }

                    // 添加坐标轴标签（使用更大的字体）
                    using (Font axisFont = new Font("Arial", 11, FontStyle.Bold))
                    using (Brush axisBrush = new SolidBrush(Color.Black))
                    {
                        g.DrawString("X (mm)", axisFont, axisBrush, panelWidth - margin - 35, panelHeight - margin - 30);
                        g.DrawString("Y (mm)", axisFont, axisBrush, margin + 5, margin - 25);
                    }

                    // 添加标题（带背景）
                    using (Font titleFont = new Font("Arial", 14, FontStyle.Bold))
                    using (Brush titleBrush = new SolidBrush(Color.FromArgb(50, 50, 150)))
                    {
                        string title = "扫描数据可视化";
                        SizeF titleSize = g.MeasureString(title, titleFont);
                        g.DrawString(title, titleFont, titleBrush,
                            panelWidth / 2 - titleSize.Width / 2, 15);
                    }

                    // 绘制数据点（填充式，更大的点）
                    int basePointSize = 8; // 基础点大小

                    // 根据数据量调整点的大小
                    if (totalPoints > 500)
                        basePointSize = 6;
                    else if (totalPoints > 200)
                        basePointSize = 7;
                    else if (totalPoints > 100)
                        basePointSize = 8;
                    else
                        basePointSize = 10;

                    // 使用线性插值使点更加饱满
                    for (int i = 0; i < totalPoints; i++)
                    {
                        var point = data[i];

                        // 转换为屏幕坐标
                        int xPos = margin + (int)(drawingWidth * (point.X - minX) / (maxX - minX));
                        int yPos = panelHeight - margin - (int)(drawingHeight * (point.Y - minY) / (maxY - minY));

                        // 确保点在Panel范围内
                        if (xPos >= margin && xPos <= panelWidth - margin &&
                            yPos >= margin && yPos <= panelHeight - margin)
                        {
                            if (drawVoltageColor && point.Voltage > 0)
                            {
                                // 根据电压值使用不同颜色和大小
                                Color pointColor = GetVoltageColor(point.Voltage, minVoltage, maxVoltage);

                                // 电压越高点越大（突出显示）
                                int dynamicSize = basePointSize;
                                if (point.Voltage > 0)
                                {
                                    double voltageRatio = (point.Voltage - minVoltage) / (maxVoltage - minVoltage);
                                    dynamicSize = basePointSize + (int)(voltageRatio * 4);
                                }

                                using (Brush brush = new SolidBrush(pointColor))
                                {
                                    // 绘制外发光效果（更饱满）
                                    using (Brush glowBrush = new SolidBrush(Color.FromArgb(50, pointColor)))
                                    {
                                        g.FillEllipse(glowBrush,
                                            xPos - dynamicSize / 2 - 2,
                                            yPos - dynamicSize / 2 - 2,
                                            dynamicSize + 4, dynamicSize + 4);
                                    }

                                    // 绘制主点
                                    g.FillEllipse(brush,
                                        xPos - dynamicSize / 2,
                                        yPos - dynamicSize / 2,
                                        dynamicSize, dynamicSize);

                                    // 绘制高光
                                    using (Brush highlightBrush = new SolidBrush(Color.FromArgb(100, 255, 255, 255)))
                                    {
                                        g.FillEllipse(highlightBrush,
                                            xPos - dynamicSize / 4,
                                            yPos - dynamicSize / 4,
                                            dynamicSize / 4, dynamicSize / 4);
                                    }
                                }
                            }
                            else
                            {
                                // 使用默认颜色（带渐变效果）
                                using (Brush brush = new SolidBrush(Color.FromArgb(0, 120, 215))) // 更现代的颜色
                                {
                                    // 绘制外发光
                                    using (Brush glowBrush = new SolidBrush(Color.FromArgb(30, 0, 120, 215)))
                                    {
                                        g.FillEllipse(glowBrush,
                                            xPos - basePointSize / 2 - 2,
                                            yPos - basePointSize / 2 - 2,
                                            basePointSize + 4, basePointSize + 4);
                                    }

                                    // 绘制主点
                                    g.FillEllipse(brush,
                                        xPos - basePointSize / 2,
                                        yPos - basePointSize / 2,
                                        basePointSize, basePointSize);

                                    // 绘制高光
                                    using (Brush highlightBrush = new SolidBrush(Color.FromArgb(150, 255, 255, 255)))
                                    {
                                        g.FillEllipse(highlightBrush,
                                            xPos - basePointSize / 4,
                                            yPos - basePointSize / 4,
                                            basePointSize / 4, basePointSize / 4);
                                    }
                                }
                            }

                            // 当点较少时显示序号
                            if (totalPoints < 50)
                            {
                                using (Font numberFont = new Font("Arial", 8, FontStyle.Bold))
                                using (Brush numberBrush = new SolidBrush(Color.FromArgb(80, 80, 80)))
                                {
                                    string orderText = point.Order.ToString();
                                    SizeF textSize = g.MeasureString(orderText, numberFont);
                                    g.DrawString(orderText, numberFont, numberBrush,
                                        xPos + basePointSize, yPos - basePointSize - textSize.Height);
                                }
                            }
                        }
                    }

                    // 绘制颜色条（更饱满）
                    if (drawVoltageColor && minVoltage < maxVoltage)
                    {
                        DrawColorBar(g, panelWidth - margin - 30, margin + 20, 25, drawingHeight / 2,
                            minVoltage, maxVoltage);
                    }

                    // 添加统计信息
                    using (Font infoFont = new Font("Arial", 8, FontStyle.Regular))
                    using (Brush infoBrush = new SolidBrush(Color.FromArgb(100, 100, 100)))
                    {
                        string stats = $"总点数: {totalPoints} | 有效点数: {validData.Count} | " +
                                      $"电压范围: {minVoltage:F3}V - {maxVoltage:F3}V";
                        SizeF statsSize = g.MeasureString(stats, infoFont);
                        g.DrawString(stats, infoFont, infoBrush,
                            panelWidth - margin - statsSize.Width, panelHeight - 10);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"绘图错误：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 修改DrawArrow方法支持线宽
        private void DrawArrow(Graphics g, Point arrowBase, Point arrowTip, Color color, float width = 2)
        {
            using (Pen arrowPen = new Pen(color, width))
            {
                arrowPen.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;
                g.DrawLine(arrowPen, arrowBase, arrowTip);
            }
        }

        // 修改DrawColorBar方法使其更饱满
        private void DrawColorBar(Graphics g, int x, int y, int width, int height, double minValue, double maxValue)
        {
            // 绘制平滑的渐变颜色条
            for (int i = 0; i < height; i++)
            {
                double normalizedValue = 1.0 - (double)i / height;
                double value = minValue + (maxValue - minValue) * normalizedValue;
                Color color = GetVoltageColor(value, minValue, maxValue);

                using (Pen pen = new Pen(color, 1.5f))
                {
                    g.DrawLine(pen, x, y + i, x + width, y + i);
                }
            }

            // 绘制颜色条边框（加粗）
            using (Pen borderPen = new Pen(Color.Black, 2))
            {
                g.DrawRectangle(borderPen, x, y, width, height);
            }

            // 添加标签（带背景）
            using (Font labelFont = new Font("Arial", 8, FontStyle.Bold))
            using (Brush labelBrush = new SolidBrush(Color.Black))
            using (Brush bgBrush = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
            {
                // 最大值标签
                string maxLabel = maxValue.ToString("F3") + "V";
                SizeF maxSize = g.MeasureString(maxLabel, labelFont);
                g.FillRectangle(bgBrush, x + width + 3, y - 2, maxSize.Width + 4, maxSize.Height + 2);
                g.DrawString(maxLabel, labelFont, labelBrush, x + width + 5, y - 1);

                // 最小值标签
                string minLabel = minValue.ToString("F3") + "V";
                SizeF minSize = g.MeasureString(minLabel, labelFont);
                g.FillRectangle(bgBrush, x + width + 3, y + height - minSize.Height - 2,
                    minSize.Width + 4, minSize.Height + 2);
                g.DrawString(minLabel, labelFont, labelBrush, x + width + 5, y + height - minSize.Height - 1);

                // "电压"标签
                string voltageLabel = "电压";
                SizeF voltSize = g.MeasureString(voltageLabel, labelFont);
                g.FillRectangle(bgBrush, x - 5, y - 20, voltSize.Width + 6, voltSize.Height + 2);
                g.DrawString(voltageLabel, labelFont, labelBrush, x - 2, y - 18);
            }
        }

        // 辅助方法：绘制箭头
        private void DrawArrow(Graphics g, Point arrowBase, Point arrowTip, Color color)
        {
            using (Pen arrowPen = new Pen(color, 2))
            {
                arrowPen.EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor;
                g.DrawLine(arrowPen, arrowBase, arrowTip);
            }
        }

        // 辅助方法：根据电压值获取颜色
        private Color GetVoltageColor(double voltage, double minVoltage, double maxVoltage)
        {
            // 使用从蓝色（低电压）到红色（高电压）的渐变
            double normalizedVoltage = (voltage - minVoltage) / (maxVoltage - minVoltage);

            if (double.IsNaN(normalizedVoltage))
                normalizedVoltage = 0;

            normalizedVoltage = Math.Max(0, Math.Min(1, normalizedVoltage));

            // 在蓝色和红色之间插值
            int red = (int)(normalizedVoltage * 255);
            int blue = (int)((1 - normalizedVoltage) * 255);
            int green = (int)((1 - Math.Abs(normalizedVoltage - 0.5) * 2) * 200);

            return Color.FromArgb(red, green, blue);
        }

        // 切换实时绘图开关
        public void ToggleRealTimeDrawing(bool enable)
        {
            enableRealTimeDrawing = enable;
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            // 假设ctrl是你的Control类实例
            if (ctrl != null && ctrl != null)
            {
                DrawScanData(panel1, ctrl.DataArray, ctrl.TotalPoints, true);
            }
        }

        private void groupBox7_Enter_1(object sender, EventArgs e)
        {

        }
        private void button6_Click_1(object sender, EventArgs e)
        {
            if (!serialPort1.IsOpen && !serialPort2.IsOpen)
            {
                MessageBox.Show("请先通过串口连接设备"); return;
            }
            else if (serialPort1.IsOpen && serialPort2.IsOpen)
            {
                ctrl.StopScan();
                button8.Enabled = true;
                button7.Enabled = true;
                MessageBox.Show("已停止"); return;
            }
        }

        // 当panel1大小改变时重绘扫描数据
        private void panel1_Resize(object sender, EventArgs e)
        {
            try
            {
                if (ctrl != null && ctrl.DataArray != null && ctrl.TotalPoints > 0)
                {
                    DrawScanData(panel1, ctrl.DataArray, ctrl.TotalPoints, true);
                }
                else
                {
                    // 清空panel显示
                    using (Graphics g = panel1.CreateGraphics())
                    {
                        g.Clear(Color.White);
                    }
                }
            }
            catch { }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // 创建保存文件对话框实例
            using (SaveFileDialog saveFileDialog1 = new SaveFileDialog())
            {
                // 设置对话框属性
                saveFileDialog1.Filter = "CSV文件 (*.csv)|*.csv|文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*";
                saveFileDialog1.FilterIndex = 1; // 默认选中CSV格式
                saveFileDialog1.Title = "保存点位数据";
                saveFileDialog1.FileName = $"点位数据_{DateTime.Now:yyyyMMddHHmmss}"; // 默认文件名（带时间戳）
                saveFileDialog1.RestoreDirectory = true;

                // 显示对话框，判断用户是否点击"保存"
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 调用保存方法
                        SavePointDataToFile(saveFileDialog1.FileName);
                        MessageBox.Show("数据保存成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"文件保存失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"未知错误：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void SavePointDataToFile(string filePath)
        {
            Control.PointData[] _pointDataList = ctrl.DataArray;
            // 验证数据
            if (_pointDataList == null || _pointDataList.Length == 0)
            {
                throw new InvalidOperationException("没有可保存的点位数据");
            }

            // 写入文件（使用 using 确保流自动释放）
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                // 写入表头
                writer.WriteLine("序号,X坐标,Y坐标,电压值");

                // 写入数据行
                foreach (var point in _pointDataList)
                {
                    if (point.Order != -1)
                    {
                        // 格式化数据，避免小数点后位数过多
                        writer.WriteLine($"{point.Order},{point.X:F2},{point.Y:F2},{point.Voltage:F3}");
                    }
                }
            }
        }


        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void label11_Click_1(object sender, EventArgs e)
        {

        }

        private void comboBox10_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox10.Text == "矩形")
            {
                groupBox9.Enabled = true;
                groupBox10.Enabled = false;
            }
            else if (comboBox10.Text == "圆形")
            {

                groupBox9.Enabled = true;
                groupBox10.Enabled = true;
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            byte[] data = Encoding.ASCII.GetBytes("G90 X0 Y0" + "\r\n");
            serialPort1.Write(data, 0, data.Length);

            data = Encoding.ASCII.GetBytes("G91 Z4" + "\r\n");

            button9.Enabled = true;
        }

        private void label18_Click(object sender, EventArgs e)
        {

        }
    }
}
