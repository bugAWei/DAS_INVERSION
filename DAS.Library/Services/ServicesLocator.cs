using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace DAS.Library.Services
{
        public class ServiceLocator
        {
                private readonly IServiceProvider _serviceProvider;
                
                // DAS数据读取服务
                public TdmsDasFileReader TdmsDasFileReader => _serviceProvider.GetRequiredService<TdmsDasFileReader>();

                // 参数管理服务
                public IExperimentalParameterService ExperimentalParameterService => _serviceProvider.GetRequiredService<IExperimentalParameterService>();
                public IPlottingParameterService PlottingParameterService => _serviceProvider.GetRequiredService<IPlottingParameterService>();
                public IInversionParameterService InversionParameterService => _serviceProvider.GetRequiredService<IInversionParameterService>();
                public IConfigurationParameterService ConfigurationParameterService => _serviceProvider.GetRequiredService<IConfigurationParameterService>();

                // 数据库上下文
                public DasDbContext DbContext => _serviceProvider.GetRequiredService<DasDbContext>();

                
                public ServiceLocator()
                {
                        var servicesCollection = new ServiceCollection();

                        // 注册数据库上下文
                        servicesCollection.AddDbContext<DasDbContext>(options =>
                        {
                                // 默认使用SQLite，数据库路径在DasDbContext的OnConfiguring中配置
                                // 也可以在这里配置其他数据库连接
                        });

                        // 注册仓储
                        servicesCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));

                        // 注册参数管理服务
                        servicesCollection.AddScoped<IExperimentalParameterService, ExperimentalParameterService>();
                        servicesCollection.AddScoped<IPlottingParameterService, PlottingParameterService>();
                        servicesCollection.AddScoped<IInversionParameterService, InversionParameterService>();
                        servicesCollection.AddScoped<IConfigurationParameterService, ConfigurationParameterService>();

                        // 注册DAS数据读取服务
                        servicesCollection.AddTransient<IDasDataReader, TdmsDasFileReader>();
                        servicesCollection.AddTransient<TdmsDasFileReader>();

                        
                        _serviceProvider =  servicesCollection.BuildServiceProvider();

                        // 确保数据库已创建并应用迁移
                        InitializeDatabase();
                }

                /// <summary>
                /// 初始化数据库（创建数据库和表）
                /// </summary>
                private void InitializeDatabase()
                {
                        using (var scope = _serviceProvider.CreateScope())
                        {
                                var dbContext = scope.ServiceProvider.GetRequiredService<DasDbContext>();
                                try
                                {
                                        // 确保数据库已创建
                                        dbContext.Database.EnsureCreated();
                                }
                                catch (Exception ex)
                                {
                                        // 记录错误但不抛出，允许应用继续运行
                                        Console.WriteLine($"Database initialization error: {ex.Message}");
                                }
                        }
                }
        }
}
