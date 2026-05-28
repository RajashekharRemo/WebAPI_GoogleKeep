using System.Data;
using WebAPI_GoogleKeep.Context.DbConfigurations;
using WebAPI_GoogleKeep.Interfaces.Notes;
using WebAPI_GoogleKeep.Models.Common;

namespace WebAPI_GoogleKeep.BusinessLogic.Notes
{
    public class NotesRepository: INotes
    {
        private readonly GoogleKeepContext _context;
        public NotesRepository(GoogleKeepContext context)
        {
            _context = context;
        }

        public async Task<Response> getNotesByUserID(long userId)
        {
            Response response = new Response();
            try
            {
                var parameters = new Dictionary<string, object>
                {
                    { "@USER_ID", userId },
                };

                var data = await _context.ExecuteSPAsync("GET_NOTES_BY_USER_ID", parameters);

                if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
                {
                    var notesList = data.Tables[0].AsEnumerable().Select(row => new
                    {
                        Title = row.Field<string>("Title"),
                        Description = row.Field<string>("Description"),
                        Color = row.Field<string>("Color"),
                        IsArchive = row.Field<bool>("IsArchive"),
                        IsPinned = row.Field<bool>("IsPinned"),
                        IsTrash = row.Field<bool>("IsTrash"),
                    }).ToList();

                    response.Content = notesList;
                    response.Message = "Fetched successfully";
                    response.StatusCode = "S";
                    response.IsSuccessStatusCode = true;

                }
                else
                {
                    response.Message = "No Table Found";
                    response.StatusCode = "F";
                    response.IsSuccessStatusCode = false;
                }
            }
            catch (Exception ex)
            {
                response.StatusCode = "F";
                response.Message = ex.Message;
                response.IsSuccessStatusCode = false;
            }

            return response;
        }

    }
}
