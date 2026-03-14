# C# 正则表达式演示

## 简介

本 demo 展示 C# 中正则表达式（Regex）的核心功能，包括：Regex 类基本用法、Match/Matches 匹配、分组与命名分组、替换操作、以及常见模式验证。

## 基本原理

正则表达式是一种强大的文本模式匹配工具，C# 通过 `System.Text.RegularExpressions` 命名空间提供支持：

- **Regex 类**：表示不可变的正则表达式，封装了匹配模式
- **Match 类**：表示单次匹配的结果，包含匹配的值、位置、长度等信息
- **MatchCollection**：表示所有匹配的集合
- **Groups**：分组机制允许捕获匹配的子串，支持索引和命名访问

## 启动和使用

### 环境要求
- .NET 6.0 或更高版本

### 安装和运行

```bash
# 进入目录
cd /Users/peng.li/workspace/freewind-demos/csharp-regex-demo

# 运行
dotnet run
```

## 教程

### 什么是正则表达式？

正则表达式是一种描述文本模式的语言，用于匹配、搜索、提取和替换文本。在 C# 中，通过 `System.Text.RegularExpressions` 命名空间使用。

### Regex 类

`Regex` 类是 C# 正则表达式的核心，有两种使用方式：

```csharp
// 方式一：静态方法（简单场景）
bool isMatch = Regex.IsMatch("Hello World", @"World");

// 方式二：创建 Regex 对象（可复用）
Regex regex = new Regex(@"\d+");
bool hasDigits = regex.IsMatch("abc123");
```

创建 `Regex` 对象时可以指定选项：

```csharp
// 忽略大小写
Regex regex1 = new Regex(@"hello", RegexOptions.IgnoreCase);

// 多行模式（^ 和 $ 匹配行首行尾）
Regex regex2 = new Regex(@"^line", RegexOptions.Multiline);

// 忽略空白和注释
Regex regex3 = new Regex(@"\d+ # 数字", RegexOptions.IgnorePatternWhitespace);
```

### Match 单个匹配

`Match` 表示正则表达式的一次匹配结果：

```csharp
string text = "邮箱: test@example.com";
Regex regex = new Regex(@"\w+@\w+\.\w+");
Match match = regex.Match(text);

if (match.Success)
{
    Console.WriteLine(match.Value);   // 匹配文本
    Console.WriteLine(match.Index);    // 位置
    Console.WriteLine(match.Length);   // 长度
}

// 使用 NextMatch 遍历
Match m = regex.Match(text);
while (m.Success)
{
    Console.WriteLine(m.Value);
    m = m.NextMatch();
}
```

关键属性：
- `Value`：匹配的文本
- `Index`：在原字符串中的起始位置
- `Length`：匹配文本的长度
- `Success`：是否匹配成功

### Matches 多个匹配

当需要获取所有匹配时，使用 `Matches` 方法：

```csharp
string text = "价格10元，促销5元，特价8元";
Regex regex = new Regex(@"\d+");
MatchCollection matches = regex.Matches(text);

Console.WriteLine($"找到 {matches.Count} 个匹配");
foreach (Match match in matches)
{
    Console.WriteLine(match.Value);
}

// 使用 LINQ
var values = matches.Cast<Match>().Select(m => m.Value).ToList();
```

### 分组 (Groups)

分组用圆括号 `()` 表示，可以捕获匹配的子串：

```csharp
string date = "2024-03-15";
Regex regex = new Regex(@"(\d{4})-(\d{2})-(\d{2})");
Match match = regex.Match(date);

match.Groups[0].Value  // 完整匹配: 2024-03-15
match.Groups[1].Value  // 第一组: 2024
match.Groups2].Value   // 第二组: 03
match.Groups[3].Value  // 第三组: 15
```

**注意**：`Groups[0]` 始终是完整匹配，从 `Groups[1]` 开始是第一个分组。

### 命名分组

使用 `(?<name>...)` 语法定义命名分组，代码更可读：

```csharp
string date = "2024/03/15";
Regex regex = new Regex(@"(?<year>\d{4})/(?<month>\d{2})/(?<day>\d{2})");
Match match = regex.Match(date);

match.Groups["year"].Value   // 2024
match.Groups["month"].Value  // 03
match.Groups["day"].Value    // 15
```

### 替换 (Replace)

正则表达式的替换功能非常强大：

```csharp
// 简单替换
string result = Regex.Replace("hello world", @"world", "C#");
// 结果: "hello C#"

// 使用反向引用 $1, $2
string phone = "13812345678";
string masked = Regex.Replace(phone, @"(\d{3})(\d{4})(\d{4})", "$1****$3");
// 结果: "138****5678"

// 使用 MatchEvaluator 自定义逻辑
string result = Regex.Replace("2+3=5", @"\d+", m => (int.Parse(m.Value) * 2).ToString());
// 结果: "4+6=10"

// 字符串分割
string[] parts = Regex.Split("苹果,香蕉,橙子", @",");
// 结果: ["苹果", "香蕉", "橙子"]
```

### 常见模式

以下是常用正则表达式模式：

```csharp
// 邮箱
@"^[\w.-]+@[\w.-]+\.\w+$"

// 中国大陆手机号
@"^1[3-9]\d{9}$"

// URL
@"^https?://[\w.-]+(/\S*)?$"

// IP 地址
@"^(\d{1,3}\.){3}\d{1,3}$"

// 数字（整数或小数）
@"\d+\.?\d*"

// 中文
@"[\u4e00-\u9fa5]+"

// 强密码（至少6位，包含数字和字母）
@"^(?=.*[A-Za-z])(?=.*\d).{6,}$"
```

### 常用 Regex 选项

| 选项 | 说明 |
|------|------|
| `IgnoreCase` | 忽略大小写 |
| `Multiline` | 多行模式，`^` 和 `$` 匹配每行 |
| `Singleline` | 单行模式，`.` 匹配换行符 |
| `IgnorePatternWhitespace` | 忽略模式中的空白和注释 |
| `ExplicitCapture` | 只捕获命名分组 |

## 关键代码详解

### Program.cs 核心结构

```csharp
static void Main(string[] args)
{
    // 按功能模块调用演示方法
    DemoBasicRegex();      // Regex 类
    DemoMatch();           // 单个匹配
    DemoMatches();         // 多个匹配
    DemoGroups();          // 分组
    DemoNamedGroups();     // 命名分组
    DemoReplace();         // 替换
    DemoCommonPatterns();  // 常见模式
}
```

每个演示方法都是独立的，通过控制台输出展示结果，便于理解和学习。

### 分组提取示例

```csharp
// 日期分组提取
Regex dateRegex = new Regex(@"(\d{4})-(\d{2})-(\d{2})");
Match match = dateRegex.Match("2024-03-15");

// Groups[0] 是完整匹配
// Groups[1] 是第一个 () 捕获
// Groups[2] 是第二个 () 捕获
// Groups[3] 是第三个 () 捕获
```

### 替换示例

```csharp
// 手机号脱敏：使用分组引用
Regex.Replace("13812345678", @"(\d{3})(\d{4})(\d{4})", "$1****$3")
// 结果: "138****5678"

// 计算替换：使用 MatchEvaluator
Regex.Replace("2+3=5", @"\d+", m => (int.Parse(m.Value) * 2).ToString())
// 结果: "4+6=10"
```

## 注意事项

1. **性能**：频繁使用正则时，优先创建 `Regex` 对象并复用，避免重复编译
2. **转义**：C# 字符串中反斜杠需转义，使用 `@"..."` 可避免
3. **贪婪 vs 懒惰**：`.*` 是贪婪匹配，`.*?` 是懒惰匹配
4. **验证 vs 提取**：`IsMatch` 用于验证，`Match`/`Matches` 用于提取
5. **正则选项**：根据需求选择合适的选项，如 `IgnoreCase`、`Multiline` 等
