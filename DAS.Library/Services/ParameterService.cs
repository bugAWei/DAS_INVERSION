using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DAS.Library.Models;

namespace DAS.Library.Services
{
    /// <summary>
    /// 实验参数服务实现
    /// </summary>
    public class ExperimentalParameterService : IExperimentalParameterService
    {
        private readonly IRepository<ExperimentalParameter> _repository;

        public ExperimentalParameterService(IRepository<ExperimentalParameter> repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<ExperimentalParameter?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _repository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<ExperimentalParameter>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _repository.GetAllAsync(cancellationToken);
        }

        public async Task<ExperimentalParameter?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _repository.FirstOrDefaultAsync(p => p.Name == name, cancellationToken);
        }

        public async Task<IEnumerable<ExperimentalParameter>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default)
        {
            return await _repository.FindAsync(p => p.Category == category, cancellationToken);
        }

        public async Task<IEnumerable<ExperimentalParameter>> GetActiveAsync(CancellationToken cancellationToken = default)
        {
            return await _repository.FindAsync(p => p.IsActive, cancellationToken);
        }

        public async Task<ExperimentalParameter> CreateAsync(ExperimentalParameter parameter, CancellationToken cancellationToken = default)
        {
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));

            parameter.CreatedAt = DateTime.UtcNow;
            return await _repository.AddAsync(parameter, cancellationToken);
        }

        public async Task UpdateAsync(ExperimentalParameter parameter, CancellationToken cancellationToken = default)
        {
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));

            parameter.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(parameter, cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await _repository.DeleteByIdAsync(id, cancellationToken);
        }
    }

    /// <summary>
    /// 绘图参数服务实现
    /// </summary>
    public class PlottingParameterService : IPlottingParameterService
    {
        private readonly IRepository<PlottingParameter> _repository;

        public PlottingParameterService(IRepository<PlottingParameter> repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<PlottingParameter?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _repository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<PlottingParameter>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _repository.GetAllAsync(cancellationToken);
        }

        public async Task<PlottingParameter?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _repository.FirstOrDefaultAsync(p => p.Name == name, cancellationToken);
        }

        public async Task<IEnumerable<PlottingParameter>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default)
        {
            return await _repository.FindAsync(p => p.Category == category, cancellationToken);
        }

        public async Task<IEnumerable<PlottingParameter>> GetByChartTypeAsync(string chartType, CancellationToken cancellationToken = default)
        {
            return await _repository.FindAsync(p => p.ChartType == chartType, cancellationToken);
        }

        public async Task<IEnumerable<PlottingParameter>> GetActiveAsync(CancellationToken cancellationToken = default)
        {
            return await _repository.FindAsync(p => p.IsActive, cancellationToken);
        }

        public async Task<PlottingParameter> CreateAsync(PlottingParameter parameter, CancellationToken cancellationToken = default)
        {
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));

            parameter.CreatedAt = DateTime.UtcNow;
            return await _repository.AddAsync(parameter, cancellationToken);
        }

        public async Task UpdateAsync(PlottingParameter parameter, CancellationToken cancellationToken = default)
        {
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));

            parameter.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(parameter, cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await _repository.DeleteByIdAsync(id, cancellationToken);
        }
    }

    /// <summary>
    /// 反演参数服务实现
    /// </summary>
    public class InversionParameterService : IInversionParameterService
    {
        private readonly IRepository<InversionParameter> _repository;

        public InversionParameterService(IRepository<InversionParameter> repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<InversionParameter?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _repository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<InversionParameter>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _repository.GetAllAsync(cancellationToken);
        }

        public async Task<InversionParameter?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _repository.FirstOrDefaultAsync(p => p.Name == name, cancellationToken);
        }

        public async Task<IEnumerable<InversionParameter>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default)
        {
            return await _repository.FindAsync(p => p.Category == category, cancellationToken);
        }

        public async Task<IEnumerable<InversionParameter>> GetByAlgorithmTypeAsync(string algorithmType, CancellationToken cancellationToken = default)
        {
            return await _repository.FindAsync(p => p.AlgorithmType == algorithmType, cancellationToken);
        }

        public async Task<IEnumerable<InversionParameter>> GetActiveAsync(CancellationToken cancellationToken = default)
        {
            return await _repository.FindAsync(p => p.IsActive, cancellationToken);
        }

        public async Task<InversionParameter> CreateAsync(InversionParameter parameter, CancellationToken cancellationToken = default)
        {
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));

            parameter.CreatedAt = DateTime.UtcNow;
            return await _repository.AddAsync(parameter, cancellationToken);
        }

        public async Task UpdateAsync(InversionParameter parameter, CancellationToken cancellationToken = default)
        {
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));

            parameter.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(parameter, cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await _repository.DeleteByIdAsync(id, cancellationToken);
        }
    }

    /// <summary>
    /// 配置参数服务实现
    /// </summary>
    public class ConfigurationParameterService : IConfigurationParameterService
    {
        private readonly IRepository<ConfigurationParameter> _repository;

        public ConfigurationParameterService(IRepository<ConfigurationParameter> repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task<ConfigurationParameter?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _repository.GetByIdAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<ConfigurationParameter>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _repository.GetAllAsync(cancellationToken);
        }

        public async Task<ConfigurationParameter?> GetByKeyAsync(string key, CancellationToken cancellationToken = default)
        {
            return await _repository.FirstOrDefaultAsync(p => p.Key == key, cancellationToken);
        }

        public async Task<IEnumerable<ConfigurationParameter>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default)
        {
            return await _repository.FindAsync(p => p.Category == category, cancellationToken);
        }

        public async Task<string?> GetValueAsync(string key, CancellationToken cancellationToken = default)
        {
            var config = await GetByKeyAsync(key, cancellationToken);
            return config?.Value;
        }

        public async Task SetValueAsync(string key, string value, CancellationToken cancellationToken = default)
        {
            var config = await GetByKeyAsync(key, cancellationToken);
            if (config != null)
            {
                config.Value = value;
                config.UpdatedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(config, cancellationToken);
            }
            else
            {
                throw new InvalidOperationException($"Configuration parameter with key '{key}' not found.");
            }
        }

        public async Task<IEnumerable<ConfigurationParameter>> GetActiveAsync(CancellationToken cancellationToken = default)
        {
            return await _repository.FindAsync(p => p.IsActive, cancellationToken);
        }

        public async Task<IEnumerable<ConfigurationParameter>> GetEditableAsync(CancellationToken cancellationToken = default)
        {
            return await _repository.FindAsync(p => p.IsEditable, cancellationToken);
        }

        public async Task<ConfigurationParameter> CreateAsync(ConfigurationParameter parameter, CancellationToken cancellationToken = default)
        {
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));

            // 检查键名是否已存在
            var existing = await GetByKeyAsync(parameter.Key, cancellationToken);
            if (existing != null)
            {
                throw new InvalidOperationException($"Configuration parameter with key '{parameter.Key}' already exists.");
            }

            parameter.CreatedAt = DateTime.UtcNow;
            return await _repository.AddAsync(parameter, cancellationToken);
        }

        public async Task UpdateAsync(ConfigurationParameter parameter, CancellationToken cancellationToken = default)
        {
            if (parameter == null)
                throw new ArgumentNullException(nameof(parameter));

            parameter.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(parameter, cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await _repository.DeleteByIdAsync(id, cancellationToken);
        }
    }
}
