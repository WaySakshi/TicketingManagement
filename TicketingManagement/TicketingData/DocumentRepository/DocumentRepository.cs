using TicketingData.Context;
using TicketingData.EntityModel.Document;
using TicketingModel.Document;

namespace TicketingData.DocumentRepository
{
    public class DocumentRepository: IDocumentRepository
    {
        private readonly ApplicationDbContext _context;
        public DocumentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Document document)
        {
            await _context.Document.AddAsync(document);
            await _context.SaveChangesAsync();
        }

        public List<Document> GetBySourceAsync(int sourceId, string source)
        {
            return  _context.Document
                .Where(x => x.SourceId == sourceId
                         && x.Source == source
                         && x.IsDeleted == null)
                .OrderByDescending(x => x.CreatedOn)
                .ToList();
        }


        public List<Document> GetDocumentsByIdsAsync(List<int> ids)
        {
            return _context.Document
                .Where(x => ids.Contains(x.Id) && x.IsDeleted == null)
                .ToList();
        }
    }
}
