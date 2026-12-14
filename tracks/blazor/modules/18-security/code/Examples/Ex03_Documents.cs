// Example: the permission check lives next to the data, not in the markup.
// Module: blazor/18-security (advanced)
using System.Security.Claims;

namespace Examples;

public sealed record Ex03_Document(int Id, string Owner, string Title);

public sealed class Ex03_DocumentService
{
    private readonly List<Ex03_Document> documents = [new(1, "alice", "Report"), new(2, "bob", "Notes")];

    public IReadOnlyList<Ex03_Document> All => documents;

    public bool Delete(int id, ClaimsPrincipal user)
    {
        var document = documents.Find(d => d.Id == id);
        if (document is null || document.Owner != user.Identity?.Name)
        {
            return false;
        }
        return documents.Remove(document);
    }
}
