using System.ServiceModel;

namespace IIS_projekt.Interfaces
{
    [ServiceContract]
    public interface IItemSoap
    {
        [OperationContract]
        Task<string> SearchItemsAsync(string term);
    }
}
