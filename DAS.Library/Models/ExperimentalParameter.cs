using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAS.Library.Models
{
    /// <summary>
    /// 实验参数模型，用于存储DAS数据采集实验的相关参数
    /// </summary>
    [Table("ExperimentalParameters")]
    public class ExperimentalParameter
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 参数名称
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
        /// 采样频率 (Hz)
        /// </summary>
        public double? SamplingFrequency { get; set; }

        /// <summary>
        /// 通道数量
        /// </summary>
        public int? ChannelCount { get; set; }

        /// <summary>
        /// 采样点数
        /// </summary>
        public int? SamplePoints { get; set; }

        /// <summary>
        /// 光纤长度 (米)
        /// </summary>
        public double? FiberLength { get; set; }

        /// <summary>
        /// 空间分辨率 (米)
        /// </summary>
        public double? SpatialResolution { get; set; }

        /// <summary>
        /// 脉冲宽度 (纳秒)
        /// </summary>
        public double? PulseWidth { get; set; }

        /// <summary>
        /// 增益值
        /// </summary>
        public double? Gain { get; set; }

        /// <summary>
        /// 温度 (摄氏度)
        /// </summary>
        public double? Temperature { get; set; }

        /// <summary>
        /// 实验描述
        /// </summary>
        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// JSON格式的其他参数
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
