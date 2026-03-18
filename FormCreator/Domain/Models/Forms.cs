using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class Form
    {
        public int Id { get; set; } // //PK
        public int? Seq { get; set; }
        public string? FormName { get; set; }
        public int? SelectedChoiceSeq { get; set; }
        public DateTime? CreatedTime { get; set; }
        public DateTime? ModifiedTime { get; set; }
        public List<FormChoice> Choices { get; set; } = new();
    }

}
