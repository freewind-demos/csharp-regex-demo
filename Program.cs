using System;
using System.Text.RegularExpressions;

namespace RegexDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 正则表达式演示 ===\n");

            // 1. Regex 类基本使用
            DemoBasicRegex();

            // 2. Match - 单个匹配
            DemoMatch();

            // 3. Matches - 多个匹配
            DemoMatches();

            // 4. 分组 (Groups)
            DemoGroups();

            // 5. 命名分组
            DemoNamedGroups();

            // 6. 替换 (Replace)
            DemoReplace();

            // 7. 常见模式
            DemoCommonPatterns();

            Console.WriteLine("\n=== 演示完成 ===");
        }

        /// <summary>
        /// 演示 Regex 类的基本用法
        /// Regex 类表示不可变的正则表达式
        /// </summary>
        static void DemoBasicRegex()
        {
            Console.WriteLine("--- 1. Regex 类基本使用 ---");

            // 方式一：直接使用静态方法
            bool isMatch = Regex.IsMatch("Hello World", @"World");
            Console.WriteLine($"Regex.IsMatch(\"Hello World\", @\"World\"): {isMatch}");

            // 方式二：创建 Regex 对象（可复用）
            Regex regex = new Regex(@"\d+");
            bool hasDigits = regex.IsMatch("abc123def");
            Console.WriteLine($"regex.IsMatch(\"abc123def\"): {hasDigits}");

            // 常用选项
            Regex regexIgnoreCase = new Regex(@"hello", RegexOptions.IgnoreCase);
            bool ignoreCase = regexIgnoreCase.IsMatch("HELLO");
            Console.WriteLine($"忽略大小写匹配 HELLO: {ignoreCase}");

            // 多行模式
            Regex multilineRegex = new Regex(@"^line", RegexOptions.Multiline);
            string multiLineText = "line1\nline2\nline3";
            MatchCollection matches = multilineRegex.Matches(multiLineText);
            Console.WriteLine($"多行模式匹配行数: {matches.Count}");

            Console.WriteLine();
        }

        /// <summary>
        /// 演示 Match 类 - 单个匹配结果
        /// Match 表示正则表达式的一次匹配结果
        /// </summary>
        static void DemoMatch()
        {
            Console.WriteLine("--- 2. Match 单个匹配 ---");

            string text = "我的邮箱是 test@example.com，欢迎联系！";
            Regex emailRegex = new Regex(@"\w+@\w+\.\w+");

            // Match() 返回第一个匹配
            Match match = emailRegex.Match(text);

            if (match.Success)
            {
                Console.WriteLine($"找到匹配: {match.Value}");
                Console.WriteLine($"匹配位置: {match.Index}");
                Console.WriteLine($"匹配长度: {match.Length}");
            }

            // 遍历所有匹配（使用 NextMatch）
            string text2 = "a1b2c3d4";
            Regex digitRegex = new Regex(@"\d");
            Match m = digitRegex.Match(text2);
            Console.Write("遍历匹配: ");
            while (m.Success)
            {
                Console.Write(m.Value + " ");
                m = m.NextMatch();
            }
            Console.WriteLine();

            Console.WriteLine();
        }

        /// <summary>
        /// 演示 Matches 类 - 所有匹配
        /// Matches 是 MatchCollection，包含所有匹配结果
        /// </summary>
        static void DemoMatches()
        {
            Console.WriteLine("--- 3. Matches 多个匹配 ---");

            string text = "苹果的价格是10元，香蕉是5元，橙子是8元";
            Regex priceRegex = new Regex(@"\d+");

            // 获取所有匹配
            MatchCollection matches = priceRegex.Matches(text);

            Console.WriteLine($"找到 {matches.Count} 个匹配:");
            foreach (Match match in matches)
            {
                Console.WriteLine($"  值: {match.Value}, 位置: {match.Index}");
            }

            // 使用 LINQ 获取所有匹配的值
            var values = matches.Cast<Match>().Select(m => m.Value).ToList();
            Console.WriteLine($"所有价格: {string.Join(", ", values)}");

            Console.WriteLine();
        }

        /// <summary>
        /// 演示分组 (Groups)
        /// 分组用圆括号 () 表示，可以捕获匹配的子串
        /// </summary>
        static void DemoGroups()
        {
            Console.WriteLine("--- 4. 分组 (Groups) ---");

            // 提取日期
            string date = "2024-03-15";
            Regex dateRegex = new Regex(@"(\d{4})-(\d{2})-(\d{2})");
            Match match = dateRegex.Match(date);

            if (match.Success)
            {
                Console.WriteLine($"完整匹配 (Group[0]): {match.Groups[0].Value}");
                Console.WriteLine($"年 (Group[1]): {match.Groups[1].Value}");
                Console.WriteLine($"月 (Group[2]): {match.Groups[2].Value}");
                Console.WriteLine($"日 (Group[3]): {match.Groups[3].Value}");
            }

            // 提取姓名和年龄
            string info = "张三=25岁";
            Regex personRegex = new Regex(@"(.+)=(\d+)岁");
            Match personMatch = personRegex.Match(info);

            if (personMatch.Success)
            {
                string name = personMatch.Groups[1].Value;
                string age = personMatch.Groups[2].Value;
                Console.WriteLine($"姓名: {name}, 年龄: {age}");
            }

            // 嵌套分组
            string phone = "138-1234-5678";
            Regex phoneRegex = new Regex(@"(\d{3})-(\d{4})-(\d{4})");
            Match phoneMatch = phoneRegex.Match(phone);

            if (phoneMatch.Success)
            {
                Console.WriteLine($"手机号: {phoneMatch.Value}");
                Console.WriteLine($"区号: {phoneMatch.Groups[1].Value}");
                Console.WriteLine($"中间: {phoneMatch.Groups[2].Value}");
                Console.WriteLine($"尾号: {phoneMatch.Groups[3].Value}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// 演示命名分组
        /// 命名分组使用 (?<name>pattern) 语法
        /// </summary>
        static void DemoNamedGroups()
        {
            Console.WriteLine("--- 5. 命名分组 (Named Groups) ---");

            string date = "2024/03/15";
            // 使用 (?<name>...) 定义命名分组
            Regex dateRegex = new Regex(@"(?<year>\d{4})/(?<month>\d{2})/(?<day>\d{2})");
            Match match = dateRegex.Match(date);

            if (match.Success)
            {
                // 通过组名访问
                Console.WriteLine($"年: {match.Groups["year"].Value}");
                Console.WriteLine($"月: {match.Groups["month"].Value}");
                Console.WriteLine($"日: {match.Groups["day"].Value}");

                // 同时也可以通过索引访问
                Console.WriteLine($"年(索引): {match.Groups[1].Value}");
            }

            // 提取 URL 各部分
            string url = "https://www.example.com:8080/path/to/page";
            Regex urlRegex = new Regex(
                @"^(?<protocol>\w+)://(?<host>[\w.]+)(:(?<port>\d+))?(?<path>.*)$");

            Match urlMatch = urlRegex.Match(url);
            if (urlMatch.Success)
            {
                Console.WriteLine($"\nURL 解析:");
                Console.WriteLine($"  协议: {urlMatch.Groups["protocol"].Value}");
                Console.WriteLine($"  主机: {urlMatch.Groups["host"].Value}");
                Console.WriteLine($"  端口: {urlMatch.Groups["port"].Value}");
                Console.WriteLine($"  路径: {urlMatch.Groups["path"].Value}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// 演示替换 (Replace)
        /// Replace 方法用于替换匹配的文本
        /// </summary>
        static void DemoReplace()
        {
            Console.WriteLine("--- 6. 替换 (Replace) ---");

            // 简单替换
            string text1 = "hello world";
            string result1 = Regex.Replace(text1, @"world", "C#");
            Console.WriteLine($"简单替换: {text1} → {result1}");

            // 使用匹配值进行替换
            string text2 = "手机号: 13812345678";
            string result2 = Regex.Replace(text2, @"(\d{3})(\d{4})(\d{4})", "$1****$3");
            Console.WriteLine($"手机号脱敏: {result2}");

            // 使用 MatchEvaluator 自定义替换逻辑
            string text3 = "2 + 3 = 5";
            string result3 = Regex.Replace(text3, @"\d+", m => (int.Parse(m.Value) * 2).ToString());
            Console.WriteLine($"计算替换: {text3} → {result3}");

            // 替换日期格式
            string date1 = "2024-03-15";
            string date2 = Regex.Replace(date1, @"(\d{4})-(\d{2})-(\d{2})", "$3/$2/$1");
            Console.WriteLine($"日期格式转换: {date1} → {date2}");

            // Split 分割字符串
            string text4 = "苹果,香蕉,橙子,葡萄";
            string[] fruits = Regex.Split(text4, @",");
            Console.WriteLine($"字符串分割: {string.Join(" | ", fruits)}");

            Console.WriteLine();
        }

        /// <summary>
        /// 演示常见正则表达式模式
        /// </summary>
        static void DemoCommonPatterns()
        {
            Console.WriteLine("--- 7. 常见模式 ---");

            // 邮箱
            string email = "user@example.com";
            bool isEmail = Regex.IsMatch(email, @"^[\w.-]+@[\w.-]+\.\w+$");
            Console.WriteLine($"邮箱验证: {email} = {isEmail}");

            // 手机号（中国大陆）
            string phone = "13812345678";
            bool isPhone = Regex.IsMatch(phone, @"^1[3-9]\d{9}$");
            Console.WriteLine($"手机号验证: {phone} = {isPhone}");

            // URL
            string url = "https://www.example.com";
            bool isUrl = Regex.IsMatch(url, @"^https?://[\w.-]+(/\S*)?$");
            Console.WriteLine($"URL 验证: {url} = {isUrl}");

            // IP 地址
            string ip = "192.168.1.1";
            bool isIp = Regex.IsMatch(ip, @"^(\d{1,3}\.){3}\d{1,3}$");
            Console.WriteLine($"IP 验证: {ip} = {isIp}");

            // 提取 HTML 标签内容
            string html = "<h1>标题</h1><p>段落</p>";
            Regex tagRegex = new Regex(@"<(\w+)>.*?</\1>");
            MatchCollection tagMatches = tagRegex.Matches(html);
            Console.Write("HTML 标签匹配: ");
            foreach (Match m in tagMatches)
            {
                Console.Write(m.Value + " ");
            }
            Console.WriteLine();

            // 提取数字（带小数）
            string numbers = "价格19.9元，重5.5kg";
            Regex numRegex = new Regex(@"\d+\.?\d*");
            MatchCollection numMatches = numRegex.Matches(numbers);
            Console.Write("数字提取: ");
            foreach (Match m in numMatches)
            {
                Console.Write(m.Value + " ");
            }
            Console.WriteLine();

            // 中文匹配
            string chinese = "你好World123";
            Regex chineseRegex = new Regex(@"[\u4e00-\u9fa5]+");
            Match chineseMatch = chineseRegex.Match(chinese);
            Console.WriteLine($"中文匹配: {chineseMatch.Value}");

            // 密码强度验证（至少6位，包含数字和字母）
            string password = "abc123";
            bool isStrongPwd = Regex.IsMatch(password, @"^(?=.*[A-Za-z])(?=.*\d).{6,}$");
            Console.WriteLine($"密码强度: {password} = {isStrongPwd}");

            Console.WriteLine();
        }
    }
}
