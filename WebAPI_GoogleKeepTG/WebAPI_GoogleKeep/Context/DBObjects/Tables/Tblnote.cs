using System;
using System.Collections.Generic;

namespace WebAPI_GoogleKeep.Context.DBObjects.Tables;

public partial class Tblnote
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Color { get; set; }

    public DateTime Reminder { get; set; }

    public bool Isarchive { get; set; }

    public bool Ispinned { get; set; }

    public bool Istrash { get; set; }

    public DateTime Createdat { get; set; }

    public DateTime Modifiedat { get; set; }

    public long Userid { get; set; }
}
