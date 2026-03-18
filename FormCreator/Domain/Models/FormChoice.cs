using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class FormChoice
    {
        public int FormId { get; set; } //PK
        public int? Seq { get; set; } // PK
        public string? ChoiceText { get; set; }

        public Form? Form { get; set; }
    }
}
