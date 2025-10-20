using DAS.Library.Helpers;
using Xunit;

namespace DAS.UniTest;

/// <summary>
/// DAS文件名解析和时间戳提取的单元测试
/// </summary>
public class DasFileNameTimeStampParseTest
{
    #region GetFileType 测试

    [Fact]
    public void GetFileType_TdmsFile_ReturnsTdms()
    {
        // Arrange
        string fileName = "HZ25-8A27H_UTC+0800_DST0_20230723_115954.819.tdms";

        // Act
        string fileType = FileHelper.GetFileType(fileName);

        // Assert
        Assert.Equal("tdms", fileType);
    }

    [Fact]
    public void GetFileType_Dat长飞File_ReturnsDat长飞()
    {
        // Arrange - 14位连续数字格式
        string fileName = "20250621072751.518.dat";

        // Act
        string fileType = FileHelper.GetFileType(fileName);

        // Assert
        Assert.Equal("dat长飞", fileType);
    }

    [Fact]
    public void GetFileType_Dat715File_ReturnsDat715()
    {
        // Arrange - 8位日期_6位时间格式
        string fileName = "DasPhase-5-5000-1-50-2450-20250706_120000.dat";

        // Act
        string fileType = FileHelper.GetFileType(fileName);

        // Assert
        Assert.Equal("dat715", fileType);
    }

    [Fact]
    public void GetFileType_UnknownFileFormat_ThrowsArgumentException()
    {
        // Arrange
        string fileName = "unknown_file.txt";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => FileHelper.GetFileType(fileName));
    }

    [Fact]
    public void GetFileType_InvalidDatFormat_ThrowsArgumentException()
    {
        // Arrange - dat文件但不匹配任何已知格式
        string fileName = "invalid_format.dat";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => FileHelper.GetFileType(fileName));
    }

    #endregion

    #region GetTimestamp 测试

    [Fact]
    public void GetTimestamp_TdmsFile_ReturnsCorrectDateTime()
    {
        // Arrange
        string fileName = "HZ25-8A27H_UTC+0800_DST0_20230723_115954.819.tdms";
        string fileType = "tdms";
        DateTime expected = new DateTime(2023, 7, 23, 11, 59, 54);

        // Act
        DateTime actual = FileHelper.GetTimestamp(fileName, fileType);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetTimestamp_Dat长飞File_ReturnsCorrectDateTime()
    {
        // Arrange
        string fileName = "20250621072751.518.dat";
        string fileType = "dat长飞";
        DateTime expected = new DateTime(2025, 6, 21, 7, 27, 51);

        // Act
        DateTime actual = FileHelper.GetTimestamp(fileName, fileType);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetTimestamp_Dat715File_ReturnsCorrectDateTime()
    {
        // Arrange
        string fileName = "DasPhase-5-5000-1-50-2450-20250706_120000.dat";
        string fileType = "dat715";
        DateTime expected = new DateTime(2025, 7, 6, 12, 0, 0);

        // Act
        DateTime actual = FileHelper.GetTimestamp(fileName, fileType);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetTimestamp_InvalidTdmsFormat_ThrowsArgumentException()
    {
        // Arrange
        string fileName = "invalid_tdms_format.tdms";
        string fileType = "tdms";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => FileHelper.GetTimestamp(fileName, fileType));
    }

    [Fact]
    public void GetTimestamp_InvalidDat长飞Format_ThrowsArgumentException()
    {
        // Arrange
        string fileName = "invalid.dat";
        string fileType = "dat长飞";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => FileHelper.GetTimestamp(fileName, fileType));
    }

    [Fact]
    public void GetTimestamp_InvalidDat715Format_ThrowsArgumentException()
    {
        // Arrange
        string fileName = "invalid_format.dat";
        string fileType = "dat715";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => FileHelper.GetTimestamp(fileName, fileType));
    }

    [Fact]
    public void GetTimestamp_UnknownFileType_ThrowsArgumentException()
    {
        // Arrange
        string fileName = "somefile.dat";
        string fileType = "unknown";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => FileHelper.GetTimestamp(fileName, fileType));
    }

    #endregion

    #region 集成测试 - GetFileType + GetTimestamp

    [Theory]
    [InlineData("HZ25-8A27H_UTC+0800_DST0_20230723_115954.819.tdms", "tdms", 2023, 7, 23, 11, 59, 54)]
    [InlineData("20250621072751.518.dat", "dat长飞", 2025, 6, 21, 7, 27, 51)]
    [InlineData("DasPhase-5-5000-1-50-2450-20250706_120000.dat", "dat715", 2025, 7, 6, 12, 0, 0)]
    public void IntegrationTest_GetFileTypeAndTimestamp_Success(
        string fileName, 
        string expectedType, 
        int year, int month, int day, 
        int hour, int minute, int second)
    {
        // Act
        string fileType = FileHelper.GetFileType(fileName);
        DateTime timestamp = FileHelper.GetTimestamp(fileName, fileType);

        // Assert
        Assert.Equal(expectedType, fileType);
        Assert.Equal(new DateTime(year, month, day, hour, minute, second), timestamp);
    }

    [Fact]
    public void IntegrationTest_TdmsFile_CompleteWorkflow()
    {
        // Arrange
        string fileName = "HZ25-8A27H_UTC+0800_DST0_20230723_115954.819.tdms";

        // Act
        string fileType = FileHelper.GetFileType(fileName);
        DateTime timeStamp = FileHelper.GetTimestamp(fileName, fileType);

        // Assert
        Assert.Equal("tdms", fileType);
        Assert.Equal(2023, timeStamp.Year);
        Assert.Equal(7, timeStamp.Month);
        Assert.Equal(23, timeStamp.Day);
        Assert.Equal(11, timeStamp.Hour);
        Assert.Equal(59, timeStamp.Minute);
        Assert.Equal(54, timeStamp.Second);
    }

    [Fact]
    public void IntegrationTest_Dat长飞File_CompleteWorkflow()
    {
        // Arrange
        string fileName = "20250621072751.518.dat";

        // Act
        string fileType = FileHelper.GetFileType(fileName);
        DateTime timeStamp = FileHelper.GetTimestamp(fileName, fileType);

        // Assert
        Assert.Equal("dat长飞", fileType);
        Assert.Equal(2025, timeStamp.Year);
        Assert.Equal(6, timeStamp.Month);
        Assert.Equal(21, timeStamp.Day);
        Assert.Equal(7, timeStamp.Hour);
        Assert.Equal(27, timeStamp.Minute);
        Assert.Equal(51, timeStamp.Second);
    }

    [Fact]
    public void IntegrationTest_Dat715File_CompleteWorkflow()
    {
        // Arrange
        string fileName = "DasPhase-5-5000-1-50-2450-20250706_120000.dat";

        // Act
        string fileType = FileHelper.GetFileType(fileName);
        DateTime timeStamp = FileHelper.GetTimestamp(fileName, fileType);

        // Assert
        Assert.Equal("dat715", fileType);
        Assert.Equal(2025, timeStamp.Year);
        Assert.Equal(7, timeStamp.Month);
        Assert.Equal(6, timeStamp.Day);
        Assert.Equal(12, timeStamp.Hour);
        Assert.Equal(0, timeStamp.Minute);
        Assert.Equal(0, timeStamp.Second);
    }

    #endregion

    #region 边界测试

    [Fact]
    public void GetTimestamp_TdmsFile_MidnightTime_Success()
    {
        // Arrange
        string fileName = "HZ25-8A27H_UTC+0800_DST0_20230101_000000.000.tdms";
        string fileType = "tdms";
        DateTime expected = new DateTime(2023, 1, 1, 0, 0, 0);

        // Act
        DateTime actual = FileHelper.GetTimestamp(fileName, fileType);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetTimestamp_Dat长飞File_LastSecondOfDay_Success()
    {
        // Arrange
        string fileName = "20231231235959.999.dat";
        string fileType = "dat长飞";
        DateTime expected = new DateTime(2023, 12, 31, 23, 59, 59);

        // Act
        DateTime actual = FileHelper.GetTimestamp(fileName, fileType);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetTimestamp_Dat715File_LeapYear_Success()
    {
        // Arrange - 闰年2月29日
        string fileName = "Prefix-20240229_120000.dat";
        string fileType = "dat715";
        DateTime expected = new DateTime(2024, 2, 29, 12, 0, 0);

        // Act
        DateTime actual = FileHelper.GetTimestamp(fileName, fileType);

        // Assert
        Assert.Equal(expected, actual);
    }

    #endregion
}