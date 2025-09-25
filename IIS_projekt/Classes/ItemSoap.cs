using IIS_library.Models;
using IIS_projekt.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Xml;
using System.Xml.Linq;

namespace IIS_projekt.Classes
{
    public class ItemSoap : IItemSoap
    {
        private readonly IisprojektBazaFinalContext _context;
        public ItemSoap(IisprojektBazaFinalContext context)
        {
            _context = context;
        }

        public async Task<string> SearchItemsAsync(string term) 
        {
            var items = await _context.Items.ToListAsync();

            var xmlFile = new XDocument(                
                    new XElement("notes",
                        items.Select(item =>
                            new XElement("item",
                                new XElement("title", item.Title),
                                new XElement("display_title", item.DisplayTitle),
                                new XElement("likes", item.Likes),
                                new XElement("comments_count", item.CommentsCount),
                                new XElement("share_count", item.ShareCount),
                                new XElement("price", item.Price)
                            )
                        )
                    )                
            );

            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlFile.ToString());

            string xPath = $"//item[title='{term}' or display_title='{term}']";
            var nodes = xmlDoc.SelectNodes(xPath);

            var filteredDoc = new XDocument(new XElement("notes", new XElement("item")));
            var itemsElement = filteredDoc.Root.Element("item");

            if (nodes.Count == 0)
            {
                return string.Empty;
            }

            foreach (XmlNode node in nodes)
            {
                itemsElement.Add(XElement.Parse(node.OuterXml));
            }

            return filteredDoc.ToString();
        }

        
        
            
    }
    
}
