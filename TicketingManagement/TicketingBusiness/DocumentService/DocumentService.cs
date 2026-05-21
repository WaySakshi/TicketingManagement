using TicketingData.DocumentRepository;
using TicketingData.EntityModel.Document;
using TicketingModel.Document;

namespace TicketingBusiness.DocumentService
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _documentRepository;

        public DocumentService(IDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }

        public async Task SaveAsync(Document document)
        {
            await _documentRepository.AddAsync(document);
        }

        public async Task<List<Document>> GetDocumentsAsync(int sourceId, string source)
        {
            return  _documentRepository.GetBySourceAsync(sourceId, source);
        }

        public List<Document> GetDocumentsByIdsAsync(List<int> ids)
        {
            return _documentRepository.GetDocumentsByIdsAsync(ids);
        }
    }
}
