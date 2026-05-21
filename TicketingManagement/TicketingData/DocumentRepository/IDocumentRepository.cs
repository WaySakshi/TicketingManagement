using TicketingData.EntityModel.Document;
using TicketingModel.Document;

namespace TicketingData.DocumentRepository
{
    public interface IDocumentRepository
    {
        Task AddAsync(Document document);
        List<Document> GetBySourceAsync(int sourceId, string source);

        List<Document> GetDocumentsByIdsAsync(List<int> ids);
    }

}
