using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAS.Library.Models
{
    /// <summary>
    /// 软件配置参数模型，用于存储应用程序的各种配置信息
    /// </summary>
    [Table("ConfigurationParameters")]
    public class ConfigurationParameter
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// 配置键名（唯一标识）
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// 配置值
        /// </summary>
        public string? Value { get; set; }

        /// <summary>
        /// 配置分组/模块（如"数据库"、"UI"、"文件路径"、"日志"等）
        /// </summary>
        [MaxLength(100)]
        public string? Category { get; set; }

        /// <summary>
        /// 数据类型（如"String"、"Integer"、"Double"、"Boolean"、"Json"等）
        /// </summary>
        [MaxLength(50)]
        public string? DataType { get; set; }

        /// <summary>
        /// 默认值
        /// </summary>
        [MaxLength(1000)]
        public string? DefaultValue { get; set; }

        /// <summary>
        /// 配置描述
        /// </summary>
        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// 是否为敏感信息（如密码、密钥等）
        /// </summary>
        public bool IsSensitive { get; set; } = false;

        /// <summary>
        /// 是否可通过UI修改
        /// </summary>
        public bool IsEditable { get; set; } = true;

        /// <summary>
        /// 是否需要重启应用才能生效
        /// </summary>
        public bool RequiresRestart { get; set; } = false;

        /// <summary>
        /// 验证规则（正则表达式或验证逻辑描述）
        /// </summary>
        [MaxLength(500)]
        public string? ValidationRule { get; set; }

        /// <summary>
        /// 最小值（用于数值类型）
        /// </summary>
        public double? MinValue { get; set; }

        /// <summary>
        /// 最大值（用于数值类型）
        /// </summary>
        public double? MaxValue { get; set; }

        /// <summary>
        /// 可选值列表（JSON数组格式，用于枚举类型）
        /// </summary>
        public string? AllowedValues { get; set; }

        /// <summary>
        /// 配置单位（如"秒"、"MB"、"像素"等）
        /// </summary>
        [MaxLength(50)]
        public string? Unit { get; set; }

        /// <summary>
        /// 排序顺序（用于UI显示）
        /// </summary>
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// 最后修改人
        /// </summary>
        [MaxLength(100)]
        public string? ModifiedBy { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
