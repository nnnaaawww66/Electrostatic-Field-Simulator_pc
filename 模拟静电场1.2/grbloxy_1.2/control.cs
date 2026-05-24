using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace grbloxy
{
    public partial class Form1 : Form  // 假设你的类名是这个
    {
        // 添加这行 - 取消令牌源
        //private CancellationTokenSource _cancellationTokenSource;
        // 串口1的数据接收处理
        private StringBuilder serialBuffer = new StringBuilder();
        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            // 1. 安全转换串口对象并校验状态
            SerialPort port = sender as SerialPort;
            if (port == null || !port.IsOpen)
            {
                return; // 串口无效/已关闭，直接返回
            }

            try
            {
                // 2. 校验可读字节数，避免空读取
                int bytesToRead = port.BytesToRead;
                if (bytesToRead <= 0)
                {
                    return; // 无数据可读，直接返回
                }

                // 3. 读取串口数据（安全读取）
                byte[] buffer = new byte[bytesToRead];
                int actualReadBytes = port.Read(buffer, 0, bytesToRead);
                if (actualReadBytes <= 0)
                {
                    return; // 未读取到有效数据
                }

                // 4. 转换为字符串并追加到缓存
                string received = port.Encoding.GetString(buffer, 0, actualReadBytes); // 仅转换实际读取的字节
                serialBuffer.Append(received);

                // 5. 按换行符分割数据（保留原有分割逻辑）
                string[] lines = serialBuffer.ToString()
                    .Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

                // 6. 关键：校验lines数组有效性，避免越界
                if (lines == null || lines.Length == 0)
                {
                    serialBuffer.Clear(); // 异常情况清空缓存
                    return;
                }

                // 7. 更新LatestLines供Scan方法调用
                ctrl.LatestLines = lines;

                // 8. 遍历有效行（除最后一项）并显示（安全遍历）
                if (lines.Length > 1) // 确保有可显示的完整行
                {
                    for (int i = 0; i < lines.Length - 1; i++)
                    {
                        string line = lines[i];
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            continue; // 跳过空行，避免无效显示
                        }

                        // 拼接显示文本（保留端口号前缀）
                        string displayText = $"[{port.PortName}]: {line}";

                        // 9. 跨线程安全更新UI（增加异常捕获）
                        try
                        {
                            if (textBox1.InvokeRequired)
                            {
                                textBox1.Invoke(new Action(() =>
                                {
                                    textBox1.AppendText(displayText + "\r\n");
                                    // 可选：自动滚动到最新行
                                    textBox1.ScrollToCaret();
                                }));
                            }
                            else
                            {
                                textBox1.AppendText(displayText + "\r\n");
                                textBox1.ScrollToCaret();
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            // 窗体已关闭/控件已释放时捕获异常，不影响主线程
                        }
                    }
                }

                // 10. 安全更新缓存（保留最后一项不完整数据）
                serialBuffer.Clear();
                // 仅当最后一项非空时追加，避免缓存空字符串
                if (!string.IsNullOrWhiteSpace(lines[lines.Length - 1]))
                {
                    serialBuffer.Append(lines[lines.Length - 1]);
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                // 捕获索引越界异常，记录日志但不崩溃
                System.Diagnostics.Debug.WriteLine($"串口数据解析越界：{ex.Message}");
                serialBuffer.Clear(); // 异常时清空缓存，避免后续持续报错
            }
            catch (Exception ex)
            {
                // 捕获其他串口/IO异常
                System.Diagnostics.Debug.WriteLine($"串口接收异常：{ex.Message}");
                serialBuffer.Clear();
            }
        }


    }

    public class Control
    {
        // Cancellation token source to allow cooperative cancellation of the scan task
        private CancellationTokenSource _cts;

        // Indicates whether a scan is currently running
        public bool IsScanRunning { get; private set; }

        // Event fired when scanning stops (either normally or by cancellation)
        public event Action ScanStopped;
        // 可配置的保持命令和间隔（用于在落笔时持续施加力/位置保持）
        // 橡皮筋持续向下拉，需要持续发送保持命令
        public string HoldCommand { get; set; } = "$J=G91 Z0.05 F50";   // 微小移动保持位置（持续发送）
        public int HoldIntervalMs { get; set; } = 50;                    // 保持命令发送间隔
        // 可配置的降笔/抬笔命令（默认值可根据机器调整）
        public string DropCommand { get; set; } = "$J=G91 Z-2.0 F300";  // 落笔更慢更稳
        public string RaiseCommand { get; set; } = "$J=G91 Z2.5 F400";    // 抬笔更高抵抗橡皮筋拉力
        // 在 Control 类中添加以下公共属性
        public PointData[] DataArray => dataArray;
        public int TotalPoints => scanSettings?.TotalPoints ?? 0;
        public bool HasData => scanSettings != null && dataArray != null;
        public string[] LatestLines { get; set; }

        // 获取每行的点数
        public int GetPointsPerRow()
        {
            // X_points is double; cast to int safely and add 1
            if (scanSettings == null) return 0;
            return (int)scanSettings.X_points + 1;
        }

        // 添加实时绘图事件
        public event Action<int> PointScanned;
        // 声明结构体
        public struct PointData
        {
            public int Order;
            public double X;
            public double Y;
            public double Voltage;
            public PointData(int order, double x, double y, double voltage)
            {
                Order = order;
                X = x;
                Y = y;
                Voltage = voltage;
            }
        }
        // 数据数组；在生成路径时按需要分配大小以避免索引越界/溢出
        PointData[] dataArray = new PointData[0];
        // 待补充数据的位置列表（用于记录测量失败需要后续插值的点）
        List<int> pendingFillPositions = new List<int>();
        // 上一个有效数据的位置（用于插值补充）
        int lastValidDataPos = -1;
        public class ScanSettings
        {
            public int NextPosition { get; set; }
            public int TotalPoints { get; set; }
            public double X_points { get; set; }
            public double Y_points { get; set; }
            public ScanSettings(int nextPosition, int totalPoints, double x_points, double y_points)
            {
                NextPosition = nextPosition;
                TotalPoints = totalPoints;
                X_points = x_points;
                Y_points = y_points;
            }
        }
        ScanSettings scanSettings;
        // 声明数组（假设长度为N）

        enum GrblState
        {
            Run,
            Idle,
            Alarm,
            Hold,
            Jog,
            Door,
            Check,
            Home,
            Sleep,
            Unknown
        }

        private SerialPort SerialPort_control, SerialPort_data;
        // 定义一个结构体来封装扫描参数
        public struct ScanParameter
        {
            // 自动属性（推荐：封装性更好）
            public double MaxLimitX { get; set; } // Pascal命名法（属性）
            public double MaxLimitY { get; set; }
            public int MinStep { get; set; }
            public double Speed { get; set; }

            public string Shape { get; set; } // 新增扫描形状参数

            public double Radius { get; set; }

            public bool PrecisionMode { get; set; } // 1mm精细测量模式

            // 电机方向控制（用于修正方向反转问题）
            public bool ReverseX { get; set; } // X轴方向反转
            public bool ReverseY { get; set; } // Y轴方向反转


            // 可选：自定义构造函数（初始化参数）
            public ScanParameter(double maxLimitX, double maxLimitY, int minStep, double speed, string shape, double radius, bool precisionMode = false)
            {
                MaxLimitX = maxLimitX;
                MaxLimitY = maxLimitY;
                MinStep = minStep;
                Speed = speed;
                Shape = shape;
                Radius = radius;
                PrecisionMode = precisionMode;
                ReverseX = false;  // 在构造函数中初始化
                ReverseY = false;  // 在构造函数中初始化
            }

        }
        private ScanParameter scanParam;// 定义一个成员变量来保存扫描参数

        public void GrblControl(SerialPort Port_contrl, SerialPort Port_data, Control.ScanParameter scanParameter)
        {
            // 如果已有扫描在运行，先请求停止
            if (IsScanRunning)
            {
                try { _cts?.Cancel(); } catch { }
            }

            SerialPort_control = Port_contrl;
            SerialPort_data = Port_data;
            scanParam = scanParameter;

            // 创建新的取消令牌源并启动扫描任务（后台运行）
            _cts = new CancellationTokenSource();
            CancellationToken ct = _cts.Token;
            IsScanRunning = true;
            Task.Run(async () =>
            {
                try
                {
                    await this.ExecuteAsync(SerialPort_control, SerialPort_data, scanParam, ct);
                }
                catch (OperationCanceledException) { /* 取消正常 */ }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("扫描任务异常：" + ex.Message);
                }
                finally
                {
                    IsScanRunning = false;
                    ScanStopped?.Invoke();
                }
            });
        }

        private void SendCode(SerialPort port, string CODE)
        {
            byte[] data = Encoding.ASCII.GetBytes(CODE + "\r\n");
            port.Write(data, 0, data.Length);
        }
        //检查机器运行状态，返回值为布尔型变量，1为运行


        private async Task<GrblState> IsRunState()
        {
            try
            {
                if (!SerialPort_control.IsOpen)
                {
                    Console.WriteLine("串口未打开");
                    return GrblState.Unknown;
                }

                LatestLines = new string[0];
                // 发送状态查询命令
                SendCode(SerialPort_control, "?");

                // 等待新数据到来（最多等200ms，每10ms检查一次）
                string[] response = null;
                for (int i = 0; i < 20; i++)
                {
                    await Task.Delay(10);
                    response = LatestLines;
                    if (!(response is null))
                        break;
                }
                Console.WriteLine("本次响应: " + (string[])null);

                if (response is null)
                    return GrblState.Unknown;
                foreach (string line in response)
                {

                    Console.WriteLine($"响应行: {line}"); // 打印行内容（无需索引也能输出）

                    // 如果状态是独立单词
                    // 判断是否包含 "Run"（忽略大小写）
                    if (line.IndexOf("Run", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return GrblState.Run;
                    }

                    // 判断是否包含 "Idle"（忽略大小写）
                    if (line.IndexOf("Idle", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return GrblState.Idle;
                    }
                    // ... 其他状态判断（如 Hold、Alarm 等）
                }

                // 如果遍历完都没匹配到状态，返回Unknown
                return GrblState.Unknown;
            }
            catch (Exception ex)
            {
                Console.WriteLine("查询GRBL状态失败：" + ex.Message);
                return GrblState.Unknown;
            }
        }
        //生成一个扫描坐标路径，输入为扫描参数结构体，输出为坐标列表
        // 修改方法签名，添加形状参数

        private void Creatpath(ScanParameter ScanParameterStructure)
        {
            bool isPrecisionMode = ScanParameterStructure.PrecisionMode;
            const int CHANNEL_COUNT = 4; // 四个通道
            const double CHANNEL_SPACING = 1.0; // 通道间距1mm

            int X_points, Y_points, theoreticalTotal;

            if (isPrecisionMode)
            {
                // 精细模式：一次记录四个点，间距1mm，电机一次移动4mm
                // X方向：电机每次移动4mm，实际测量点间距1mm
                int X_groups = (int)(ScanParameterStructure.MaxLimitX / (CHANNEL_COUNT * CHANNEL_SPACING));
                Y_points = (int)(ScanParameterStructure.MaxLimitY / ScanParameterStructure.MinStep);

                // 使用 long 计算以检测并避免整数溢出
                long totalPointsLong = ((long)X_groups + 1L) * ((long)Y_points + 1L) * CHANNEL_COUNT;
                if (totalPointsLong > int.MaxValue)
                {
                    throw new InvalidOperationException("计算得到的点位数量超出允许范围，请增大最小步长或减小扫描范围。");
                }
                theoreticalTotal = (int)totalPointsLong;

                double center_x = ScanParameterStructure.MaxLimitX / 2;
                double center_y = ScanParameterStructure.MaxLimitY / 2;

                // 判断扫描形状
                bool isCircular = ScanParameterStructure.Shape.Contains("圆形") || ScanParameterStructure.Shape.Equals("Circle", StringComparison.OrdinalIgnoreCase);

                double radiusLimit = ScanParameterStructure.Radius; // 圆形区域半径限制
                double radiusLimitSq = radiusLimit * radiusLimit;

                // 预分配数组
                if (dataArray == null || dataArray.Length < theoreticalTotal)
                {
                    dataArray = new PointData[theoreticalTotal];
                }

                int i = 0; // 实际有效点数计数器
                int xp_group, yp;

                for (yp = 0; yp <= Y_points; yp++)
                {
                    double currentY = ScanParameterStructure.MinStep * yp;

                    // 蛇形扫描：偶数行从左到右，奇数行从右到左
                    if (yp % 2 == 0) // 偶数行：从左到右
                    {
                        for (xp_group = 0; xp_group <= X_groups; xp_group++)
                        {
                            // 每个电机位置生成4个点，间距1mm
                            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                            {
                                // 计算当前点的X坐标：电机位置 + 通道偏移
                                double currentX = xp_group * CHANNEL_COUNT * CHANNEL_SPACING + ch * CHANNEL_SPACING;
                                
                                // 检查是否超出X最大范围
                                if (currentX > ScanParameterStructure.MaxLimitX)
                                    continue;
                                    
                                bool shouldAdd = false;

                                if (isCircular)
                                {
                                    // 圆形区域判断
                                    double dx = currentX - center_x;
                                    double dy = currentY - center_y;
                                    if (dx * dx + dy * dy <= radiusLimitSq)
                                    {
                                        shouldAdd = true;
                                    }
                                }
                                else
                                {
                                    // 矩形区域判断（全部点都添加）
                                    shouldAdd = true;
                                }

                                if (shouldAdd)
                                {
                                    dataArray[i].X = currentX;
                                    dataArray[i].Y = currentY;
                                    dataArray[i].Order = i;
                                    i++;
                                }
                            }
                        }
                    }
                    else // 奇数行：从右到左
                    {
                        for (xp_group = X_groups; xp_group >= 0; xp_group--)
                        {
                            // 每个电机位置生成4个点，间距1mm
                            for (int ch = CHANNEL_COUNT - 1; ch >= 0; ch--) // 从右到左
                            {
                                // 计算当前点的X坐标：电机位置 + 通道偏移
                                double currentX = xp_group * CHANNEL_COUNT * CHANNEL_SPACING + ch * CHANNEL_SPACING;
                                
                                // 检查是否超出X最大范围
                                if (currentX > ScanParameterStructure.MaxLimitX)
                                    continue;
                                    
                                bool shouldAdd = false;

                                if (isCircular)
                                {
                                    // 圆形区域判断
                                    double dx = currentX - center_x;
                                    double dy = currentY - center_y;
                                    if (dx * dx + dy * dy <= radiusLimitSq)
                                    {
                                        shouldAdd = true;
                                    }
                                }
                                else
                                {
                                    // 矩形区域判断
                                    shouldAdd = true;
                                }

                                if (shouldAdd)
                                {
                                    dataArray[i].X = currentX;
                                    dataArray[i].Y = currentY;
                                    dataArray[i].Order = i;
                                    i++;
                                }
                            }
                        }
                    }
                }

                // 如果有点被过滤，截断数组释放多余空间
                if (i < theoreticalTotal)
                {
                    Array.Resize(ref dataArray, i);
                }

                // 更新 scanSettings
                scanSettings = new ScanSettings(0, dataArray.Length, X_groups * CHANNEL_COUNT, Y_points);
            }
            else
            {
                // 普通模式：单通道，原有的路径生成逻辑
                X_points = (int)(ScanParameterStructure.MaxLimitX / ScanParameterStructure.MinStep);
                Y_points = (int)(ScanParameterStructure.MaxLimitY / ScanParameterStructure.MinStep);

                // 使用 long 计算以检测并避免整数溢出
                long totalPointsLong = ((long)X_points + 1L) * ((long)Y_points + 1L);
                if (totalPointsLong > int.MaxValue)
                {
                    throw new InvalidOperationException("计算得到的点位数量超出允许范围，请增大最小步长或减小扫描范围。");
                }
                theoreticalTotal = (int)totalPointsLong;

                double center_x = ScanParameterStructure.MaxLimitX / 2;
                double center_y = ScanParameterStructure.MaxLimitY / 2;

                // 判断扫描形状
                bool isCircular = ScanParameterStructure.Shape.Contains("圆形") || ScanParameterStructure.Shape.Equals("Circle", StringComparison.OrdinalIgnoreCase);

                double radiusLimit = ScanParameterStructure.Radius; // 圆形区域半径限制
                double radiusLimitSq = radiusLimit * radiusLimit;

                // 预分配数组
                if (dataArray == null || dataArray.Length < theoreticalTotal)
                {
                    dataArray = new PointData[theoreticalTotal];
                }

                int i = 0; // 实际有效点数计数器
                int xp, yp;

                for (yp = 0; yp <= Y_points; yp++)
                {
                    double currentY = ScanParameterStructure.MinStep * yp;

                    // 蛇形扫描：偶数行从左到右，奇数行从右到左
                    if (yp % 2 == 0) // 偶数行：从左到右
                    {
                        for (xp = 0; xp <= X_points; xp++)
                        {
                            double currentX = ScanParameterStructure.MinStep * xp;
                            bool shouldAdd = false;

                            if (isCircular)
                            {
                                // 圆形区域判断
                                double dx = currentX - center_x;
                                double dy = currentY - center_y;
                                if (dx * dx + dy * dy <= radiusLimitSq)
                                {
                                    shouldAdd = true;
                                }
                            }
                            else
                            {
                                // 矩形区域判断（全部点都添加）
                                shouldAdd = true;
                            }

                            if (shouldAdd)
                            {
                                dataArray[i].X = currentX;
                                dataArray[i].Y = currentY;
                                dataArray[i].Order = i;
                                i++;
                            }
                        }
                    }
                    else // 奇数行：从右到左
                    {
                        for (xp = X_points; xp >= 0; xp--)
                        {
                            double currentX = ScanParameterStructure.MinStep * xp;
                            bool shouldAdd = false;

                            if (isCircular)
                            {
                                // 圆形区域判断
                                double dx = currentX - center_x;
                                double dy = currentY - center_y;
                                if (dx * dx + dy * dy <= radiusLimitSq)
                                {
                                    shouldAdd = true;
                                }
                            }
                            else
                            {
                                // 矩形区域判断
                                shouldAdd = true;
                            }

                            if (shouldAdd)
                            {
                                dataArray[i].X = currentX;
                                dataArray[i].Y = currentY;
                                dataArray[i].Order = i;
                                i++;
                            }
                        }
                    }
                }

                // 如果有点被过滤，截断数组释放多余空间
                if (i < theoreticalTotal)
                {
                    Array.Resize(ref dataArray, i);
                }

                // 更新 scanSettings
                scanSettings = new ScanSettings(0, dataArray.Length, X_points, Y_points);
            }
        }

        // 调用处（在另一个.cs文件中）
        // string selectedShape = comboBox10.SelectedItem.ToString();
        // Creatpath(scanParameter, selectedShape);

        private async Task MoveToNextPoint(ScanSettings stru, SerialPort Port_contrl, ScanParameter ScanParameterStructure)
        {
            if (stru.NextPosition >= stru.TotalPoints)
            {
                MessageBox.Show("扫描完成");
                return;
            }

            bool isPrecisionMode = ScanParameterStructure.PrecisionMode;
            int CHANNEL_COUNT = 4;
            
            // 精细模式：每4个点为一组，共享同一个电机位置
            // 普通模式：每个点都需要移动
            bool needMove;
            if (isPrecisionMode)
            {
                // 精细模式：只有当 NextPosition 是4的倍数时才需要移动电机
                needMove = (stru.NextPosition % CHANNEL_COUNT == 0);
            }
            else
            {
                // 普通模式：每个点都需要移动
                needMove = true;
            }

            if (needMove)
            {
                // 如果不是第一个点，先抬笔以避免移动时拖笔
                if (stru.NextPosition > 0)
                {
                    try { SendCode(Port_contrl, RaiseCommand); } catch { }
                    // 等待抬笔完成
                    await Task.Delay(400);
                }

                // 计算实际坐标（支持方向反转）
                double targetX = dataArray[stru.NextPosition].X;
                double targetY = dataArray[stru.NextPosition].Y;
                
                // 根据方向设置调整坐标
                if (ScanParameterStructure.ReverseX)
                {
                    targetX = ScanParameterStructure.MaxLimitX - targetX;
                }
                if (ScanParameterStructure.ReverseY)
                {
                    targetY = ScanParameterStructure.MaxLimitY - targetY;
                }

                // 发送快速定位到目标 XY
                SendCode(Port_contrl, $"$J=G90 X{targetX} Y{targetY} F{ScanParameterStructure.Speed}");
                
                // 启动持续保持任务，防止橡皮筋拉下探针
                var holdCts = new CancellationTokenSource();
                var holdTask = Task.Run(async () =>
                {
                    while (!holdCts.Token.IsCancellationRequested)
                    {
                        try { SendCode(Port_contrl, HoldCommand); } catch { }
                        await Task.Delay(HoldIntervalMs, holdCts.Token);
                    }
                });
                
                // 给控制器一点时间执行移动
                int moveTime = isPrecisionMode ? 1000 : 800;
                await Task.Delay(moveTime);
                
                // 停止持续保持任务
                holdCts.Cancel();
                try { await holdTask; } catch { }
            }
            else
            {
                // 精细模式同一电机位置内的其他点，不需要移动，只需短暂等待
                await Task.Delay(100);
            }
        }
        // 简化后的滤波配置（保留核心参数，降低复杂度）
        private readonly double VOLTAGE_UPPER_LIMIT = 10.0;    // 电压上限
        private readonly double VOLTAGE_LOWER_LIMIT = 0.0;     // 电压下限
        private readonly int MULTI_MEASURE_TIMES = 3;          // 单点位测量次数（小数据建议3次）
        private readonly double OUTLIER_THRESHOLD = 1.0;       // 异常值剔除阈值（绝对偏差）


        // 数据项结构体（补充定义）
        public struct DataItem
        {
            public double Voltage;
            // 可添加其他字段
        }

        private async Task Scan(int startPosition, SerialPort Port_data)
        {
            LatestLines = new string[0];
            double[] finalVoltages = new double[4];
            for (int i = 0; i < 4; i++) finalVoltages[i] = 0.0;

            bool isPrecisionMode = scanParam.PrecisionMode;
            int activeChannels = isPrecisionMode ? 4 : 1;
            bool isDataValid = false;

            for (int retryRound = 0; retryRound < 3 && !isDataValid; retryRound++)
            {
                try
                {
                    // 收集3次测量数据
                    var multiMeasureVoltages = new List<double[]>();

                    for (int measureIdx = 0; measureIdx < MULTI_MEASURE_TIMES; measureIdx++)
                    {
                        double[] voltages = await SingleMeasure(Port_data);
                        multiMeasureVoltages.Add(voltages);
                        await Task.Delay(30); // 每次测量间隔30ms
                    }

                    // 对每个通道分别滤波处理
                    if (multiMeasureVoltages.Count >= MULTI_MEASURE_TIMES)
                    {
                        bool allChValid = true;

                        for (int ch = 0; ch < activeChannels; ch++)
                        {
                            // 提取该通道的所有测量值
                            var chVoltages = multiMeasureVoltages.Select(v => v[ch]).ToList();

                            // 步骤1：计算中位数
                            double median = GetMedian(chVoltages);

                            // 步骤2：剔除偏离中位数过大的异常值
                            var filtered = chVoltages
                                .Where(v => Math.Abs(v - median) <= OUTLIER_THRESHOLD)
                                .ToList();

                            // 步骤3：计算有效数据的数量
                            int validCount = filtered.Count;

                            // 判断：如果3次中2次以上都是异常值，则认为数据无效
                            if (validCount < 2)
                            {
                                allChValid = false;
                                break;
                            }

                            // 取滤波后数据的平均值
                            finalVoltages[ch] = filtered.Average();
                        }

                        if (allChValid)
                        {
                            isDataValid = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"扫描位置{startPosition}第{retryRound + 1}次重试出错：{ex.Message}");
                }
            }

            // 如果本次测量无效，记录需要补充的位置
            if (!isDataValid)
            {
                if (isPrecisionMode)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        if (startPosition + i < dataArray.Length && !pendingFillPositions.Contains(startPosition + i))
                        {
                            pendingFillPositions.Add(startPosition + i);
                        }
                    }
                }
                else
                {
                    if (!pendingFillPositions.Contains(startPosition))
                    {
                        pendingFillPositions.Add(startPosition);
                    }
                }
                Console.WriteLine($"记录待补充位置：{startPosition}，当前待补充列表：{string.Join(",", pendingFillPositions)}");
            }

            // 补充之前记录的需要补充的点
            if (pendingFillPositions.Count > 0 && isDataValid)
            {
                var filledPositions = new List<int>();
                
                foreach (int fillPos in pendingFillPositions)
                {
                    // 使用(上一个有效数据 + 当前有效数据) / 2 进行插值
                    if (lastValidDataPos >= 0 && lastValidDataPos < dataArray.Length)
                    {
                        double prevVoltage = dataArray[lastValidDataPos].Voltage;
                        double currVoltage = isPrecisionMode ? finalVoltages[0] : finalVoltages[0];
                        double fillVoltage = (prevVoltage + currVoltage) / 2.0;
                        dataArray[fillPos].Voltage = fillVoltage;
                        filledPositions.Add(fillPos);
                        Console.WriteLine($"补充数据：位置{fillPos}，使用({prevVoltage}+{currVoltage})/2={fillVoltage}");
                    }
                }

                // 清除已补充的点
                foreach (int pos in filledPositions)
                {
                    pendingFillPositions.Remove(pos);
                }
            }

            // 赋值最终结果
            if (isPrecisionMode)
            {
                for (int i = 0; i < 4 && startPosition + i < dataArray.Length; i++)
                {
                    dataArray[startPosition + i].Voltage = finalVoltages[i];
                    dataArray[startPosition + i].Order = startPosition + i;
                }
            }
            else
            {
                dataArray[startPosition].Voltage = finalVoltages[0];
                dataArray[startPosition].Order = startPosition;
            }

            // 更新上一个有效数据的位置
            if (isDataValid)
            {
                lastValidDataPos = startPosition;
            }

            ScanCompleteState = CompleteOrNotState.YES;
        }

        /// <summary>
        /// 单次测量：解析四个通道(ch1-ch4)的数据或单通道ch1
        /// </summary>
        private async Task<double[]> SingleMeasure(SerialPort Port_data)
        {
            LatestLines = new string[0];
            double[] voltages = new double[4]; // ch1, ch2, ch3, ch4
            for (int i = 0; i < 4; i++) voltages[i] = 0.0; // 初始化为0

            bool isPrecisionMode = scanParam.PrecisionMode;

            try
            {
                // 发送测量指令
                byte[] data = Port_data.Encoding.GetBytes("AT+AIREAD\r\n");
                Port_data.Write(data, 0, data.Length);

                // 等待响应（数据一次发回来，不需要等待太久）
                string[] response = null;
                int waitCount = isPrecisionMode ? 10 : 8; // 精细模式10次，普通模式8次
                int requiredLines = isPrecisionMode ? 4 : 1; // 精细模式需要4行，普通模式只需1行
                
                for (int i = 0; i < waitCount; i++)
                {
                    await Task.Delay(10);
                    response = LatestLines;
                    if (response != null && response.Length >= requiredLines)
                        break;
                }

                // 解析数据
                if (response != null && response.Length > 0)
                {
                    foreach (string line in response)
                    {
                        string cleanLine = line.Trim();
                        
                        if (isPrecisionMode)
                        {
                            // 精细模式：解析四个通道
                            if (cleanLine.IndexOf("ch1:", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                voltages[0] = ParseVoltageData(cleanLine);
                            }
                            else if (cleanLine.IndexOf("ch2:", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                voltages[1] = ParseVoltageData(cleanLine);
                            }
                            else if (cleanLine.IndexOf("ch3:", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                voltages[2] = ParseVoltageData(cleanLine);
                            }
                            else if (cleanLine.IndexOf("ch4:", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                voltages[3] = ParseVoltageData(cleanLine);
                            }
                        }
                        else
                        {
                            // 普通模式：只解析ch1
                            if (cleanLine.IndexOf("ch1", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                voltages[0] = ParseVoltageData(cleanLine);
                                break; // 找到ch1就退出
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"单次测量失败: {ex.Message}");
                for (int i = 0; i < 4; i++) voltages[i] = 0.0;
            }

            return voltages;
        }

        /// <summary>
        /// 简化的中位数计算（适配小数据）
        /// </summary>
        private double GetMedian(List<double> values)
        {
            if (values.Count == 0) return -1;
            var sorted = values.OrderBy(v => v).ToList();
            int mid = sorted.Count / 2;
            return sorted.Count % 2 == 1 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2.0;
        }

        /// <summary>
        /// 电压解析：保留核心逻辑，增加容错
        /// </summary>
        public double ParseVoltageData(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return -1;

            try
            {
                string[] parts = input.Split(',');
                // 适配不同格式，增加容错
                if (parts.Length >= 2 && double.TryParse(parts[1].Trim(), out double mvValue))
                {
                    double voltage = mvValue / 1000.0;
                    // 解析后再次校验范围
                    return (voltage >= VOLTAGE_LOWER_LIMIT && voltage <= VOLTAGE_UPPER_LIMIT) ? voltage : -1;
                }
            }
            catch
            {
                // 静默失败，返回无效值
            }
            return -1;
        }
        public string SaveSimplePointData(System.Windows.Forms.TextBox logTextBox = null)
        {
            try
            {
                // 1. 核心：创建默认目录+生成不重复文件名
                string saveDir = Path.Combine(Application.StartupPath, "ScanData");
                Directory.CreateDirectory(saveDir); // 无需判断是否存在，CreateDirectory会自动处理
                string fileName = $"ScanData_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                string fullPath = Path.Combine(saveDir, fileName);

                // 2. 核心：写入数据（仅保存有效数据）
                int saveCount = 0;
                using (StreamWriter writer = new StreamWriter(fullPath))
                {
                    writer.WriteLine("Order,X,Y,Voltage");
                    foreach (PointData point in dataArray)
                    {
                        if (point.Order >= scanSettings.TotalPoints) break;
                        writer.WriteLine($"{point.Order},{point.X:F2},{point.Y:F2},{point.Voltage:F4}");
                        saveCount++;
                    }
                }

                // 3. 反馈1：追加到文本框（跨线程安全）
                string successMsg = $"[{DateTime.Now:HH:mm:ss}] 保存成功：{fullPath} | 共{saveCount}条数据\r\n";
                if (logTextBox != null)
                {
                    if (logTextBox.InvokeRequired)
                        logTextBox.Invoke(new Action(() => logTextBox.AppendText(successMsg)));
                    else
                        logTextBox.AppendText(successMsg);
                }

                // 4. 反馈2：弹窗提示
                MessageBox.Show($"数据保存成功！\r\n路径：{fullPath}\r\n记录数：{scanSettings.TotalPoints}", "保存完成",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                return fullPath;
            }
            catch (Exception ex)
            {
                // 异常反馈
                string errorMsg = $"[{DateTime.Now:HH:mm:ss}] 保存失败：{ex.Message}\r\n";
                if (logTextBox != null)
                {
                    if (logTextBox.InvokeRequired)
                        logTextBox.Invoke(new Action(() => logTextBox.AppendText(errorMsg)));
                    else
                        logTextBox.AppendText(errorMsg);
                }
                MessageBox.Show($"保存失败：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return string.Empty;
            }
        }
        enum CompleteOrNotState
        {
            YES,
            NO,
        }
        CompleteOrNotState ScanCompleteState;

        enum PrensentWorkState
        {
            WAIT,
            IDLE,
            SCAN,
            RUN,
            WORKFINISHIED,
            ALLFINISHED,
            EXTI
        }
        PrensentWorkState prensentWorkState;

        public void StopScan()
        {
            // 请求取消后台扫描任务
            try
            {
                _cts?.Cancel();
            }
            catch { }
            // 同步设置状态机为退出状态，ExecuteAsync 会检测取消并返回
            prensentWorkState = PrensentWorkState.EXTI;
        }
        private async Task ExecuteAsync(SerialPort Port_contrl, SerialPort Port_data, ScanParameter ScanParameterStructure, CancellationToken ct)
        {
            const int CHANNEL_COUNT = 4; // 四通道模式
            bool isPrecisionMode = ScanParameterStructure.PrecisionMode;

            for (int i = 0; i < dataArray.Length; i++)
            {
                dataArray[i].Order = -1; // 初始化数据数组
                dataArray[i].X = 0;
                dataArray[i].Y = 0;
                dataArray[i].Voltage = 0;
            }

            // 重置补充数据相关的状态
            pendingFillPositions.Clear();
            lastValidDataPos = -1;

            SendCode(Port_contrl, "G92 X0 Y0 Z0"); // 设置当前坐标为原点
            Creatpath(ScanParameterStructure); // 生成扫描路径
            prensentWorkState = PrensentWorkState.SCAN;
            ScanCompleteState = CompleteOrNotState.NO;

            while (true)
            {
                ct.ThrowIfCancellationRequested();
                if (scanSettings.NextPosition == 0)
                {
                    prensentWorkState = PrensentWorkState.SCAN;
                }
                // 根据当前状态执行相应的操作
                switch (prensentWorkState)
                {
                    case PrensentWorkState.WAIT:
                        int delaytime = 0;
                        int pointsPerRow = (int)scanSettings.X_points + 1;
                        
                        if (isPrecisionMode)
                        {
                            // 精细模式：判断是否换行（每个电机位置对应4个点）
                            if (scanSettings.NextPosition > 0 && scanSettings.NextPosition % pointsPerRow == 0)
                            {
                                // 换行时需要更长时间
                                delaytime = (int)(ScanParameterStructure.MaxLimitX / ScanParameterStructure.Speed * 1000) + 200;
                            }
                            else
                            {
                                // 同一行内移动，移动4mm
                                delaytime = (int)(4.0 / ScanParameterStructure.Speed * 1000) + 100;
                            }
                        }
                        else
                        {
                            // 普通模式：按照原来的逻辑
                            if (scanSettings.NextPosition % pointsPerRow == 1)
                            {
                                delaytime = (int)(ScanParameterStructure.MaxLimitX / ScanParameterStructure.Speed * 1000) + 200;
                            }
                            else
                            {
                                delaytime = (int)(ScanParameterStructure.MinStep / ScanParameterStructure.Speed * 1000);
                            }
                        }
                        await Task.Delay(delaytime, ct);

                        GrblState grbstate = await IsRunState();
                        if (grbstate != GrblState.Idle)
                        {
                            await Task.Delay(25, ct);
                        }
                        else if (grbstate == GrblState.Idle)
                        {
                            await Task.Delay(200, ct);
                            prensentWorkState = PrensentWorkState.SCAN;
                        }
                        else if (grbstate == GrblState.Unknown)
                        {
                            break;
                        }
                        break;
                    case PrensentWorkState.IDLE:
                        break;
                    case PrensentWorkState.RUN:
                        // 精细模式：只有当需要移动到新的电机位置时才抬笔移动
                        bool needMove;
                        if (isPrecisionMode)
                        {
                            needMove = (scanSettings.NextPosition % CHANNEL_COUNT == 0);
                        }
                        else
                        {
                            needMove = true;
                        }
                        
                        if (needMove && scanSettings.NextPosition > 0)
                        {
                            SendCode(Port_contrl, RaiseCommand);
                            await Task.Delay(400); // 增加等待时间确保完全抬起
                        }
                        ct.ThrowIfCancellationRequested();
                        await MoveToNextPoint(scanSettings, Port_contrl, ScanParameterStructure);
                        
                        // 如果是新的电机位置，需要落笔
                        if (needMove)
                        {
                            SendCode(Port_contrl, DropCommand);
                            await Task.Delay(500); // 增加等待时间确保完全落下
                        }
                        
                        prensentWorkState = PrensentWorkState.SCAN;
                        break;
                    case PrensentWorkState.SCAN:
                        if (ScanCompleteState == CompleteOrNotState.NO)
                        {
                            int presentposition = scanSettings.NextPosition;
                            ct.ThrowIfCancellationRequested();
                            // 执行测量（Scan 方法处理数据）
                            await Scan(presentposition, Port_data);
                        }
                        else if (ScanCompleteState == CompleteOrNotState.YES)
                        {
                            ScanCompleteState = CompleteOrNotState.NO;
                            
                            // 根据模式调整位置增量
                            if (isPrecisionMode)
                            {
                                // 精细模式：一次跳过4个点
                                scanSettings.NextPosition += CHANNEL_COUNT;
                            }
                            else
                            {
                                // 普通模式：一次跳过1个点
                                scanSettings.NextPosition += 1;
                            }

                            // 触发实时绘图事件
                            PointScanned?.Invoke(scanSettings.NextPosition);
                            prensentWorkState = PrensentWorkState.RUN;
                        }
                        if (scanSettings.NextPosition >= scanSettings.TotalPoints)
                        {
                            MessageBox.Show($"数据扫描完成\r\n记录数：{scanSettings.TotalPoints}");
                            prensentWorkState = PrensentWorkState.ALLFINISHED;
                        }
                        break;
                    case PrensentWorkState.ALLFINISHED:
                        scanSettings.NextPosition = 0;
                        //弹出窗口指定路径生成文件

                        //SaveSimplePointData();
                        return; // 结束异步方法
                    case PrensentWorkState.EXTI:
                        scanSettings.NextPosition = 0;
                        ct.ThrowIfCancellationRequested();
                        return; // 结束异步方法
                }
            }

        }
    }

}
