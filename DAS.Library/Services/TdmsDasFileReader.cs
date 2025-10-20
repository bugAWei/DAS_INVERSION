
using System.Globalization;
using System.Runtime.CompilerServices;
using NationalInstruments.Tdms;

namespace DAS.Library.Services
{
   
/// <summary>
/// "Tdms" 的DAS文件读取实现。
/// </summary>
public class TdmsDasFileReader : IDasDataReader
{
    // --- tdms中DAS的数据属性名称 ---
    private const string GroupName = "Measurement"; // TDMS中的组名
    private const string SamplingFrequencyPropertyName = "SamplingFrequency[Hz]";
    private const string FiberStartPointPropertyName = "Start Distance (m)"; 
    private const string FiberEndPointPropertyName = "Stop Distance (m)";     
    private const string TimeStampPropertyName = "ISO8601 Timestamp";         

    public string FilePath { get; }

    public TdmsDasFileReader(string filePath)
    {
        if (!System.IO.File.Exists(filePath))
        {
            throw new FileNotFoundException("该DAS文件不存在：", filePath);
        }

        FilePath = filePath;
    }
    
    
    public Task<DasRecord> GetDataAsync(IProgress<double> progress, CancellationToken cancellationToken = default)
    {
        var tdmsFile = new NationalInstruments.Tdms.File(FilePath);
        
        try
        {
            tdmsFile.Open();

            var samplingFrequency = GetProperty<int>(tdmsFile.Properties, SamplingFrequencyPropertyName);
            
            // 时间戳需要解释成UTC时间戳
            var startTimeStamp = DateTimeOffset.Parse(GetProperty<string>(tdmsFile.Properties, TimeStampPropertyName), CultureInfo.InvariantCulture).UtcDateTime;
            var fiberStartPoint = GetProperty<float>(tdmsFile.Properties, FiberStartPointPropertyName);
            var fiberEndPoint = GetProperty<float>(tdmsFile.Properties, FiberEndPointPropertyName);
            var fileName = Path.GetFileName(FilePath);

            if (!tdmsFile.Groups.ContainsKey(GroupName))
            {
                throw new KeyNotFoundException($"TDMS文件中未找到指定的组: '{GroupName}'");
            }
            var group = tdmsFile.Groups[GroupName];
            var totalTraces = group.Channels.Count;

            if (totalTraces == 0 || !group.Channels.ContainsKey("0"))
            {
                throw new InvalidDataException($"组 '{GroupName}' 中没有通道或找不到起始通道 '0'。");
            }
            var samplesPerTrace = (int)group.Channels["0"].DataCount;

            var tdmsRecord = new DasRecord(
                fileName, totalTraces, samplesPerTrace, samplingFrequency,
                startTimeStamp, fiberStartPoint, fiberEndPoint);

            tdmsRecord.Data = StreamTracesAsync(tdmsFile, group, totalTraces, progress, cancellationToken);

            return Task.FromResult(tdmsRecord);
        }
        catch
        {
            tdmsFile.Dispose();
            throw;
        }
    }

    private async IAsyncEnumerable<IEnumerable<float[]>> StreamTracesAsync(
        NationalInstruments.Tdms.File tdmsFile,
        Group group,
        int totalTraces,
        IProgress<double> progress,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        try
        {
            const int chunkSize = 100;
            var chunk = new List<float[]>(chunkSize);

            for (int i = 0; i < totalTraces; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var channelName = i.ToString();
                
                // 将 Task.Run 仅用于包装阻塞的 I/O 调用，而不是整个循环。
                var channelDataDouble = await Task.Run(
                    () => group.Channels[channelName].GetData<double>(), 
                    cancellationToken);
                
                var channelDataFloat = channelDataDouble.Select(x => (float)x).ToArray();   
                chunk.Add(channelDataFloat);

                if (chunk.Count == chunkSize || i == totalTraces - 1)
                {

                    yield return chunk.ToList();
                    chunk.Clear();
                }
                progress?.Report((double)(i + 1) / totalTraces);
            }
        }
        finally
        {
            tdmsFile.Dispose();
        }
    }


    /// <summary>
    /// 一个辅助方法，用于从属性字典中安全地获取并转换值。
    /// </summary>
    private T GetProperty<T>(IDictionary<string, object> properties, string key, T defaultValue = default)
    {
        if (properties.TryGetValue(key, out var value))
        {
            try
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch (InvalidCastException)
            {
                // 如果类型转换失败，可以记录一个警告，然后返回默认值
                return defaultValue;
            }
        }
        return defaultValue;
    }
}
 
}
