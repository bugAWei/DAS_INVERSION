// 引入 xUnit 和其他必要的命名空间

using System.Globalization;
using DAS.Library.Services; // 确保引用了包含 TdmsDasFileReader 的项目

namespace DAS.UniTest;

public class TdmsDasFileReaderTests
{
    // 定义测试文件的相对路径
    private const string TestFileRelativePath = @"D:\Users\awei\Desktop\DAS_INVERSION\DAS.UniTest\TdmsTestFileDic\HZ25-8A27H_UTC+0800_DST0_20230723_115954.819.tdms";
    
    // 存储测试文件的完整路径和期望的结果
    private readonly string _testFilePath;
    private readonly DasRecord _expectedDasRecord;

    public TdmsDasFileReaderTests()
    {
        // --- 1. 确定测试文件的完整路径 ---
        _testFilePath = TestFileRelativePath;

        if (!File.Exists(_testFilePath))
        {
            // 如果文件不存在，则抛出异常，使测试失败并给出明确提示
            throw new FileNotFoundException($"测试文件未找到，请检查路径并确保文件已设置为“复制到输出目录”。路径: {_testFilePath}");
        }

        // --- 2. 定义文件的预期元数据 ---

        var expectedFileName = Path.GetFileName(TestFileRelativePath);
        var expectedTotalTraces = 2304;            
        var expectedSamplesPerTrace = 75000;        
        var expectedSamplingFrequency = 5000;        
        var expectedStartTimeStamp =DateTimeOffset.Parse("2023-07-23T11:59:54.819+08:00" ,CultureInfo.InvariantCulture).UtcDateTime; 
        double expectedFiberStart = -264.12564086914062;             
        double expectedFiberEnd = 4438.380859375;            

        // 实例化期望得到的 DasRecord 对象，用于后续的断言比较
        _expectedDasRecord = new DasRecord(
            fileName: expectedFileName,
            totalTraces: expectedTotalTraces,
            samplesPerTraceNum: expectedSamplesPerTrace,
            samplingFrequency: expectedSamplingFrequency,
            startTimeStamp: expectedStartTimeStamp,
            fiberStartPoint: expectedFiberStart,
            fiberEndPoint: expectedFiberEnd
        );
    }

    // [TestMethod] 变为 [Fact]
    [Fact]
    public void Constructor_WithNonExistentFile_ShouldThrowFileNotFoundException()
    {
        // Arrange
        var nonExistentFilePath = "C:\\path\\that\\does\\not\\exist\\fakefile.tdms";

        // Act & Assert
        // Assert.ThrowsException 变为 Assert.Throws
        Assert.Throws<FileNotFoundException>(() =>
        {
            new TdmsDasFileReader(nonExistentFilePath);
        });
    }

    // [TestMethod] 变为 [Fact]
    [Fact]
    public async Task GetDataAsync_FromSpecificTdmsFile_ReturnsCorrectMetadata()
    {
        // Arrange: 构造函数已经为我们准备好了文件路径和期望值
        var dasFileReader = new TdmsDasFileReader(_testFilePath);
        var progress = new Progress<double>();

        // Act
        var actualDasRecord = await dasFileReader.GetDataAsync(progress);

        // Assert: 验证返回的对象2
        // Assert.IsNotNull 变为 Assert.NotNull
        Assert.NotNull(actualDasRecord);
        
        // Assert.AreEqual(expected, actual) 变为 Assert.Equal(expected, actual)
        Assert.Equal(_expectedDasRecord.FileName, actualDasRecord.FileName);
        Assert.Equal(_expectedDasRecord.TotalTraces, actualDasRecord.TotalTraces);
        Assert.Equal(_expectedDasRecord.SamplesPerTraceNum, actualDasRecord.SamplesPerTraceNum);
        Assert.Equal(_expectedDasRecord.SamplingFrequency, actualDasRecord.SamplingFrequency);
        Assert.Equal(_expectedDasRecord.StartTimeStamp, actualDasRecord.StartTimeStamp);
        Assert.Equal(_expectedDasRecord.FiberStartPoint, actualDasRecord.FiberStartPoint);
        Assert.Equal(_expectedDasRecord.FiberEndPoint, actualDasRecord.FiberEndPoint);
        
        // Assert.IsNull 变为 Assert.Null
        Assert.NotNull(actualDasRecord.Data);
    }
}