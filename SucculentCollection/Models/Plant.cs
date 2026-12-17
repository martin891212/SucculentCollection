
using System;
using System.ComponentModel.DataAnnotations;

namespace SucculentCollection.Models;

public class Plant
{
    // 植物編號
    public int Id { get; set; }

    // 中文名稱
    [Required]
    public string ChineseName { get; set; } = "";

    // 學名
    public string ScientificName { get; set; } = "";

    // 植物分類
    public string Category { get; set; } = "";

    // 是否已收藏
    public bool IsOwned { get; set; } = false;

    // 收藏優先度
    public string Priority { get; set; } = "中";

    // 預計購買價格
    public decimal EstimatedPrice { get; set; }

    // 實際購入價格
    public decimal? ActualPrice { get; set; }

    // 購買日期
    public DateTime? PurchaseDate { get; set; }

    // 備註
    public string? Notes { get; set; }
    public string? ImagePath { get; set; }

    // 建立資料時間
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public decimal? InquiryPrice { get; set; }

    public string? SellerName { get; set; }

    public string? SellerUrl { get; set; }
}
