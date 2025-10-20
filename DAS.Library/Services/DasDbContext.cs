using System;
using Microsoft.EntityFrameworkCore;
using DAS.Library.Models;

namespace DAS.Library.Services
{
    /// <summary>
    /// DAS参数管理数据库上下文
    /// </summary>
    public class DasDbContext : DbContext
    {
        /// <summary>
        /// 实验参数数据集
        /// </summary>
        public DbSet<ExperimentalParameter> ExperimentalParameters { get; set; }

        /// <summary>
        /// 绘图参数数据集
        /// </summary>
        public DbSet<PlottingParameter> PlottingParameters { get; set; }

        /// <summary>
        /// 反演参数数据集
        /// </summary>
        public DbSet<InversionParameter> InversionParameters { get; set; }

        /// <summary>
        /// 配置参数数据集
        /// </summary>
        public DbSet<ConfigurationParameter> ConfigurationParameters { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="options">数据库上下文选项</param>
        public DasDbContext(DbContextOptions<DasDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// 无参构造函数（用于设计时工具）
        /// </summary>
        public DasDbContext()
        {
        }

        /// <summary>
        /// 配置数据库上下文选项（当没有通过构造函数注入时使用）
        /// </summary>
        /// <param name="optionsBuilder">选项构建器</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // 默认使用SQLite数据库，存储在应用程序数据目录
                var dbPath = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "DAS_INVERSION",
                    "das_parameters.db"
                );

                // 确保目录存在
                var directory = System.IO.Path.GetDirectoryName(dbPath);
                if (!string.IsNullOrEmpty(directory) && !System.IO.Directory.Exists(directory))
                {
                    System.IO.Directory.CreateDirectory(directory);
                }

                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        /// <summary>
        /// 配置实体模型
        /// </summary>
        /// <param name="modelBuilder">模型构建器</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 配置ConfigurationParameter的Key字段为唯一索引
            modelBuilder.Entity<ConfigurationParameter>()
                .HasIndex(c => c.Key)
                .IsUnique();

            // 配置ExperimentalParameter的索引
            modelBuilder.Entity<ExperimentalParameter>()
                .HasIndex(e => e.Name);
            
            modelBuilder.Entity<ExperimentalParameter>()
                .HasIndex(e => e.Category);

            // 配置PlottingParameter的索引
            modelBuilder.Entity<PlottingParameter>()
                .HasIndex(p => p.Name);
            
            modelBuilder.Entity<PlottingParameter>()
                .HasIndex(p => p.Category);

            // 配置InversionParameter的索引
            modelBuilder.Entity<InversionParameter>()
                .HasIndex(i => i.Name);
            
            modelBuilder.Entity<InversionParameter>()
                .HasIndex(i => i.Category);

            // 配置ConfigurationParameter的索引
            modelBuilder.Entity<ConfigurationParameter>()
                .HasIndex(c => c.Category);

            // 添加一些默认配置参数的种子数据
            modelBuilder.Entity<ConfigurationParameter>().HasData(
                new ConfigurationParameter
                {
                    Id = 1,
                    Key = "Database.Type",
                    Value = "SQLite",
                    Category = "数据库",
                    DataType = "String",
                    DefaultValue = "SQLite",
                    Description = "数据库类型（SQLite或SqlServer）",
                    IsEditable = true,
                    RequiresRestart = true,
                    AllowedValues = "[\"SQLite\", \"SqlServer\"]",
                    SortOrder = 1,
                    CreatedAt = DateTime.UtcNow
                },
                new ConfigurationParameter
                {
                    Id = 2,
                    Key = "Database.ConnectionString",
                    Value = "",
                    Category = "数据库",
                    DataType = "String",
                    DefaultValue = "",
                    Description = "数据库连接字符串（当使用SqlServer时）",
                    IsSensitive = true,
                    IsEditable = true,
                    RequiresRestart = true,
                    SortOrder = 2,
                    CreatedAt = DateTime.UtcNow
                },
                new ConfigurationParameter
                {
                    Id = 3,
                    Key = "UI.Theme",
                    Value = "Light",
                    Category = "用户界面",
                    DataType = "String",
                    DefaultValue = "Light",
                    Description = "应用主题",
                    IsEditable = true,
                    RequiresRestart = false,
                    AllowedValues = "[\"Light\", \"Dark\"]",
                    SortOrder = 1,
                    CreatedAt = DateTime.UtcNow
                },
                new ConfigurationParameter
                {
                    Id = 4,
                    Key = "Processing.MaxThreads",
                    Value = "4",
                    Category = "数据处理",
                    DataType = "Integer",
                    DefaultValue = "4",
                    Description = "数据处理的最大线程数",
                    IsEditable = true,
                    RequiresRestart = false,
                    MinValue = 1,
                    MaxValue = 16,
                    Unit = "个",
                    SortOrder = 1,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }

        /// <summary>
        /// 保存更改时自动更新时间戳
        /// </summary>
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        /// <summary>
        /// 异步保存更改时自动更新时间戳
        /// </summary>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// 更新实体的时间戳
        /// </summary>
        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                if (entry.Entity is ExperimentalParameter expParam)
                {
                    expParam.UpdatedAt = DateTime.UtcNow;
                }
                else if (entry.Entity is PlottingParameter plotParam)
                {
                    plotParam.UpdatedAt = DateTime.UtcNow;
                }
                else if (entry.Entity is InversionParameter invParam)
                {
                    invParam.UpdatedAt = DateTime.UtcNow;
                }
                else if (entry.Entity is ConfigurationParameter confParam)
                {
                    confParam.UpdatedAt = DateTime.UtcNow;
                }
            }
        }
    }
}
