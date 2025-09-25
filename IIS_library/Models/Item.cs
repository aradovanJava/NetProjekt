using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace IIS_library.Models;

public partial class Item
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? DisplayTitle { get; set; }
    public int Likes { get; set; }
    public int CommentsCount { get; set; }
    public int ShareCount { get; set; }
    public decimal Price { get; set; }
}
