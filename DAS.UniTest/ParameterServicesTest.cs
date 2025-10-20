using System;
using System.Linq;
using System.Threading.Tasks;
using DAS.Library.Models;
using DAS.Library.Services;
using Xunit;

namespace DAS.UniTest
{
    /// <summary>
    /// 参数管理服务测试类
    /// </summary>
    public class ParameterServicesTest : IDisposable
    {
        private readonly ServiceLocator _serviceLocator;

        public ParameterServicesTest()
        {
            _serviceLocator = new ServiceLocator();
        }

        public void Dispose()
        {
            // 清理资源
            _serviceLocator?.DbContext?.Dispose();
        }

        #region ExperimentalParameter Tests

        [Fact]
        public async Task ExperimentalParameter_CreateAndRetrieve_Success()
        {
            // Arrange
            var service = _serviceLocator.ExperimentalParameterService;
            var parameter = new ExperimentalParameter
            {
                Name = "测试实验参数",
                Category = "基础实验",
                SamplingFrequency = 1000.0,
                ChannelCount = 100,
                SamplePoints = 5000,
                FiberLength = 10000.0,
                SpatialResolution = 10.0,
                Description = "这是一个测试实验参数"
            };

            // Act
            var created = await service.CreateAsync(parameter);
            var retrieved = await service.GetByIdAsync(created.Id);

            // Assert
            Assert.NotNull(retrieved);
            Assert.Equal("测试实验参数", retrieved.Name);
            Assert.Equal(1000.0, retrieved.SamplingFrequency);
            Assert.Equal(100, retrieved.ChannelCount);
            Assert.True(retrieved.IsActive);
        }

        [Fact]
        public async Task ExperimentalParameter_GetByName_Success()
        {
            // Arrange
            var service = _serviceLocator.ExperimentalParameterService;
            var parameter = new ExperimentalParameter
            {
                Name = "唯一实验参数名称_" + Guid.NewGuid(),
                Category = "测试类别",
                SamplingFrequency = 2000.0
            };

            // Act
            await service.CreateAsync(parameter);
            var retrieved = await service.GetByNameAsync(parameter.Name);

            // Assert
            Assert.NotNull(retrieved);
            Assert.Equal(parameter.Name, retrieved.Name);
            Assert.Equal(2000.0, retrieved.SamplingFrequency);
        }

        [Fact]
        public async Task ExperimentalParameter_GetByCategory_Success()
        {
            // Arrange
            var service = _serviceLocator.ExperimentalParameterService;
            var category = "分类测试_" + Guid.NewGuid();
            
            await service.CreateAsync(new ExperimentalParameter { Name = "参数1", Category = category });
            await service.CreateAsync(new ExperimentalParameter { Name = "参数2", Category = category });

            // Act
            var results = await service.GetByCategoryAsync(category);

            // Assert
            Assert.NotEmpty(results);
            Assert.True(results.Count() >= 2);
        }

        [Fact]
        public async Task ExperimentalParameter_Update_Success()
        {
            // Arrange
            var service = _serviceLocator.ExperimentalParameterService;
            var parameter = new ExperimentalParameter
            {
                Name = "待更新参数",
                SamplingFrequency = 1000.0
            };
            var created = await service.CreateAsync(parameter);

            // Act
            created.SamplingFrequency = 2000.0;
            created.Description = "已更新";
            await service.UpdateAsync(created);
            var updated = await service.GetByIdAsync(created.Id);

            // Assert
            Assert.NotNull(updated);
            Assert.Equal(2000.0, updated.SamplingFrequency);
            Assert.Equal("已更新", updated.Description);
            Assert.NotNull(updated.UpdatedAt);
        }

        [Fact]
        public async Task ExperimentalParameter_Delete_Success()
        {
            // Arrange
            var service = _serviceLocator.ExperimentalParameterService;
            var parameter = new ExperimentalParameter { Name = "待删除参数" };
            var created = await service.CreateAsync(parameter);

            // Act
            await service.DeleteAsync(created.Id);
            var retrieved = await service.GetByIdAsync(created.Id);

            // Assert
            Assert.Null(retrieved);
        }

        #endregion

        #region PlottingParameter Tests

        [Fact]
        public async Task PlottingParameter_CreateAndRetrieve_Success()
        {
            // Arrange
            var service = _serviceLocator.PlottingParameterService;
            var parameter = new PlottingParameter
            {
                Name = "测试绘图配置",
                Category = "时域图",
                ChartType = "折线图",
                Title = "DAS数据时域图",
                XAxisLabel = "时间(s)",
                YAxisLabel = "振幅",
                ColorMap = "jet",
                ShowGrid = true,
                ShowLegend = true,
                Width = 1920,
                Height = 1080,
                Dpi = 300
            };

            // Act
            var created = await service.CreateAsync(parameter);
            var retrieved = await service.GetByIdAsync(created.Id);

            // Assert
            Assert.NotNull(retrieved);
            Assert.Equal("测试绘图配置", retrieved.Name);
            Assert.Equal("折线图", retrieved.ChartType);
            Assert.Equal(1920, retrieved.Width);
            Assert.True(retrieved.ShowGrid);
        }

        [Fact]
        public async Task PlottingParameter_GetByChartType_Success()
        {
            // Arrange
            var service = _serviceLocator.PlottingParameterService;
            var chartType = "热力图_" + Guid.NewGuid();
            
            await service.CreateAsync(new PlottingParameter { Name = "配置1", ChartType = chartType });
            await service.CreateAsync(new PlottingParameter { Name = "配置2", ChartType = chartType });

            // Act
            var results = await service.GetByChartTypeAsync(chartType);

            // Assert
            Assert.NotEmpty(results);
            Assert.True(results.Count() >= 2);
        }

        #endregion

        #region InversionParameter Tests

        [Fact]
        public async Task InversionParameter_CreateAndRetrieve_Success()
        {
            // Arrange
            var service = _serviceLocator.InversionParameterService;
            var parameter = new InversionParameter
            {
                Name = "测试反演配置",
                Category = "速度反演",
                AlgorithmType = "最小二乘法",
                MaxIterations = 100,
                Tolerance = 1e-6,
                LearningRate = 0.01,
                RegularizationParameter = 0.001,
                RegularizationType = "L2",
                UseParallelComputing = true,
                ThreadCount = 8
            };

            // Act
            var created = await service.CreateAsync(parameter);
            var retrieved = await service.GetByIdAsync(created.Id);

            // Assert
            Assert.NotNull(retrieved);
            Assert.Equal("测试反演配置", retrieved.Name);
            Assert.Equal("最小二乘法", retrieved.AlgorithmType);
            Assert.Equal(100, retrieved.MaxIterations);
            Assert.Equal(1e-6, retrieved.Tolerance);
            Assert.True(retrieved.UseParallelComputing);
        }

        [Fact]
        public async Task InversionParameter_GetByAlgorithmType_Success()
        {
            // Arrange
            var service = _serviceLocator.InversionParameterService;
            var algorithmType = "神经网络_" + Guid.NewGuid();
            
            await service.CreateAsync(new InversionParameter { Name = "配置1", AlgorithmType = algorithmType });
            await service.CreateAsync(new InversionParameter { Name = "配置2", AlgorithmType = algorithmType });

            // Act
            var results = await service.GetByAlgorithmTypeAsync(algorithmType);

            // Assert
            Assert.NotEmpty(results);
            Assert.True(results.Count() >= 2);
        }

        #endregion

        #region ConfigurationParameter Tests

        [Fact]
        public async Task ConfigurationParameter_GetDefaultValues_Success()
        {
            // Arrange
            var service = _serviceLocator.ConfigurationParameterService;

            // Act - 获取种子数据中的默认配置
            var dbType = await service.GetValueAsync("Database.Type");
            var theme = await service.GetValueAsync("UI.Theme");
            var maxThreads = await service.GetValueAsync("Processing.MaxThreads");

            // Assert
            Assert.NotNull(dbType);
            Assert.Equal("SQLite", dbType);
            Assert.Equal("Light", theme);
            Assert.Equal("4", maxThreads);
        }

        [Fact]
        public async Task ConfigurationParameter_SetValue_Success()
        {
            // Arrange
            var service = _serviceLocator.ConfigurationParameterService;
            var key = "UI.Theme";

            // Act
            await service.SetValueAsync(key, "Dark");
            var newValue = await service.GetValueAsync(key);

            // Restore original value
            await service.SetValueAsync(key, "Light");

            // Assert
            Assert.Equal("Dark", newValue);
        }

        [Fact]
        public async Task ConfigurationParameter_CreateWithDuplicateKey_ThrowsException()
        {
            // Arrange
            var service = _serviceLocator.ConfigurationParameterService;
            var parameter = new ConfigurationParameter
            {
                Key = "Database.Type", // 这个Key已经在种子数据中存在
                Value = "TestValue"
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await service.CreateAsync(parameter)
            );
        }

        [Fact]
        public async Task ConfigurationParameter_GetByCategory_Success()
        {
            // Arrange
            var service = _serviceLocator.ConfigurationParameterService;

            // Act
            var dbConfigs = await service.GetByCategoryAsync("数据库");

            // Assert
            Assert.NotEmpty(dbConfigs);
            Assert.True(dbConfigs.Count() >= 2); // 至少有Database.Type和Database.ConnectionString
        }

        [Fact]
        public async Task ConfigurationParameter_GetEditable_Success()
        {
            // Arrange
            var service = _serviceLocator.ConfigurationParameterService;

            // Act
            var editableConfigs = await service.GetEditableAsync();

            // Assert
            Assert.NotEmpty(editableConfigs);
            Assert.All(editableConfigs, c => Assert.True(c.IsEditable));
        }

        [Fact]
        public async Task ConfigurationParameter_CreateNewConfig_Success()
        {
            // Arrange
            var service = _serviceLocator.ConfigurationParameterService;
            var newConfig = new ConfigurationParameter
            {
                Key = "Test.CustomConfig_" + Guid.NewGuid(),
                Value = "TestValue",
                Category = "测试",
                DataType = "String",
                Description = "自定义测试配置",
                IsEditable = true
            };

            // Act
            var created = await service.CreateAsync(newConfig);
            var retrieved = await service.GetByKeyAsync(created.Key);

            // Assert
            Assert.NotNull(retrieved);
            Assert.Equal(newConfig.Key, retrieved.Key);
            Assert.Equal("TestValue", retrieved.Value);
        }

        #endregion

        #region Integration Tests

        [Fact]
        public async Task AllServices_GetAll_ReturnsResults()
        {
            // 测试所有服务的GetAll方法都能正常工作
            var expParams = await _serviceLocator.ExperimentalParameterService.GetAllAsync();
            var plotParams = await _serviceLocator.PlottingParameterService.GetAllAsync();
            var invParams = await _serviceLocator.InversionParameterService.GetAllAsync();
            var confParams = await _serviceLocator.ConfigurationParameterService.GetAllAsync();

            // 配置参数至少应该包含种子数据
            Assert.NotNull(confParams);
            Assert.True(confParams.Count() >= 4);
        }

        #endregion
    }
}
