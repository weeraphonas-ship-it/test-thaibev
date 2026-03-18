using Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IFormService
    {
        Task<List<QueryFormListResult>> QueryFormList();
        Task CreateForm(CreateFormParam param);
        Task DeleteForm(DeleteFormParam param);

    }
}
