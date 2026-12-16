//鼎阳SNA6142A矢量网络分析仪类，用于个人学习
//功能：连接/断开仪器，触发单次扫描，把当前测量的 S 参数保存成本地 .s2p 文件或 CSV 表格
using System.Globalization;
using System.Net.Sockets;
using System.Text;
using static System.Console;

namespace SharpKit.Instrument;

// 用法示例（写到 Program.cs 的 Main 里就能跑）：
//     var vna = new SNA6142A("192.168.101.13");
//     vna.Connect();
//     vna.SingleSweep();
//     vna.SaveS2P(@"D:\data\ka.s2p");   // 给仪器/仿真软件用的标准格式
//     vna.SaveCsv(@"D:\data\ka.csv");   // 给人看的表格，Excel 双击打开
//     vna.Disconnect();
public class SNA6142A : IDisposable
{
    //仪器通信参数
    public string Ip { get; set; }
    public int Port { get; set; }
    public int Timeout { get; set; } = 5000;

    //仪器状态参数
    public string? Idn { get; private set; }
    public bool IsConnected { get; private set; } = false;

    // 网络流和客户端。
    // 声明成可空类型（?）表示“还没连接时可以是 null”，
    // 这样没连接时访问它们会被 GetStream() 拦下，给出清楚的提示。
    private NetworkStream? _stream;
    private TcpClient? _client;

    //构造函数：端口默认 5025，这是矢网的 SCPI Socket 端口
    public SNA6142A(string ip, int port = 5025)
    {
        (Ip, Port) = ValidateIpPort(ip, port);
    }

    /// <summary>
    /// 连接到SNA6142A设备
    /// </summary>
    public void Connect()
    {
        Disconnect();
        try
        {
            _client = new TcpClient();
            _client.ReceiveTimeout = Timeout; // 设置接收超时时间为5秒
            _client.SendTimeout = Timeout; // 设置发送超时时间为5秒
            _client.Connect(Ip, Port);

            _stream = _client.GetStream();
        }
        catch (SocketException ex)
        {
            Disconnect();
            throw new Exception($"连接矢网失败{Ip}:{Port},Socket错误码{ex.SocketErrorCode}");
        }
        catch (Exception ex)
        {
            Disconnect();
            throw new Exception($"连接矢网失败{Ip}:{Port},错误信息:{ex.Message}");
        }
        Idn = Query("*IDN?");
        IsConnected = true;
        WriteLine($"连接成功，设备IDN：{Idn}");
    }

    /// <summary>
    /// 断开与仪器的连接
    /// </summary>
    public void Disconnect()
    {
        try
        {
            _stream?.Close();
            _stream?.Dispose();
        }
        catch { }

        try
        {
            _client?.Close();
            _client?.Dispose();
        }
        catch { }

        finally
        {
            _stream = null;
            _client = null;
            IsConnected = false;
        }
    }

    /// <summary>
    /// 触发一次单次扫描，并等到扫描真正结束
    /// </summary>
    public void SingleSweep()
    {
        // 第1步：切到单次(HOLD)模式，再立即触发一次扫描
        Send(":SENSe1:SWEep:MODE HOLD");
        Send(":INITiate1:IMMediate");

        // 第2步：读仪器自己估计的扫描时间（单位是秒）
        string timeText = Query(":SENSe1:SWEep:TIME?");
        double sweepTime = double.Parse(timeText, CultureInfo.InvariantCulture);

        // 第3步：等扫描结束。
        // 注意：不能用 *OPC? 判断是否扫完 —— 这台仪器收到 *OPC? 会立刻返回 1，
        // 并不等扫描完成。仪器报的扫描时间也偏乐观（实际要久一些），
        // 所以乘 2.2 再加 0.3 秒余量。
        int waitMilliseconds = (int)((sweepTime * 2.2 + 0.3) * 1000);
        Thread.Sleep(waitMilliseconds);
    }

    /// <summary>
    /// 把仪器当前测到的 S 参数保存成本地 .s2p 文件（给仪器/仿真软件用的标准格式）
    /// 建议先调用一次 SingleSweep()，保证存下来的是刚扫完的新数据
    /// 注意：仪器只把屏幕上已有迹线的参数写进文件，缺哪个参数的迹线，对应列就会是 0
    /// </summary>
    /// <param name="localPath">本地保存路径，例如 @"D:\data\ka.s2p"</param>
    public void SaveS2P(string localPath)
    {
        // 向仪器要一份当前测量的 s2p 内容（字节数组）
        byte[] content = DownloadS2P();

        // 简单检查一下收到的是不是 s2p 文件
        // s2p 的开头要么是 "!" 开头的注释，要么是 "#" 开头的格式行
        string head = Encoding.ASCII.GetString(content, 0, Math.Min(content.Length, 200));
        if (!head.StartsWith('!') && !head.StartsWith('#'))
        {
            throw new Exception("收到的内容不像 s2p 文件，请检查仪器上是否有测量数据");
        }

        // 写到本地磁盘（目标文件夹不存在的话先创建，否则 File.WriteAllBytes 会报错）
        string? folder = Path.GetDirectoryName(localPath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }
        File.WriteAllBytes(localPath, content);

        WriteLine($"s2p 已保存：{localPath}（{content.Length} 字节）");
    }

    /// <summary>
    /// 把仪器当前测到的 S 参数保存成 CSV 表格（用 Excel 双击就能打开看）
    /// 表格里每个 S 参数拆成“幅度(dB)”和“相位(度)”两列，比 s2p 的实部/虚部好读
    /// </summary>
    /// <param name="localPath">本地保存路径，例如 @"D:\data\ka.csv"</param>
    public void SaveCsv(string localPath)
    {
        byte[] content = DownloadS2P();
        string s2pText = Encoding.ASCII.GetString(content);
        string csvText = ConvertS2PToCsv(s2pText);

        string? folder = Path.GetDirectoryName(localPath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }
        // 用带 BOM 的 UTF-8 写，Excel 打开中文表头才不会乱码
        File.WriteAllText(localPath, csvText, Encoding.UTF8);

        WriteLine($"CSV 已保存：{localPath}");
    }

    /// <summary>
    /// 把电脑上已有的 .s2p 文件转成 CSV 表格（不需要连接仪器）
    /// </summary>
    /// <param name="s2pPath">已有的 .s2p 文件路径</param>
    /// <param name="csvPath">要生成的 .csv 文件路径</param>
    public static void S2PToCsv(string s2pPath, string csvPath)
    {
        string s2pText = File.ReadAllText(s2pPath, Encoding.ASCII);
        string csvText = ConvertS2PToCsv(s2pText);

        string? folder = Path.GetDirectoryName(csvPath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }
        File.WriteAllText(csvPath, csvText, Encoding.UTF8);

        WriteLine($"CSV 已保存：{csvPath}");
    }

    /// <summary>发送SCPI指令</summary>
    /// <returns>void</returns>
    public void Send(string cmd, bool printCmd = false)
    {
        NetworkStream stream = GetStream();
        cmd = FormatCommand(cmd);
        byte[] sendBytes = Encoding.ASCII.GetBytes(cmd);
        stream.Write(sendBytes, 0, sendBytes.Length);
        if (printCmd) WriteLine($"发送指令：{cmd.Trim()}");
    }

    /// <summary>
    /// 发送查询指令，并读回一行文字回复
    /// </summary>
    public string Query(string cmd, bool printCmd = false)
    {
        Send(cmd, printCmd);
        string reply = ReadLineReply();
        if (printCmd) WriteLine($"接收回复：{reply}");
        return reply;
    }

    /// <summary>
    /// 发送查询指令，并读回“块数据”（比如从仪器下载文件）
    /// 仪器返回的格式是：'#' + 1 位数字 N + N 位长度数字 + 数据正文
    /// 例如 "#539550" 后面紧跟着 39550 个字节的正文
    /// </summary>
    public byte[] QueryBlock(string cmd)
    {
        NetworkStream stream = GetStream();
        Send(cmd);

        // 第1步：读块头。
        // 块头和正文之间没有换行，所以只能按字节读：
        // 先读 '#'，再读 1 位数字 N（表示后面长度写了几位），再读 N 位长度
        int first = stream.ReadByte();
        if (first != '#')
        {
            // 不是块数据（比如仪器返回了错误文字），把整行一起提示出来
            string rest = ReadLineReply();
            throw new Exception($"仪器没有返回块数据，收到的是：{(char)first}{rest}");
        }

        int lengthDigits = stream.ReadByte() - '0'; // '5' -> 5，表示长度有 5 位
        byte[] lengthBytes = ReadBytes(stream, lengthDigits);
        int dataLength = int.Parse(Encoding.ASCII.GetString(lengthBytes));

        // 第2步：把正文读满 dataLength 个字节
        byte[] data = ReadBytes(stream, dataLength);

        // 第3步：正文后面仪器还多发了一个换行符，要读掉。
        // 不读掉的话，下一条查询会先读到这个空行，之后所有回复都会错位一格。
        ReadLineReply();

        return data;
    }

    /// <summary>
    /// 清理资源，关闭网络流和客户端连接
    /// </summary>
    public void Dispose()
    {
        Disconnect();
    }

    // ---------- 下面都是私有辅助方法 ----------

    // 向仪器要一份当前测量的 s2p 内容（字节数组）。
    // SaveS2P 和 SaveCsv 都要先下载，所以抽出来共用。
    private byte[] DownloadS2P()
    {
        // 第1步：告诉仪器存盘格式。RI = 实部 + 虚部，最不容易读错
        Send(":MMEMory:STORe:SNP:FORMat RI");

        // 第2步：告诉仪器这是 2 端口文件，取 1 号端口和 2 号端口
        Send(":MMEMory:STORe:SNP:TYPE:S2P 1,2");

        // 第3步：让仪器把当前测量存成一个文件。
        // 这个文件先存在仪器自己的磁盘里，路径是 /local/sharpkit.s2p
        string remotePath = "/local/sharpkit.s2p";
        Send($":MMEMory:STORe:SNP \"{remotePath}\"");

        // 第4步：把仪器上的这个文件内容读回电脑内存。
        // 注意这里要用 QueryBlock：文件是“块数据”，不是普通的一行文字
        byte[] content = QueryBlock($":MMEMory:TRANsfer? \"{remotePath}\"");

        // 第5步：删掉仪器上的临时文件，避免仪器磁盘里越堆越多
        Send($":MMEMory:DELete \"{remotePath}\"");

        return content;
    }

    // 把 s2p 文本转成 CSV 表格文本：第一行是表头，后面每个频点一行。
    // 做两件事：① 频率从 Hz 换成 GHz；② 实部/虚部 换算成 幅度(dB) + 相位(度)
    private static string ConvertS2PToCsv(string s2pText)
    {
        // 表头：每个 S 参数占两列（幅度、相位）
        StringBuilder csv = new StringBuilder();
        csv.AppendLine("频率(GHz),S11幅度(dB),S11相位(度),S21幅度(dB),S21相位(度),S12幅度(dB),S12相位(度),S22幅度(dB),S22相位(度)");

        // 按行拆开。RemoveEmptyEntries：空行直接不要
        string[] lines = s2pText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();

            // "!" 开头是注释行，跳过
            if (line.StartsWith('!')) continue;

            // "#" 开头是格式行，比如 "# Hz S RI R 50"
            if (line.StartsWith('#'))
            {
                // 这个类只会用 RI 格式存盘，其它格式（MA/DB）先不支持，免得算错
                if (!line.Contains("RI"))
                {
                    throw new Exception($"目前只支持 RI 格式的 s2p，格式行是：{line}");
                }
                continue;
            }

            // 数据行应该正好 9 列：频率 + 4 个参数的(实部, 虚部)
            string[] cells = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (cells.Length != 9)
            {
                throw new Exception($"s2p 数据行应该是 9 列，实际 {cells.Length} 列：{line}");
            }

            // 频率：Hz -> GHz，保留 6 位小数
            double freqHz = double.Parse(cells[0], CultureInfo.InvariantCulture);
            StringBuilder row = new StringBuilder();
            row.Append((freqHz / 1e9).ToString("F6", CultureInfo.InvariantCulture));

            // 依次处理 S11、S21、S12、S22（每列参数占 2 个数字：实部、虚部）
            for (int p = 0; p < 4; p++)
            {
                double re = double.Parse(cells[1 + p * 2], CultureInfo.InvariantCulture);
                double im = double.Parse(cells[2 + p * 2], CultureInfo.InvariantCulture);

                // 复数 -> 幅度(dB) + 相位(度)
                double mag = Math.Sqrt(re * re + im * im);
                double db = mag > 0 ? 20 * Math.Log10(mag) : -200; // 幅度为 0 时写 -200（跟仪器一致）
                double phase = Math.Atan2(im, re) * 180 / Math.PI;

                row.Append(',').Append(db.ToString("F2", CultureInfo.InvariantCulture));
                row.Append(',').Append(phase.ToString("F1", CultureInfo.InvariantCulture));
            }

            csv.AppendLine(row.ToString());
        }

        return csv.ToString();
    }

    // 从网络流里读满 count 个字节并返回。
    // 一次 Read 不一定能读够（数据会被网络分成几段），所以要循环读。
    private static byte[] ReadBytes(NetworkStream stream, int count)
    {
        byte[] buffer = new byte[count];
        int received = 0;
        while (received < count)
        {
            int n = stream.Read(buffer, received, count - received);
            if (n <= 0)
            {
                throw new Exception("读取数据时连接断开了");
            }
            received += n;
        }
        return buffer;
    }

    // 读一行回复：一直读到换行符 '\n' 为止。
    // 为什么不用 StreamReader.ReadLine：StreamReader 会“多读”一块数据放进自己的缓冲区，
    // 后面再读块数据（二进制）时会把内容吃掉，所以这里自己逐字节读。
    private string ReadLineReply()
    {
        NetworkStream stream = GetStream();
        List<byte> bytes = new List<byte>();
        while (true)
        {
            int b = stream.ReadByte(); // 读 1 个字节；返回 -1 表示连接断了
            if (b < 0) break;
            if (b == '\n') break; // 读到换行符，这一行结束
            if (b != '\r') bytes.Add((byte)b); // 回车符丢掉，其余留下
        }
        return Encoding.ASCII.GetString(bytes.ToArray()).Trim();
    }

    // 取出网络流；如果还没连接，就给出清楚的提示，
    // 避免后面报一个看不懂的“空引用”错误
    private NetworkStream GetStream()
    {
        if (_stream == null)
        {
            throw new Exception("还没有连接仪器，请先调用 Connect()");
        }
        return _stream;
    }

    private static (string Ip, int Port) ValidateIpPort(string ip, int port)
    {
        if (string.IsNullOrWhiteSpace(ip))
            throw new ArgumentException("Ip地址不能为空");

        if (!System.Net.IPAddress.TryParse(ip.Trim(), out var _))
            throw new ArgumentException("Ip地址格式不正确!!!");

        if (port < 1 || port > 65535)
            throw new ArgumentException("端口号必须在1-65535之间");

        return (ip.Trim(), port);
    }

    // 格式化指令，确保指令以换行符结尾
    private static string FormatCommand(string cmd)
    {
        if (!cmd.EndsWith('\n')) cmd += "\n";
        return cmd;
    }
}
