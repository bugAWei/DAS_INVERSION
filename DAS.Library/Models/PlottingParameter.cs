using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAS.Library.Models
{
    /// <summary>
    /// 绘图参数模型，用于存储DAS数据可视化的绘图配置
    /// </summary>
    [Table("PlottingParameters")]
    public class PlottingParameter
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
        /// 参数组/类别（用于分组管理，如"时域图"、"频域图"、"瀑布图"等）
        /// </summary>
        [MaxLength(100)]
        public string? Category { get; set; }

        /// <summary>
        /// 图表类型（如折线图、热力图、瀑布图等）
        /// </summary>
        [MaxLength(50)]
        public string? ChartType { get; set; }

        /// <summary>
        /// 图表标题
        /// </summary>
        [MaxLength(500)]
        public string? Title { get; set; }

        /// <summary>
        /// X轴标签
        /// </summary>
        [MaxLength(200)]
        public string? XAxisLabel { get; set; }

        /// <summary>
        /// Y轴标签
        /// </summary>
        [MaxLength(200)]
        public string? YAxisLabel { get; set; }

        /// <summary>
        /// X轴最小值
        /// </summary>
        public double? XAxisMin { get; set; }

        /// <summary>
        /// X轴最大值
        /// </summary>
        public double? XAxisMax { get; set; }

        /// <summary>
        /// Y轴最小值
        /// </summary>
        public double? YAxisMin { get; set; }

        /// <summary>
        /// Y轴最大值
        /// </summary>
        public double? YAxisMax { get; set; }

        /// <summary>
        /// 颜色映射方案（如"jet"、"hot"、"viridis"等）
        /// </summary>
        [MaxLength(50)]
        public string? ColorMap { get; set; }

        /// <summary>
        /// 线条颜色（RGB格式，如"#FF0000"）
        /// </summary>
        [MaxLength(20)]
        public string? LineColor { get; set; }

        /// <summary>
        /// 线条宽度
        /// </summary>
        public double? LineWidth { get; set; }

        /// <summary>
        /// 图表宽度（像素）
        /// </summary>
        public int? Width { get; set; }

        /// <summary>
        /// 图表高度（像素）
        /// </summary>
        public int? Height { get; set; }

        /// <summary>
        /// DPI（分辨率）
        /// </summary>
        public int? Dpi { get; set; }

        /// <summary>
        /// 是否显示网格
        /// </summary>
        public bool ShowGrid { get; set; } = true;

        /// <summary>
        /// 是否显示图例
        /// </summary>
        public bool ShowLegend { get; set; } = true;

        /// <summary>
        /// 字体大小
        /// </summary>
        public int? FontSize { get; set; }

        /// <summary>
        /// 背景颜色（RGB格式）
        /// </summary>
        [MaxLength(20)]
        public string? BackgroundColor { get; set; }

        /// <summary>
        /// 描述信息
        /// </summary>
        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// JSON格式的其他绘图参数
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
