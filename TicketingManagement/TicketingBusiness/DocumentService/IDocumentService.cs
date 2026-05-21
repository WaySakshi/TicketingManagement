using TicketingData.EntityModel.Document;

namespace TicketingBusiness.DocumentService
{
    public interface IDocumentService
    {
        Task SaveAsync(Document document);
        Task<List<Document>> GetDocumentsAsync(int sourceId, string source);

        List<Document> GetDocumentsByIdsAsync(List<int> ids);
    }


}
