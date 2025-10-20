# DAS参数管理系统使用说明

## 概述

本参数管理系统为DAS（分布式声学传感）数据处理与反演项目提供了完整的参数持久化解决方案。系统支持本地SQLite数据库和云端SQL Server数据库，可以管理以下四类参数：

1. **实验参数** (ExperimentalParameter) - DAS数据采集实验的相关参数
2. **绘图参数** (PlottingParameter) - 数据可视化的绘图配置
3. **反演参数** (InversionParameter) - 反演算法的配置参数
4. **配置参数** (ConfigurationParameter) - 软件配置信息

## 系统架构

```
┌─────────────────────────────────────────┐
│          ServiceLocator                 │
│  (依赖注入容器和服务访问入口)              │
└─────────────────────────────────────────┘
              │
              ├── IExperimentalParameterService
              ├── IPlottingParameterService
              ├── IInversionParameterService
              └── IConfigurationParameterService
                            │
              ┌─────────────┴─────────────┐
              │   IRepository<TEntity>     │
              │   (通用仓储接口)             │
              └─────────────┬─────────────┘
                            │
              ┌─────────────┴─────────────┐
              │     DasDbContext          │
              │  (Entity Framework Core)   │
              └─────────────┬─────────────┘
                            │
              ┌─────────────┴─────────────┐
              │    SQLite / SQL Server    │
              │       (数据库)             │
              └───────────────────────────┘
```

## 快速开始

### 1. 初始化服务

```csharp
using DAS.Library.Services;

// 创建服务定位器（会自动初始化数据库）
var serviceLocator = new ServiceLocator();

// 获取各类参数服务
var expService = serviceLocator.ExperimentalParameterService;
var plotService = serviceLocator.PlottingParameterService;
var invService = serviceLocator.InversionParameterService;
var confService = serviceLocator.ConfigurationParameterService;
```

### 2. 实验参数管理示例

```csharp
using DAS.Library.Models;

// 创建实验参数
var experimentalParam = new ExperimentalParameter
{
    Name = "高频采样实验",
    Category = "基础实验",
    SamplingFrequency = 10000.0,      // 采样频率 10kHz
    ChannelCount = 1000,               // 1000个通道
    SamplePoints = 50000,              // 50000采样点
    FiberLength = 10000.0,             // 光纤长度 10km
    SpatialResolution = 10.0,          // 空间分辨率 10m
    PulseWidth = 100.0,                // 脉冲宽度 100ns
    Gain = 20.0,                       // 增益 20dB
    Temperature = 25.0,                // 温度 25°C
    Description = "用于高频振动监测的实验配置"
};

// 保存到数据库
var created = await expService.CreateAsync(experimentalParam);
Console.WriteLine($"创建成功，ID: {created.Id}");

// 查询实验参数
var retrieved = await expService.GetByIdAsync(created.Id);
var byName = await expService.GetByNameAsync("高频采样实验");
var byCategory = await expService.GetByCategoryAsync("基础实验");
var allActive = await expService.GetActiveAsync();

// 更新实验参数
retrieved.SamplingFrequency = 20000.0;
retrieved.Description = "已升级为20kHz采样";
await expService.UpdateAsync(retrieved);

// 删除实验参数
await expService.DeleteAsync(created.Id);
```

### 3. 绘图参数管理示例

```csharp
// 创建绘图配置
var plottingParam = new PlottingParameter
{
    Name = "时域图标准配置",
    Category = "时域分析",
    ChartType = "折线图",
    Title = "DAS时域波形",
    XAxisLabel = "时间 (秒)",
    YAxisLabel = "振幅",
    XAxisMin = 0,
    XAxisMax = 10,
    YAxisMin = -1,
    YAxisMax = 1,
    ColorMap = "viridis",
    LineColor = "#0066CC",
    LineWidth = 1.5,
    Width = 1920,
    Height = 1080,
    Dpi = 300,
    ShowGrid = true,
    ShowLegend = true,
    FontSize = 12,
    BackgroundColor = "#FFFFFF"
};

await plotService.CreateAsync(plottingParam);

// 按图表类型查询
var lineCharts = await plotService.GetByChartTypeAsync("折线图");
```

### 4. 反演参数管理示例

```csharp
// 创建反演配置
var inversionParam = new InversionParameter
{
    Name = "速度模型反演配置",
    Category = "速度反演",
    AlgorithmType = "最小二乘法",
    MaxIterations = 100,
    Tolerance = 1e-6,
    LearningRate = 0.01,
    RegularizationParameter = 0.001,
    RegularizationType = "L2",
    VelocityLowerBound = 1500.0,    // 速度下界 1500 m/s
    VelocityUpperBound = 6000.0,    // 速度上界 6000 m/s
    GridSizeX = 100,
    GridSizeY = 100,
    GridSizeZ = 50,
    SmoothingFactor = 0.1,
    FrequencyMin = 10.0,            // 频率范围 10-100 Hz
    FrequencyMax = 100.0,
    TimeWindow = 1.0,
    UseParallelComputing = true,
    ThreadCount = 8,
    SaveIntermediateResults = true,
    OutputPath = @"D:\DAS_Results\Inversion"
};

await invService.CreateAsync(inversionParam);

// 按算法类型查询
var leastSquares = await invService.GetByAlgorithmTypeAsync("最小二乘法");
```

### 5. 配置参数管理示例

```csharp
// 获取配置值
var dbType = await confService.GetValueAsync("Database.Type");
var theme = await confService.GetValueAsync("UI.Theme");
var maxThreads = await confService.GetValueAsync("Processing.MaxThreads");

// 设置配置值
await confService.SetValueAsync("UI.Theme", "Dark");
await confService.SetValueAsync("Processing.MaxThreads", "16");

// 创建自定义配置
var customConfig = new ConfigurationParameter
{
    Key = "Export.DefaultFormat",
    Value = "CSV",
    Category = "数据导出",
    DataType = "String",
    DefaultValue = "CSV",
    Description = "默认导出格式",
    IsEditable = true,
    RequiresRestart = false,
    AllowedValues = "[\"CSV\", \"Excel\", \"HDF5\"]",
    SortOrder = 1
};

await confService.CreateAsync(customConfig);

// 按类别查询配置
var dbConfigs = await confService.GetByCategoryAsync("数据库");
var editableConfigs = await confService.GetEditableAsync();
```

## 数据模型详解

### ExperimentalParameter (实验参数)

| 字段 | 类型 | 说明 |
|------|------|------|
| Id | int | 主键 |
| Name | string | 参数名称（必填） |
| Category | string | 参数类别 |
| SamplingFrequency | double? | 采样频率 (Hz) |
| ChannelCount | int? | 通道数量 |
| SamplePoints | int? | 采样点数 |
| FiberLength | double? | 光纤长度 (米) |
| SpatialResolution | double? | 空间分辨率 (米) |
| PulseWidth | double? | 脉冲宽度 (纳秒) |
| Gain | double? | 增益值 |
| Temperature | double? | 温度 (°C) |
| Description | string | 描述信息 |
| AdditionalParameters | string | JSON格式的扩展参数 |
| CreatedAt | DateTime | 创建时间 |
| UpdatedAt | DateTime? | 更新时间 |
| IsActive | bool | 是否启用 |

### PlottingParameter (绘图参数)

| 字段 | 类型 | 说明 |
|------|------|------|
| Id | int | 主键 |
| Name | string | 配置名称（必填） |
| Category | string | 类别（如"时域图"、"频域图"） |
| ChartType | string | 图表类型 |
| Title | string | 图表标题 |
| XAxisLabel / YAxisLabel | string | 坐标轴标签 |
| XAxisMin / XAxisMax | double? | X轴范围 |
| YAxisMin / YAxisMax | double? | Y轴范围 |
| ColorMap | string | 颜色映射方案 |
| LineColor | string | 线条颜色（RGB格式） |
| LineWidth | double? | 线条宽度 |
| Width / Height | int? | 图表尺寸（像素） |
| Dpi | int? | 分辨率 |
| ShowGrid / ShowLegend | bool | 显示网格/图例 |
| FontSize | int? | 字体大小 |
| BackgroundColor | string | 背景色 |

### InversionParameter (反演参数)

| 字段 | 类型 | 说明 |
|------|------|------|
| Id | int | 主键 |
| Name | string | 配置名称（必填） |
| Category | string | 参数类别 |
| AlgorithmType | string | 算法类型 |
| MaxIterations | int? | 最大迭代次数 |
| Tolerance | double? | 收敛阈值 |
| LearningRate | double? | 学习率 |
| RegularizationParameter | double? | 正则化参数 |
| RegularizationType | string | 正则化类型 |
| InitialModel | string | 初始模型（JSON） |
| VelocityLowerBound / UpperBound | double? | 速度边界 |
| GridSizeX / Y / Z | int? | 网格大小 |
| SmoothingFactor | double? | 平滑因子 |
| FrequencyMin / Max | double? | 频率范围 |
| TimeWindow | double? | 时间窗口 (秒) |
| UseParallelComputing | bool | 是否并行计算 |
| ThreadCount | int? | 线程数 |
| SaveIntermediateResults | bool | 保存中间结果 |
| OutputPath | string | 输出路径 |

### ConfigurationParameter (配置参数)

| 字段 | 类型 | 说明 |
|------|------|------|
| Id | int | 主键 |
| Key | string | 配置键（唯一，必填） |
| Value | string | 配置值 |
| Category | string | 配置分组 |
| DataType | string | 数据类型 |
| DefaultValue | string | 默认值 |
| Description | string | 描述 |
| IsSensitive | bool | 是否敏感信息 |
| IsEditable | bool | 是否可编辑 |
| RequiresRestart | bool | 是否需要重启 |
| ValidationRule | string | 验证规则 |
| MinValue / MaxValue | double? | 数值范围 |
| AllowedValues | string | 可选值（JSON数组） |
| Unit | string | 单位 |
| SortOrder | int | 排序顺序 |

## 数据库配置

### 使用SQLite（默认）

系统默认使用SQLite数据库，数据库文件自动创建在：
```
%LocalAppData%\DAS_INVERSION\das_parameters.db
```

无需额外配置，开箱即用。

### 切换到SQL Server

```csharp
var servicesCollection = new ServiceCollection();

servicesCollection.AddDbContext<DasDbContext>(options =>
{
    options.UseSqlServer("Server=your_server;Database=DAS_Parameters;Trusted_Connection=True;");
});
```

## 高级特性

### 1. 扩展字段（AdditionalParameters）

所有参数模型都包含`AdditionalParameters`字段，可以存储JSON格式的自定义数据：

```csharp
var param = new ExperimentalParameter
{
    Name = "高级配置",
    AdditionalParameters = JsonSerializer.Serialize(new
    {
        CustomField1 = "value1",
        CustomField2 = 123,
        NestedObject = new { A = 1, B = 2 }
    })
};
```

### 2. 自动时间戳

所有参数在创建时自动记录`CreatedAt`，更新时自动更新`UpdatedAt`。

### 3. 软删除支持

可以通过`IsActive`字段实现软删除，而不是物理删除数据。

### 4. 数据库索引优化

系统自动为常用查询字段创建索引：
- 所有参数的`Name`和`Category`
- 绘图参数的`ChartType`
- 反演参数的`AlgorithmType`
- 配置参数的`Key`（唯一索引）

## 最佳实践

1. **参数命名规范**：使用清晰、描述性的名称
2. **类别管理**：合理使用`Category`字段进行分组
3. **版本控制**：利用`Description`字段记录参数变更历史
4. **配置验证**：在应用层验证参数的合法性
5. **备份策略**：定期备份SQLite数据库文件或导出数据

## 故障排查

### 问题：数据库初始化失败

检查`%LocalAppData%\DAS_INVERSION`目录的读写权限。

### 问题：配置参数重复Key错误

`ConfigurationParameter`的`Key`字段必须唯一，创建前先检查是否已存在。

### 问题：多线程访问冲突

使用依赖注入时，服务应注册为`Scoped`生命周期，避免并发问题。

## 测试

运行单元测试验证功能：

```bash
dotnet test D:\Users\awei\Desktop\DAS_INVERSION\DAS.UniTest\ParameterServicesTest.cs
```

所有测试应通过，确认系统正常工作。

## 技术栈

- .NET 9.0
- Entity Framework Core 9.0
- SQLite / SQL Server
- Microsoft.Extensions.DependencyInjection
- xUnit (测试框架)

## 联系与支持

如有问题或建议，请联系开发团队。
