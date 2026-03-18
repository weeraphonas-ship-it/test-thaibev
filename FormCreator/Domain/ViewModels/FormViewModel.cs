using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.ViewModels
{
    public class FormViewModel
    {
        public int? Id { get; set; }
        public int? Seq { get; set; }
        public string? FormName { get; set; }
        public int? SeletedChoiceSeq { get; set; }
        public DateTime? ModifiedTime { get; set; }

        public List<FormChoiceViewModel> Choices { get; set; } = new();
    }

    public class FormChoiceViewModel
    {
        public int? Seq { get; set; }
        public string? ChoiceText { get; set; }
    }
    public class QueryFormListResult : FormViewModel
    {

    }

    public class CreateFormParam : FormViewModel
    {

    }

    public class DeleteFormParam
    {
        public int? Id { get; set; }
        public DateTime? ModifiedTime { get; set; }

    }
}
