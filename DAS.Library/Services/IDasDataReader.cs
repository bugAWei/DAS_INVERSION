using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DAS.Library.Services
{
/// <summary>
/// 定义了从DAS（分布式声学传感）tdms文件源读取数据的通用接口。
/// 此接口设计用于处理数据集，支持异步流式读取。
/// </summary>
public interface IDasDataReader
{
    /// <summary>
    /// 获取文件的完整路径。
    /// </summary>
    string FilePath { get; }

    /// <summary>
    /// 以异步流的方式读取文件中的所有数据道（Traces）。
    /// 使用 IAsyncEnumerable 可以让调用方使用 await foreach 循环处理数据，而无需将整个文件加载到内存。
    /// </summary>
    /// <param name="progress">用于报告读取进度的对象（例如，报告已读取的百分比）。</param>
    /// <param name="cancellationToken">用于取消操作的令牌。</param>
    /// <returns>一个可以异步枚举的 <see cref="DasTrace"/> 序列。</returns>
    Task<DasRecord> GetDataAsync(IProgress<double> progress, CancellationToken cancellationToken = default);
}

/// <summary>
/// 存储DAS文件的文件头信息。
/// </summary>
public class DasRecord
{
    /// <summary>
    /// tdms文件名
    /// </summary>
    public readonly string? FileName;

    /// <summary>
    /// 总通道数。
    /// </summary>
    public readonly int TotalTraces;

    /// <summary>
    /// 每通道的采样点数。
    /// </summary>
    public readonly int SamplesPerTraceNum;

    /// <summary>
    /// 采样频率 (Hz)。
    /// </summary>
    public readonly int SamplingFrequency;

    /// <summary>
    /// 起始时间戳
    /// </summary>
    public  DateTime StartTimeStamp;

    /// <summary>
    /// 光纤起点
    /// </summary>
    public readonly double FiberStartPoint;

    /// <summary>
    /// 光纤终点
    /// </summary>
    public readonly double FiberEndPoint;

    /// <summary>
    /// tdms文件的DAS数据
    /// </summary>
    public IAsyncEnumerable<IEnumerable<float[]>> Data;

    // 构造函数：用于初始化所有 readonly 字段
    public DasRecord(string? fileName, int totalTraces,int samplesPerTraceNum, int samplingFrequency, DateTime startTimeStamp, double fiberStartPoint, double fiberEndPoint)
    {
        FileName = fileName;
        TotalTraces = totalTraces;
        SamplesPerTraceNum = samplesPerTraceNum;
        SamplingFrequency = samplingFrequency;
        StartTimeStamp = startTimeStamp;
        FiberStartPoint = fiberStartPoint;
        FiberEndPoint = fiberEndPoint;
    }
}


}



