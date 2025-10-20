using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAS.Library.Models
{
    /// <summary>
    /// 反演参数模型，用于存储DAS数据反演算法的配置参数
    /// </summary>
    [Table("InversionParameters")]
    public class InversionParameter
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 参数名称/配置名称
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 参数组/类别（用于分组管理）
        /// </summary>
        [MaxLength(100)]
        public string? Category { get; set; }

        /// <summary>
        /// 反演算法类型（如"最小二乘法"、"贝叶斯反演"、"神经网络"等）
        /// </summary>
        [MaxLength(100)]
        public string? AlgorithmType { get; set; }

        /// <summary>
        /// 最大迭代次数
        /// </summary>
        public int? MaxIterations { get; set; }

        /// <summary>
        /// 收敛阈值/容差
        /// </summary>
        public double? Tolerance { get; set; }

        /// <summary>
        /// 学习率（用于梯度下降等算法）
        /// </summary>
        public double? LearningRate { get; set; }

        /// <summary>
        /// 正则化参数/阻尼因子
        /// </summary>
        public double? RegularizationParameter { get; set; }

        /// <summary>
        /// 正则化类型（如"L1"、"L2"、"Tikhonov"等）
        /// </summary>
        [MaxLength(50)]
        public string? RegularizationType { get; set; }

        /// <summary>
        /// 初始模型参数（JSON格式）
        /// </summary>
        public string? InitialModel { get; set; }

        /// <summary>
        /// 速度模型下界
        /// </summary>
        public double? VelocityLowerBound { get; set; }

        /// <summary>
        /// 速度模型上界
        /// </summary>
        public double? VelocityUpperBound { get; set; }

        /// <summary>
        /// 网格数量（X方向）
        /// </summary>
        public int? GridSizeX { get; set; }

        /// <summary>
        /// 网格数量（Y方向）
        /// </summary>
        public int? GridSizeY { get; set; }

        /// <summary>
        /// 网格数量（Z方向）
        /// </summary>
        public int? GridSizeZ { get; set; }

        /// <summary>
        /// 平滑因子
        /// </summary>
        public double? SmoothingFactor { get; set; }

        /// <summary>
        /// 频率范围下限 (Hz)
        /// </summary>
        public double? FrequencyMin { get; set; }

        /// <summary>
        /// 频率范围上限 (Hz)
        /// </summary>
        public double? FrequencyMax { get; set; }

        /// <summary>
        /// 时间窗口长度（秒）
        /// </summary>
        public double? TimeWindow { get; set; }

        /// <summary>
        /// 是否使用并行计算
        /// </summary>
        public bool UseParallelComputing { get; set; } = true;

        /// <summary>
        /// 并行线程数
        /// </summary>
        public int? ThreadCount { get; set; }

        /// <summary>
        /// 是否保存中间结果
        /// </summary>
        public bool SaveIntermediateResults { get; set; } = false;

        /// <summary>
        /// 输出路径
        /// </summary>
        [MaxLength(500)]
        public string? OutputPath { get; set; }

        /// <summary>
        /// 描述信息
        /// </summary>
        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// JSON格式的其他反演参数
        /// </summary>
        public string? AdditionalParameters { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
