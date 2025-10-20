using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DAS.Library.Models;

namespace DAS.Library.Services
{
    /// <summary>
    /// 实验参数服务接口
    /// </summary>
    public interface IExperimentalParameterService
    {
        /// <summary>
        /// 根据ID获取实验参数
        /// </summary>
        Task<ExperimentalParameter?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取所有实验参数
        /// </summary>
        Task<IEnumerable<ExperimentalParameter>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据名称获取实验参数
        /// </summary>
        Task<ExperimentalParameter?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据类别获取实验参数
        /// </summary>
        Task<IEnumerable<ExperimentalParameter>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取所有启用的实验参数
        /// </summary>
        Task<IEnumerable<ExperimentalParameter>> GetActiveAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 创建实验参数
        /// </summary>
        Task<ExperimentalParameter> CreateAsync(ExperimentalParameter parameter, CancellationToken cancellationToken = default);

        /// <summary>
        /// 更新实验参数
        /// </summary>
        Task UpdateAsync(ExperimentalParameter parameter, CancellationToken cancellationToken = default);

        /// <summary>
        /// 删除实验参数
        /// </summary>
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// 绘图参数服务接口
    /// </summary>
    public interface IPlottingParameterService
    {
        /// <summary>
        /// 根据ID获取绘图参数
        /// </summary>
        Task<PlottingParameter?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取所有绘图参数
        /// </summary>
        Task<IEnumerable<PlottingParameter>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据名称获取绘图参数
        /// </summary>
        Task<PlottingParameter?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据类别获取绘图参数
        /// </summary>
        Task<IEnumerable<PlottingParameter>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据图表类型获取绘图参数
        /// </summary>
        Task<IEnumerable<PlottingParameter>> GetByChartTypeAsync(string chartType, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取所有启用的绘图参数
        /// </summary>
        Task<IEnumerable<PlottingParameter>> GetActiveAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 创建绘图参数
        /// </summary>
        Task<PlottingParameter> CreateAsync(PlottingParameter parameter, CancellationToken cancellationToken = default);

        /// <summary>
        /// 更新绘图参数
        /// </summary>
        Task UpdateAsync(PlottingParameter parameter, CancellationToken cancellationToken = default);

        /// <summary>
        /// 删除绘图参数
        /// </summary>
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// 反演参数服务接口
    /// </summary>
    public interface IInversionParameterService
    {
        /// <summary>
        /// 根据ID获取反演参数
        /// </summary>
        Task<InversionParameter?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取所有反演参数
        /// </summary>
        Task<IEnumerable<InversionParameter>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据名称获取反演参数
        /// </summary>
        Task<InversionParameter?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据类别获取反演参数
        /// </summary>
        Task<IEnumerable<InversionParameter>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据算法类型获取反演参数
        /// </summary>
        Task<IEnumerable<InversionParameter>> GetByAlgorithmTypeAsync(string algorithmType, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取所有启用的反演参数
        /// </summary>
        Task<IEnumerable<InversionParameter>> GetActiveAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 创建反演参数
        /// </summary>
        Task<InversionParameter> CreateAsync(InversionParameter parameter, CancellationToken cancellationToken = default);

        /// <summary>
        /// 更新反演参数
        /// </summary>
        Task UpdateAsync(InversionParameter parameter, CancellationToken cancellationToken = default);

        /// <summary>
        /// 删除反演参数
        /// </summary>
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// 配置参数服务接口
    /// </summary>
    public interface IConfigurationParameterService
    {
        /// <summary>
        /// 根据ID获取配置参数
        /// </summary>
        Task<ConfigurationParameter?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取所有配置参数
        /// </summary>
        Task<IEnumerable<ConfigurationParameter>> GetAllAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据键名获取配置参数
        /// </summary>
        Task<ConfigurationParameter?> GetByKeyAsync(string key, CancellationToken cancellationToken = default);

        /// <summary>
        /// 根据类别获取配置参数
        /// </summary>
        Task<IEnumerable<ConfigurationParameter>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取配置值（根据键名）
        /// </summary>
        Task<string?> GetValueAsync(string key, CancellationToken cancellationToken = default);

        /// <summary>
        /// 设置配置值（根据键名）
        /// </summary>
        Task SetValueAsync(string key, string value, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取所有启用的配置参数
        /// </summary>
        Task<IEnumerable<ConfigurationParameter>> GetActiveAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取所有可编辑的配置参数
        /// </summary>
        Task<IEnumerable<ConfigurationParameter>> GetEditableAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// 创建配置参数
        /// </summary>
        Task<ConfigurationParameter> CreateAsync(ConfigurationParameter parameter, CancellationToken cancellationToken = default);

        /// <summary>
        /// 更新配置参数
        /// </summary>
        Task UpdateAsync(ConfigurationParameter parameter, CancellationToken cancellationToken = default);

        /// <summary>
        /// 删除配置参数
        /// </summary>
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
