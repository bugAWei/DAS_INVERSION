/*
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;



namespace DAS.Services;

/// <summary>
/// "dat长飞" 的DAS文件读取实现。
/// 这个类演示了如何实现IDasData接口来处理一个具体的DAS文件格式。
/// </summary>
public class DasFileFormatDat : IDasDataReader
{
    public string FilePath { get; }

    public DasFileFormatDat(string filePath)
    {
        if (!System.IO.File.Exists(filePath))
        {
            throw new FileNotFoundException("该DAS文件不存在：", filePath);
        }
        FilePath = filePath;
    }

    /// <summary>
    /// 异步读取并解析文件头。
    /// **注意：** 此实现假设文件头包含3个8字节的long型（TotalTraces, SamplesPerTrace）和1个8字节的double型（SamplingFrequency）。
    /// 您需要根据您的实际文件格式进行调整。
    /// </summary>
    public async Task<DasHeader> ReadHeaderAsync(CancellationToken cancellationToken = default)
    {
        await using var stream = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var reader = new BinaryReader(stream);

        // 假设文件头结构
        var totalTraces = reader.ReadInt32();
        var samplesPerTrace = reader.ReadInt32();
        var samplingFrequency = reader.ReadInt32();

        return new DasHeader
        {
            TotalTraces = totalTraces,
            SamplesPerTrace = samplesPerTrace,
            SamplingFrequency = samplingFrequency
        };
    }

    /// <summary>
    /// 以异步流的方式读取所有数据道。
    /// **注意：** 此实现假设在文件头之后，每个采样点都是一个4字节的浮点数。
    /// </summary>
    public async IAsyncEnumerable<DasTrace> ReadTracesAsync(IProgress<double> progress, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var header = await ReadHeaderAsync(cancellationToken);
        long totalTraces = header.TotalTraces;
        var samplesPerTrace = header.SamplesPerTrace;
        
        // 每个采样点4个字节 (float)
        var traceSizeInBytes = samplesPerTrace * 4;
        // 文件头大小：2个long + 1个double = 8 + 8 + 8 = 24字节
        long headerSizeInBytes = 24;

        await using var stream = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        stream.Seek(headerSizeInBytes, SeekOrigin.Begin);

        var buffer = new byte[traceSizeInBytes];

        for (long i = 0; i < totalTraces; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
            if (bytesRead < traceSizeInBytes)
            {
                // 文件提前结束或文件已损坏
                throw new EndOfStreamException($"Expected to read {traceSizeInBytes} bytes for trace {i}, but only found {bytesRead} bytes.");
            }

            var traceData = new float[samplesPerTrace];
            // 将字节数组高效转换为浮点数数组
            Buffer.BlockCopy(buffer, 0, traceData, 0, bytesRead);

            yield return new DasTrace(i, traceData);
            
            // 报告进度
            progress?.Report((double)(i + 1) / totalTraces * 100.0);
        }
    }
}
*/
