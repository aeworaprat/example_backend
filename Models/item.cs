using System;
using System.Collections.Generic;

namespace ItemService.Models;

public partial class item
{
    public int item_id { get; set; }

    public string name { get; set; } = null!;

    public DateTime date_create { get; set; }

    public DateTime? date_update { get; set; }

    public bool is_enable { get; set; }
}
