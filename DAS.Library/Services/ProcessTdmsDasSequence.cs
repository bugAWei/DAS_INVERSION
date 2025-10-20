using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace DAS.Library.Services
{
    /// <summary>
    /// 负责处理一系列连续的DAS TDMS文件。
    /// 它将多个文件的数据流拼接成一个单一的、连续的流。
    /// </summary>
    public class DasFileSequenceReader
    {
        private readonly IReadOnlyList<string> _filePaths;

        /// <summary>
        /// 构造函数，接收一个已排序的文件路径列表。
        /// </summary>
        /// <param name="filePaths">确保文件路径已经按照生成时间正确排序。</param>
        public DasFileSequenceReader(IEnumerable<string> filePaths)
        {
            if (filePaths == null || !filePaths.Any())
            {
                throw new ArgumentException("文件路径列表不能为空。", nameof(filePaths));
            }
            _filePaths = filePaths.ToList();
        }

        /// <summary>
        /// 从文件序列中异步获取数据。
        /// 它会读取第一个文件作为元数据模板，并验证后续文件是否兼容，
        /// 然后将所有文件的数据流拼接起来。
        /// </summary>
        public async Task<DasRecord> GetDataAsync(IProgress<double> progress, CancellationToken cancellationToken = default)
        {
            // 1. 使用第一个文件来获取基准元数据
            var firstFileReader = new TdmsDasFileReader(_filePaths[0]);
            // 注意：这里为第一个文件创建一个独立的进度报告器，因为它只占总进度的一部分
            var firstFileProgress = new Progress<double>(p => progress?.Report(p / _filePaths.Count));
            var sequenceRecord = await firstFileReader.GetDataAsync(firstFileProgress, cancellationToken);

            // 2. 准备拼接数据流
            // 将第一个文件的数据流作为起点
            var allDataStreams = new List<IAsyncEnumerable<IEnumerable<float[]>>> { sequenceRecord.Data };

            // 3. 循环处理剩余的文件
            for (int i = 1; i < _filePaths.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var currentFilePath = _filePaths[i];
                var reader = new TdmsDasFileReader(currentFilePath);

                // 为每个后续文件创建进度报告器
                int fileIndex = i; // 捕获循环变量
                var chunkProgress = new Progress<double>(p =>
                {
                    // 计算总进度：(已完成的文件数 + 当前文件的进度) / 文件总数
                    double totalProgress = (double)(fileIndex + p) / _filePaths.Count;
                    progress?.Report(totalProgress);
                });

                var nextRecord = await reader.GetDataAsync(chunkProgress, cancellationToken);

                // 4. 验证元数据一致性
                ValidateMetadataConsistency(sequenceRecord, nextRecord);

                // 将后续文件的数据流添加到列表中
                allDataStreams.Add(nextRecord.Data);
            }

            // 5. 将所有数据流拼接成一个
            sequenceRecord.Data = ConcatenateStreams(allDataStreams);

            // 6. (可选) 更新DasRecord以反映整个序列
            // 例如，可以计算总道数等，但这可能会使模型复杂化。
            // 目前，我们保留第一个文件的元数据，但提供了所有文件的数据。
            // 文件名可以更新为序列的描述。
            // sequenceRecord.FileName = $"Sequence of {_filePaths.Count} files starting with {Path.GetFileName(_filePaths[0])}";

            return sequenceRecord;
        }

        /// <summary>
        /// 验证后续文件的元数据是否与序列的第一个文件兼容。
        /// </summary>
        private void ValidateMetadataConsistency(DasRecord firstRecord, DasRecord nextRecord)
        {
            if (firstRecord.SamplingFrequency != nextRecord.SamplingFrequency ||
                firstRecord.SamplesPerTraceNum != nextRecord.SamplesPerTraceNum ||
                firstRecord.FiberStartPoint != nextRecord.FiberStartPoint ||
                firstRecord.FiberEndPoint != nextRecord.FiberEndPoint)
            {
                throw new InvalidDataException(
                    $"文件 '{nextRecord.FileName}' 的元数据与序列中的第一个文件不匹配。");
            }
            // 可根据需要添加更多验证...
        }

        /// <summary>
        /// 辅助方法，用于将多个异步流拼接成一个。
        /// </summary>
        private async IAsyncEnumerable<IEnumerable<float[]>> ConcatenateStreams(
            IEnumerable<IAsyncEnumerable<IEnumerable<float[]>>> streams,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            foreach (var stream in streams)
            {
                await foreach (var item in stream.WithCancellation(cancellationToken))
                {
                    yield return item;
                }
            }
        }
    }
}