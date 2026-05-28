using WebAPI_GoogleKeep.Models.Common;

namespace WebAPI_GoogleKeep.Interfaces.Notes
{
    public interface INotes
    {
        Task<Response> getNotesByUserID(long userId);
    }
}
