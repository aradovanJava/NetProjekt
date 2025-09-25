using CookComputing.XmlRpc;

namespace IIS_projekt.Interfaces
{
    public interface IXmlRpcDhmz
    {
        [XmlRpcMethod("GetTemperature")]
        Task<List<string>> GetTemperature(string city);
    }
}
