using IIS_library.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace IIS_library
{
    public static class XmlDeserializer
    {
        public static List<Item> DeserializeXml(string xmlPath)
        {
            var items = new List<Item>();
            XDocument doc = XDocument.Load(xmlPath);

            foreach (var itemElement in doc.Descendants("item"))
            {
                var item = new Item
                {
                    Title = itemElement.Element("title")?.Value ?? string.Empty,
                    DisplayTitle = itemElement.Element("display_title")?.Value ?? string.Empty,
                    Likes = int.TryParse(itemElement.Element("likes")?.Value, out var likes) ? likes : 0,
                    CommentsCount = int.TryParse(itemElement.Element("comments_count")?.Value, out var comments) ? comments : 0,
                    ShareCount = int.TryParse(itemElement.Element("share_count")?.Value, out var shares) ? shares : 0,
                    Price = decimal.TryParse(itemElement.Element("price")?.Value, out var price) ? price : 0m
                };

                items.Add(item);
            }

            return items;
        }
    }
}
