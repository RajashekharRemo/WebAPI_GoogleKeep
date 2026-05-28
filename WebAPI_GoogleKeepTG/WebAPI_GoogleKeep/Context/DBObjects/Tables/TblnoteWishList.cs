using System;
using System.Collections.Generic;

namespace WebAPI_GoogleKeep.Context.DBObjects.Tables;

public partial class TblnoteWishList
{
    public int Id { get; set; }

    public int? Bookid { get; set; }

    public int? Userid { get; set; }
}
